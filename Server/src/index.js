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
//   /ranking {key}                       -> 200 {top: [{name, anonymous, you, waves, points}], place, anonymous, waves, points}, for anyone. The last four are of who asks, and 0 for whoever is not there, or gives no key.
//                                          Whoever does not want to say their name has it empty, and "anonymous" is their number
// /admin is a page for whoever keeps the server: see admin.js.
// And 429 for whoever asks too much.
import { admin } from './admin.js';
import { cleanName, isTag, keyOf, newTag } from './names.js';
import { partsOf, runOf, saysName, scoreOf } from './ranking.js';
import { isRude } from './rude.js';

// Ten times what everything takes.
const MAX_LENGTH = 64 * 1024;
// Wrong tags that each name allows in a day. There are 32768, so going through half of them takes more than a year.
const MAX_WRONG = 30;
const TOP = 5;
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
  // The best run of each one. "at" is when they got there, because among equals the first one goes ahead. The name is empty if they do
  // not want to say it.
  // Whoever is banned keeps their row, so that they do not come back with the next save.
  `CREATE TABLE IF NOT EXISTS ranking (
    id INTEGER PRIMARY KEY,
    key TEXT NOT NULL UNIQUE,
    name TEXT NOT NULL,
    waves INTEGER NOT NULL,
    score INTEGER NOT NULL,
    at TEXT NOT NULL,
    banned INTEGER NOT NULL DEFAULT 0
  )`,
  'CREATE INDEX IF NOT EXISTS ranking_order ON ranking (banned, score DESC, at, id)',
  // The number of each one who has ever been anonymous. Nothing is deleted from here, so it is theirs for good, even if they say their name
  // or leave the ranking, and AUTOINCREMENT never gives one twice.
  'CREATE TABLE IF NOT EXISTS anonymous (number INTEGER PRIMARY KEY AUTOINCREMENT, key TEXT NOT NULL UNIQUE)',
];

const ACTIONS = { '/new': create, '/join': join, '/load': load, '/save': save, '/ranking': ranking };

export default {
  async fetch(request, env) {
    if (new URL(request.url).pathname === '/admin') {
      try {
        return await admin(request, env, (query, ...values) => all(env.DB, query, ...values));
      } catch (error) {
        console.error(error);
        return new Response('El servidor no ha podido. Prueba más tarde.', { status: 503 });
      }
    }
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
  // Everybody can see it in the ranking. The names of before stay, and are anonymous in the ranking.
  if (!shown || isRude(shown)) return answer(422);
  const key = newKey();
  // Two players can have the same name, but not the same tag too.
  for (let i = 0; i < 10; i++) {
    const tag = newTag();
    const made = await run(db, `INSERT INTO players (key, name, tag, shown, save, version, revision, device, day)
      VALUES (?, ?, ?, ?, ?, ?, 1, ?, ?) ON CONFLICT (name, tag) DO NOTHING RETURNING revision`,
      key, keyOf(shown), tag, shown, save, version, device, today());
    if (made) await rank(db, key, shown, save);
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
  if (!player) return answer(404);
  await rank(db, key, player.name, player.save);
  return answer(200, player);
}

async function save(db, { key, save, device, revision }) {
  const version = versionOf(save);
  if (!version || !isKey(key) || !isKey(device) || !Number.isInteger(revision)) return answer(400);
  // In a single step, so that two devices cannot both believe that theirs is the one that stays. The same device can always save
  // again, because an answer may not have reached it. An older version of the game never covers what a later one saved.
  const saved = await run(db, `UPDATE players SET save = ?2, version = ?3, revision = revision + 1, device = ?4, day = ?5
    WHERE key = ?1 AND (device = ?4 OR revision = ?6) AND version <= ?3 RETURNING revision, shown`, key, save, version, device, today(), revision);
  if (saved) await rank(db, key, saved.shown, save);
  if (saved) return answer(200, { revision: saved.revision });
  return answer((await run(db, 'SELECT 1 FROM players WHERE key = ?', key)) ? 409 : 404);
}

/** Leaves in the ranking what the last progress of a player says. It writes only if something changes, because the free plan counts it. */
async function rank(db, key, shown, save) {
  const file = parse(save);
  const best = runOf(file);
  if (!best) return run(db, 'DELETE FROM ranking WHERE key = ? AND banned = 0', key);
  const name = saysName(file) && !isRude(shown) ? shown : '';
  // Before the row, so that nobody is there without a number.
  if (!name) await run(db, 'INSERT INTO anonymous (key) SELECT ?1 WHERE NOT EXISTS (SELECT 1 FROM anonymous WHERE key = ?1)', key);
  return run(db, `INSERT INTO ranking (key, name, waves, score, at) VALUES (?1, ?2, ?3, ?4, ?5)
    ON CONFLICT (key) DO UPDATE SET name = excluded.name, waves = excluded.waves, score = excluded.score,
      at = CASE WHEN score <> excluded.score THEN excluded.at ELSE at END
    WHERE score <> excluded.score OR name <> excluded.name`,
    key, name, best.waves, scoreOf(best), new Date().toISOString());
}

async function ranking(db, { key }) {
  // What it has may be from before the rules of now, and the game does not send again what has not changed.
  const player = isKey(key) && await run(db, 'SELECT shown, save FROM players WHERE key = ?', key);
  if (player) await rank(db, key, player.shown, player.save);
  const top = await all(db, 'SELECT key, name, number, score FROM ranking LEFT JOIN anonymous USING (key) WHERE banned = 0 ORDER BY score DESC, at, id LIMIT ?', TOP);
  const mine = isKey(key) && await run(db, 'SELECT id, name, number, score, at FROM ranking LEFT JOIN anonymous USING (key) WHERE key = ? AND banned = 0', key);
  const ahead = mine && await run(db, 'SELECT COUNT(*) AS count FROM ranking WHERE banned = 0 AND (score > ?1 OR score = ?1 AND (at < ?2 OR at = ?2 AND id < ?3))', mine.score, mine.at, mine.id);
  return answer(200, {
    top: top.map((row) => ({ name: row.name, anonymous: numberOf(row), you: row.key === key, ...partsOf(row.score) })),
    place: ahead ? ahead.count + 1 : 0, anonymous: mine ? numberOf(mine) : 0, ...partsOf(mine ? mine.score : 0),
  });
}

/** Zero for whoever says their name. */
const numberOf = ({ name, number }) => (name ? 0 : number);

/** The first row, or undefined. */
const run = async (db, query, ...values) => (await all(db, query, ...values))[0];

/** It creates the tables the first time, so that nothing has to be done by hand after a deploy. */
async function all(db, query, ...values) {
  const ask = async () => (await db.prepare(query).bind(...values).all()).results;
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
