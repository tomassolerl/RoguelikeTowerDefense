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
  worker = await unstable_startWorker({ config: 'wrangler.jsonc', bindings: { ADMIN_PASSWORD: { type: 'plain_text', value: 'una contraseña larga' } }, dev: { persist: false, server: { port: 0 }, logLevel: 'error' } });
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

// ---- The ranking. All the tests share it, so each one only looks at its own players.

let runs = 0;
const rankedSave = (waves, { points = 100, money = 300, ...more } = {}) =>
  JSON.stringify({ version: 10, troops: [], n: ++runs, tampered: false, ranking: 1, best: { waves, points, money }, ...more });
const enter = (name, save) => post('/new', { name, save, device: PHONE });
const again = (made, save) => post('/save', { key: made.key, save, device: PHONE, revision: 1 });
const placeOf = async (made) => (await post('/ranking', { key: made.key })).place;

test('the ranking puts first whoever got further, and then the best score', async () => {
  const good = await enter('Segunda', rankedSave(100, { points: 9000 }));
  const further = await enter('Primera', rankedSave(101, { points: 0, money: 0 }));
  const poor = await enter('Tercera', rankedSave(100, { points: 9000, money: 299 }));
  const late = await enter('Cuarta', rankedSave(100, { points: 9000, money: 299 }));
  const { top, place } = await post('/ranking', { key: good.key });
  assert.deepEqual(top.map(({ name, you }) => ({ name, you })), [{ name: 'Primera', you: false }, { name: 'Segunda', you: true }, { name: 'Tercera', you: false }, { name: 'Cuarta', you: false }].slice(0, 5));
  assert.deepEqual([top[0].waves, top[0].points, top[1].waves], [101, 0, 100]);
  assert.deepEqual([place, await placeOf(further), await placeOf(poor), await placeOf(late)], [2, 1, 3, 4]);
  await again(late, rankedSave(102));
  assert.equal(await placeOf(late), 1);
});

test('whoever is not among the first ones knows their place, and nobody sees tags or keys', async () => {
  for (let i = 0; i < 6; i++) await enter('Delante ' + i, rankedSave(60 + i));
  const made = await enter('Detrás', rankedSave(50));
  const answer = await post('/ranking', { key: made.key });
  assert.equal(answer.top.length, 5);
  assert.ok(answer.place > 5 && !answer.top.some((row) => row.you));
  assert.deepEqual([...new Set(answer.top.flatMap((row) => Object.keys(row)))], ['name', 'anonymous', 'you', 'waves', 'points']);
  assert.equal(answer.waves, 50);
  assert.ok(answer.points > 0 && answer.points < 1e9);
  for (const key of ['', undefined, PHONE, "' OR 1=1 --"]) {
    const anyone = await post('/ranking', { key });
    assert.deepEqual([anyone.status, anyone.place + anyone.waves + anyone.points, anyone.top.some((row) => row.you)], [200, 0, false]);
  }
});

test('only without buttons of development and with a run that can be', async () => {
  const good = rankedSave(70);
  const made = await enter('Visible', good);
  for (const more of [{ tampered: true }, { tampered: undefined }, { best: null }, { best: 'x' }, { best: { waves: 0, points: 0, money: 0 } },
    { best: { waves: 141, points: 1, money: 1 } }, { best: { waves: 3, points: 1e6, money: 1 } }, { best: { waves: 3, points: 1, money: 1e6 } },
    { best: { waves: 3.5, points: 1, money: 1 } }, { best: { waves: '9', points: 1, money: 1 } }, { best: { waves: 3, points: -1, money: 1 } }]) {
    assert.equal((await again(made, rankedSave(70))).status, 200);
    assert.ok((await placeOf(made)) > 0);
    assert.equal((await again(made, rankedSave(70, more))).status, 200);
    assert.equal(await placeOf(made), 0, JSON.stringify(more));
  }
  // The 1.2, which knows nothing about it.
  const old = await create('Antigua');
  assert.equal((await post('/load', { key: old.key })).status, 200);
  assert.equal(await placeOf(old), 0);
});

test('whoever keeps their name is anonymous, with a number that is always the same', async () => {
  const secret = { ranking: 3 };
  const first = await enter('Secreto uno', rankedSave(130, secret));
  const second = await enter('Secreto dos', rankedSave(131, secret));
  const look = async (made) => {
    const { top, anonymous, place } = await post('/ranking', { key: made.key });
    assert.equal(top[place - 1].anonymous, anonymous);
    assert.ok(!anonymous || !top[place - 1].name);
    return [top[place - 1].name, anonymous];
  };
  const [, number] = await look(first);
  assert.ok(number > 0);
  assert.deepEqual(await look(second), ['', number + 1]);
  assert.ok(!JSON.stringify(await post('/ranking', { key: second.key })).includes('Secreto'));
  // Another place, and then another choice.
  await again(first, rankedSave(132, secret));
  assert.deepEqual(await look(first), ['', number]);
  await again(first, rankedSave(132));
  assert.deepEqual(await look(first), ['Secreto uno', 0]);
  const third = await enter('Secreto tres', rankedSave(133, secret));
  assert.deepEqual(await look(third), ['', number + 2]);
  await again(first, rankedSave(132, secret));
  assert.deepEqual(await look(first), ['', number]);
  assert.match(await (await visit()).text(), new RegExp(`Anónimo\\(${number}\\)`));
  // The last number, out of the ranking: nobody else gets it, and it comes back with its player.
  await again(third, rankedSave(1, { tampered: true }));
  assert.equal(await placeOf(third), 0);
  const fourth = await enter('Secreto cuatro', rankedSave(134, secret));
  assert.deepEqual(await look(fourth), ['', number + 3]);
  await again(third, rankedSave(133, secret));
  assert.deepEqual(await look(third), ['', number + 2]);
  const many = await Promise.all(Array.from({ length: 8 }, (_, i) => enter('A la vez ' + i, rankedSave(20, secret))));
  const numbers = await Promise.all(many.map(async (made) => (await post('/ranking', { key: made.key })).anonymous));
  assert.equal(new Set(numbers).size, 8);
  for (const made of [first, second, third, fourth]) await again(made, rankedSave(10));
});

