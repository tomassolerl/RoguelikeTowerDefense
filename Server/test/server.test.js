// Runs the real server on this computer, with a database of its own that is deleted at the end.
import assert from 'node:assert/strict';
import { after, before, test } from 'node:test';
import { unstable_startWorker } from 'wrangler';
import { cleanName, isTag, keyOf, newTag } from '../src/names.js';

const PHONE = 'a'.repeat(32);
const PC = 'b'.repeat(32);
const saveOf = (wins, version = 9) => JSON.stringify({ version, troops: [], wins });

let worker;
before(async () => {
  worker = await unstable_startWorker({ config: 'wrangler.jsonc', dev: { persist: false, server: { port: 0 }, logLevel: 'error' } });
});
after(() => worker.dispose());

// Each question comes from its own address, so that the limits of one test do not stop another.
let address = 0;
async function post(path, body, from = `address ${++address}`) {
  const response = await worker.fetch('http://server' + path, {
    method: 'POST', body: typeof body === 'string' ? body : JSON.stringify(body), headers: { 'CF-Connecting-IP': from },
  });
  return { status: response.status, headers: response.headers, ...(await response.json()) };
}

const create = (name, wins = 1) => post('/new', { name, save: saveOf(wins), device: PHONE });
const wrongFor = (tag) => (tag === '000' ? '001' : '000');

test('names of any alphabet, and nothing else', () => {
  for (const [text, name] of [['  Tomasín  ', 'Tomasín'], ['Gato  Gris', 'Gato Gris'], ['猫猫', '猫猫'], ['ねこパンチ', 'ねこパンチ'], ['ＴＯＭＡＳＩ', 'TOMASI'], ['a_b-c.9', 'a_b-c.9']])
    assert.equal(cleanName(text), name);
  for (const text of ['', 'Tomás', '猫', '      ', '------', 'más de dieciséis letras', 'abcdef#b', '<b>abcdef', 'abcdef\u202eb', '😀😀😀😀😀😀', null, 7]) assert.equal(cleanName(text), null, String(text));
  assert.equal(keyOf('TOMASÍN'), keyOf('tomasin'));
  assert.notEqual(keyOf('かき'), keyOf('がき'));
  assert.ok(isTag(newTag()) && !isTag('4yn') && !isTag('O00') && !isTag('4YNN') && !isTag(null));
});

test('a new player gets a tag, and their progress comes back with the name and the tag', async () => {
  const made = await create('Tomasín', 3);
  assert.equal(made.status, 201);
  assert.equal(made.name, 'Tomasín');
  const joined = await post('/join', { name: ' tomasin', tag: made.tag });
  assert.deepEqual([joined.status, joined.name, joined.key, joined.save, joined.revision, joined.device], [200, 'Tomasín', made.key, saveOf(3), 1, PHONE]);
  assert.equal(joined.headers.get('Access-Control-Allow-Origin'), '*');
  assert.equal((await post('/load', { key: made.key })).save, saveOf(3));
  assert.equal((await post('/join', { name: 'Tomasín', tag: wrongFor(made.tag) })).status, 404);
  assert.equal((await post('/join', { name: 'Nadie', tag: made.tag })).status, 404);
});

test('players with the same name are different', async () => {
  const [one, other] = [await create('Misifú', 1), await create('misifu', 2)];
  assert.notEqual(one.tag, other.tag);
  assert.equal((await post('/join', { name: 'misifu', tag: one.tag })).save, saveOf(1));
  assert.equal((await post('/join', { name: 'misifu', tag: other.tag })).save, saveOf(2));
});

test('a name stops whoever tries many tags, from wherever, but not the devices that are already in', async () => {
  const made = await create('Famoso');
  // The right one does not count.
  for (let i = 0; i < 35; i++) assert.equal((await post('/join', { name: 'Famoso', tag: made.tag })).status, 200);
  const statuses = (await Promise.all(Array.from({ length: 40 }, () => post('/join', { name: 'famoso', tag: wrongFor(made.tag) })))).map((a) => a.status);
  assert.equal(statuses.filter((s) => s === 404).length, 30);
  assert.equal((await post('/join', { name: 'Famoso', tag: made.tag })).status, 423);
  assert.equal((await post('/load', { key: made.key })).status, 200);
  assert.equal((await post('/save', { key: made.key, save: saveOf(2), device: PHONE, revision: 1 })).status, 200);
  const other = await create('Otro más');
  assert.equal((await post('/join', { name: 'Otro más', tag: other.tag })).status, 200);
});

test('one address cannot ask without end', async () => {
  const statuses = [];
  for (let i = 0; i < 8; i++) statuses.push((await post('/join', { name: 'Nadie', tag: '000' }, 'the same')).status);
  assert.deepEqual([statuses[0], statuses[7]], [404, 429]);
  assert.equal((await post('/join', { name: 'Nadie', tag: '000' }, 'another')).status, 404);
});

test('a device that has not seen what another saved does not cover it', async () => {
  const { key } = await create('Número 2');
  assert.equal((await post('/save', { key, save: saveOf(2), device: PC, revision: 1 })).revision, 2);
  assert.equal((await post('/save', { key, save: saveOf(9), device: PHONE, revision: 1 })).status, 409);
  assert.equal((await post('/load', { key })).save, saveOf(2));
  assert.equal((await post('/save', { key, save: saveOf(9), device: PHONE, revision: 2 })).revision, 3);
});

test('of several devices at once, only one stays', async () => {
  const { key } = await create('Número 3');
  const all = await Promise.all([PC, 'c'.repeat(32), 'd'.repeat(32)].map((device, i) => post('/save', { key, save: saveOf(i), device, revision: 1 })));
  assert.deepEqual(all.map((a) => a.status).sort(), [200, 409, 409]);
});

test('the same device can save again although the answer got lost', async () => {
  const { key } = await create('Número 4');
  await post('/save', { key, save: saveOf(2), device: PHONE, revision: 1 });
  assert.equal((await post('/save', { key, save: saveOf(3), device: PHONE, revision: 1 })).status, 200);
});

test('an older version of the game does not cover a later one', async () => {
  const { key } = await create('Número 5');
  assert.equal((await post('/save', { key, save: saveOf(1, 10), device: PHONE, revision: 1 })).status, 200);
  assert.equal((await post('/save', { key, save: saveOf(1, 9), device: PHONE, revision: 2 })).status, 409);
});

test('it refuses what is not from the game', async () => {
  const { key } = await create('Número 6');
  const good = { key, save: saveOf(1), device: PHONE, revision: 1 };
  for (const wrong of ['', 'null', '[1', { ...good, save: undefined }, { ...good, save: '{}' }, { ...good, save: 'hello' }, { ...good, save: saveOf(1, -1) },
    { ...good, device: 'x' }, { ...good, device: null }, { ...good, revision: '1' }, { ...good, key: "' OR 1=1 --" },
    { ...good, save: JSON.stringify({ version: 9, troops: ['x'.repeat(70000)] }) }])
    assert.equal((await post('/save', wrong)).status, 400, JSON.stringify(wrong).slice(0, 80));
  assert.equal((await post('/save', { ...good, key: PHONE })).status, 404);
  assert.equal((await post('/load', { key: PHONE })).status, 404);
  assert.equal((await create('a#b')).status, 422);
  assert.equal((await post('/constructor', good)).status, 404);
  assert.equal((await worker.fetch('http://server/load')).status, 405);
});
