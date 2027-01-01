// Keeps the progress of each player, under a name that they choose and a tag. It knows nothing else about them.
//
// The name and the tag are short, to be easy to remember, so they only serve to bring the progress to a new device, and the server
// stops whoever tries many. Each device that gets in also receives a long key, and uses it from then on.
//
// Everything is a POST with a JSON inside a plain text, so that browsers do not have to ask for permission first:
//   /new   {name, save, device}           -> 201 {name, tag, key, revision}, 422 if the name is not good, 409 if it has no free tags
//   /join  {name, tag}                    -> 200 {name, tag, key, save, revision, device}, 404 if there is none, 423 if the name has had too many wrong tags today
//   /load  {key}                          -> 200 the same as /join, 404 if there is none
//   /save  {key, save, device, revision}  -> 200 {revision}, 409 if another device has saved since that revision, 404 if there is none
// And 429 for whoever asks too much.
import { cleanName, isTag, keyOf, newTag } from './names.js';

// Ten times what everything takes.
const MAX_LENGTH = 64 * 1024;
// Wrong tags that each name allows in a day. There are 32768, so going through half of them takes more than a year.
const MAX_WRONG = 30;
const PLAYER = 'shown AS name, tag, key, save, revision, device';

const CORS = {
  'Access-Control-Allow-Origin': '*',
  'Access-Control-Allow-Methods': 'POST',
  'Access-Control-Allow-Headers': 'Content-Type',
  'Access-Control-Max-Age': '86400',
};

const TABLES = [
  // "name" is the one to compare, and "shown" the one that the player wrote.
  `CREATE TABLE IF NOT EXISTS players (
    key TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    tag TEXT NOT NULL,
    shown TEXT NOT NULL,
    save TEXT NOT NULL,
    version INTEGER NOT NULL,
    revision INTEGER NOT NULL,
    device TEXT NOT NULL,
    day TEXT NOT NULL,
    UNIQUE (name, tag)
  ) WITHOUT ROWID`,
  'CREATE TABLE IF NOT EXISTS wrong (name TEXT PRIMARY KEY, day TEXT NOT NULL, count INTEGER NOT NULL) WITHOUT ROWID',
];

const ACTIONS = { '/new': create, '/join': join, '/load': load, '/save': save };

export default {
  async fetch(request, env) {
    if (request.method === 'OPTIONS') return new Response(null, { status: 204, headers: CORS });
    if (request.method !== 'POST') return answer(405);
    try {
      return await handle(request, env);
    } catch (error) {
      // Also when the free plan has no more room for today. The game keeps its progress and tries again later.
      console.error(error);
      return answer(503);
    }
  },
};

async function handle(request, env) {
  const path = new URL(request.url).pathname;
  if (!Object.hasOwn(ACTIONS, path)) return answer(404);

  const address = request.headers.get('CF-Connecting-IP') ?? '';
  const limit = path === '/new' || path === '/join' ? env.FEW : env.MANY;
  if (!(await limit.limit({ key: path + address })).success) return answer(429);

  if (Number(request.headers.get('Content-Length')) > MAX_LENGTH * 2) return answer(413);
  const body = parse(await request.text());
  return body ? ACTIONS[path](env.DB, body) : answer(400);
}

async function create(db, { name, save, device }) {
  const version = versionOf(save);
  if (!version || !isKey(device)) return answer(400);
  const shown = cleanName(name);
  if (!shown) return answer(422);
  const key = newKey();
  // Two players can have the same name, but not the same tag too.
  for (let i = 0; i < 10; i++) {
    const tag = newTag();
    const made = await run(db, `INSERT INTO players (key, name, tag, shown, save, version, revision, device, day)
      VALUES (?, ?, ?, ?, ?, ?, 1, ?, ?) ON CONFLICT (name, tag) DO NOTHING RETURNING revision`,
      key, keyOf(shown), tag, shown, save, version, device, today());
    if (made) return answer(201, { name: shown, tag, key, revision: made.revision });
  }
  return answer(409);
}

async function join(db, { name, tag }) {
  const shown = cleanName(name);
  if (!shown || !isTag(tag)) return answer(404);
  const same = keyOf(shown);
  if (!(await run(db, 'SELECT 1 FROM players WHERE name = ? LIMIT 1', same))) return answer(404);
  // It counts before it looks, so that many at once do not get past the limit, and takes it back if the tag is right.
  const { count } = await run(db, `INSERT INTO wrong (name, day, count) VALUES (?1, ?2, 1)
    ON CONFLICT (name) DO UPDATE SET count = CASE WHEN day = ?2 THEN count + 1 ELSE 1 END, day = ?2 RETURNING count`, same, today());
  if (count > MAX_WRONG) return answer(423);
  const player = await run(db, `SELECT ${PLAYER} FROM players WHERE name = ? AND tag = ?`, same, tag);
  if (!player) return answer(404);
  await run(db, 'UPDATE wrong SET count = count - 1 WHERE name = ?', same);
  return answer(200, player);
}

async function load(db, { key }) {
  if (!isKey(key)) return answer(400);
  const player = await run(db, `SELECT ${PLAYER} FROM players WHERE key = ?`, key);
  return player ? answer(200, player) : answer(404);
}

async function save(db, { key, save, device, revision }) {
  const version = versionOf(save);
  if (!version || !isKey(key) || !isKey(device) || !Number.isInteger(revision)) return answer(400);
  // In a single step, so that two devices cannot both believe that theirs is the one that stays. The same device can always save
  // again, because an answer may not have reached it. An older version of the game never covers what a later one saved.
  const saved = await run(db, `UPDATE players SET save = ?2, version = ?3, revision = revision + 1, device = ?4, day = ?5
    WHERE key = ?1 AND (device = ?4 OR revision = ?6) AND version <= ?3 RETURNING revision`, key, save, version, device, today(), revision);
  if (saved) return answer(200, saved);
  return answer((await run(db, 'SELECT 1 FROM players WHERE key = ?', key)) ? 409 : 404);
}

/** The first row, or undefined. It creates the tables the first time, so that nothing has to be done by hand after a deploy. */
async function run(db, query, ...values) {
  const ask = async () => (await db.prepare(query).bind(...values).all()).results[0];
  try {
    return await ask();
  } catch (error) {
    if (!String(error).includes('no such table')) throw error;
    await db.batch(TABLES.map((table) => db.prepare(table)));
    return ask();
  }
}

const newKey = () => [...crypto.getRandomValues(new Uint8Array(16))].map((byte) => byte.toString(16).padStart(2, '0')).join('');

const isKey = (text) => typeof text === 'string' && /^[0-9a-f]{32}$/.test(text);

/** The version of the format of a progress, or 0 if it is not one. Only the game knows what is inside. */
function versionOf(save) {
  if (typeof save !== 'string' || save.length > MAX_LENGTH) return 0;
  const file = parse(save);
  return file && Number.isInteger(file.version) && file.version > 0 && Array.isArray(file.troops) ? file.version : 0;
}

function parse(text) {
  try {
    const value = JSON.parse(text);
    return value && typeof value === 'object' ? value : null;
  } catch {
    return null;
  }
}

const today = () => new Date().toISOString().slice(0, 10);

const answer = (status, body = {}) =>
  new Response(JSON.stringify(body), { status, headers: { ...CORS, 'Content-Type': 'application/json', 'Cache-Control': 'no-store' } });