test('whoever has not answered, or said no to the first 1.3, is anonymous too', async () => {
  for (const choice of [0, 2, undefined, 'x']) {
    const made = await enter('Mudo ' + choice, rankedSave(25, { ranking: choice }));
    const { place, anonymous } = await post('/ranking', { key: made.key });
    assert.ok(place > 0 && anonymous > 0, String(choice));
  }
});

test('a new name or number does not change who got there first', async () => {
  const one = await enter('Empate uno', rankedSave(90));
  const two = await enter('Empate dos', rankedSave(90));
  const before = await placeOf(one);
  await again(one, rankedSave(90, { ranking: 3 }));
  assert.deepEqual([await placeOf(one), await placeOf(two)], [before, before + 1]);
});

test('rude names cannot be chosen', async () => {
  for (const name of ['Hijo de Puta', 'PUTA madre', 'p.u.t.a. gato', 'Gilipollas', 'G1l1p0ll4s', 'Cabrón 33', 'mierdaaaa', 'el coño azul', 'Fuck you', 'fuuuuck you', 'F-u-c-k cats', 'big sh1t',
    'puta123', '傻逼猫', '操你妈', '死ね', 'シネ', 'バカヤロウ', 'マンコ猫'])
    assert.equal((await enter(name, saveOf(1))).status, 422, name);
  for (const name of ['Diputado Gato', 'Disputa', 'Computo', 'Pussycat', 'Scunthorpe'.replace('cunt', 'kunt'), 'Cockatoo', 'Classic', 'Reputación', 'Nigeria 99', 'Cono de luz', 'Essex cat', 'Dickens',
    'やくそく', 'ばかり猫', 'しまねこ', '小白猫', '猫の王様', 'Tomasín', 'Zorrito', 'Penelope', 'Analisis', 'Massimo'])
    assert.equal((await enter(name, saveOf(1))).status, 201, name);
});

// ---- The page to take players out

const PASSWORD = 'una contraseña larga';
const auth = (password) => 'Basic ' + Buffer.from('tomás:' + password).toString('base64');
const visit = (options = {}, password = PASSWORD) =>
  worker.fetch('http://server/admin', { redirect: 'manual', ...options, headers: { 'CF-Connecting-IP': `address ${++address}`, ...(password && { Authorization: auth(password) }), ...options.headers } });

test('the page takes a player out for good, and lets them in again', async () => {
  const made = await enter('Tramposo', rankedSave(139));
  assert.equal(await placeOf(made), 1);
  const html = await (await visit()).text();
  assert.ok(!html.includes(made.key) && !html.includes('#' + made.tag));
  const id = /Tramposo<td>Infinito, 99[\s\S]*?name="id" value="(\d+)"/.exec(html)[1];
  const press = (out, origin = 'http://server', password) =>
    visit({ method: 'POST', body: new URLSearchParams({ id, out }).toString(), headers: { Origin: origin, 'Content-Type': 'application/x-www-form-urlencoded' } }, password);
  assert.equal((await press('1', 'http://evil.example')).status, 403);
  assert.equal((await press('1', undefined, 'otra contraseña larga')).status, 401);
  assert.equal(await placeOf(made), 1);
  assert.equal((await press('1')).status, 303);
  assert.equal(await placeOf(made), 0);
  // Not even after erasing everything and playing again.
  await again(made, rankedSave(1, { ranking: 0 }));
  await again(made, rankedSave(140));
  assert.equal(await placeOf(made), 0);
  assert.equal((await post('/load', { key: made.key })).status, 200);
  assert.equal((await press('0')).status, 303);
  assert.equal(await placeOf(made), 1);
});

test('the page needs its password', async () => {
  for (const password of [null, '', 'x', PASSWORD + ' ']) assert.equal((await visit({}, password)).status, 401, String(password));
  assert.equal((await visit({ headers: { Authorization: 'Basic %%%' } })).status, 401);
  const statuses = await Promise.all(Array.from({ length: 35 }, () => visit({ headers: { 'CF-Connecting-IP': 'guesser' } }, 'wrong').then((r) => r.status)));
  assert.ok(statuses.includes(429));
  assert.equal((await visit({ headers: { 'CF-Connecting-IP': 'guesser' } })).status, 429);
});
