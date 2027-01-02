// The events, on the real server, with one that is already open and closes while the tests run.
import assert from 'node:assert/strict';
import { after, before, test } from 'node:test';
import { unstable_startWorker } from 'wrangler';
import { calendarOf, EVENTS, TEST_EVENTS, timeOf } from '../src/events.js';

const DEVICE = 'a'.repeat(32);
const PASSWORD = 'una contraseña larga';
const HOUR = 60 * 60 * 1000;
const OPEN_SECONDS = 8;

let worker;
let end;
before(async () => {
  const start = Date.now() - 60 * 1000;
  const minutes = 1 + OPEN_SECONDS / 60;
  end = start + minutes * 60 * 1000;
  const bindings = { ADMIN_PASSWORD: PASSWORD, TEST_START: new Date(start).toISOString(), TEST_MINUTES: String(minutes) };
  worker = await unstable_startWorker({
    config: 'wrangler.jsonc', bindings: Object.fromEntries(Object.entries(bindings).map(([name, value]) => [name, { type: 'plain_text', value }])),
    dev: { persist: false, server: { port: 0 }, logLevel: 'error' },
  });
});
after(() => worker.dispose());

let address = 0;
async function post(path, body) {
  const response = await worker.fetch('http://server' + path, { method: 'POST', body: JSON.stringify(body), headers: { 'CF-Connecting-IP': `address ${++address}` } });
  return { status: response.status, ...(await response.json()) };
}
const saveOf = (more) => JSON.stringify({ version: 11, troops: [], tampered: false, ranking: 1, ...more });
const enter = (name, more) => post('/new', { name, save: saveOf(more), device: DEVICE });
const look = (made) => post('/event', { key: made?.key });
const play = (made, number, waves, points = 100, money = 300) => post('/event-run', { key: made.key, number, waves, points, money });
const admin = (options = {}) => worker.fetch('http://server/admin', {
  redirect: 'manual', ...options,
  headers: { 'CF-Connecting-IP': `address ${++address}`, Authorization: 'Basic ' + Buffer.from('x:' + PASSWORD).toString('base64'), ...options.headers },
});

test('the times are those of Spain, in winter and in summer', () => {
  const at = (text) => new Date(timeOf(text)).toISOString();
  assert.equal(at('2027-01-02T20:00'), '2027-01-02T19:00:00.000Z');
  assert.equal(at('2027-07-05T00:00'), '2027-07-04T22:00:00.000Z');
  // The clocks change between these two.
  assert.equal(timeOf('2027-04-03T19:00') - timeOf('2027-03-27T19:00'), 7 * 24 * HOUR - HOUR);
});

// Tomás: from Saturday at 20:00 to the next one at 19:00.
test('the events that are planned last a week and do not overlap', () => {
  const calendar = calendarOf({});
  calendar.forEach((event, i) => {
    assert.equal(event.end - event.start, (7 * 24 - 1) * HOUR);
    assert.ok(i === 0 || event.start >= calendar[i - 1].end && event.number > calendar[i - 1].number);
  });
  assert.equal(new Set(EVENTS.map((e) => e.skin)).size, EVENTS.length);
  assert.equal(new Date(calendar[0].start).toISOString(), '2027-01-02T19:00:00.000Z');
});

test('the test builds have one after another', (t) => {
  t.mock.timers.enable({ apis: ['Date'], now: Date.parse('2027-01-02T15:30:00Z') });
  const calendar = calendarOf(TEST_EVENTS);
  assert.deepEqual(calendar.map((e) => new Date(e.start).toISOString().slice(11, 16)), ['11:00', '13:00', '15:00', '17:00']);
  assert.ok(calendar.every((e, i) => e.end - e.start === 110 * 60 * 1000 && (i === 0 || e.number > calendar[i - 1].number)));
});

test('an event from its first run to its prizes', async () => {
  const anyone = await look();
  const { event } = anyone;
  assert.deepEqual([anyone.status, anyone.last, anyone.next, anyone.skins, event.top, event.place], [200, null, 0, [], [], 0]);
  assert.ok(event.left > 0 && event.left <= OPEN_SECONDS && event.skin === EVENTS[0].skin && event.generation === EVENTS[0].generation);
  assert.ok(Number.isInteger(event.seed) && event.seed > 0 && event.seed < 2 ** 28);

  assert.deepEqual(event.cats, Object.entries(EVENTS[0].cats).map(([id, upgrades]) => ({ id, upgrades })));

  const players = await Promise.all(Array.from({ length: 7 }, (_, i) => enter('Jugador ' + i, i === 1 ? { ranking: 3 } : {})));
  const n = event.number;
  for (let i = 0; i < 7; i++) assert.equal((await play(players[i], n, 50 - i)).status, 200);
  // The same for everybody, and only the best attempt counts.
  assert.equal((await look(players[6])).event.seed, event.seed);
  assert.equal((await look(players[6])).event.place, 7);
  await play(players[6], n, 46, 9000);
  assert.equal((await look(players[6])).event.place, 5);
  await play(players[6], n, 3);
  const mine = (await look(players[6])).event;
  assert.deepEqual([mine.place, mine.waves, mine.top.length, mine.top[4].you, mine.top[4].name], [5, 46, 5, true, 'Jugador 6']);
  assert.ok(mine.top[1].name === '' && mine.top[1].anonymous > 0);
  assert.ok(!JSON.stringify(mine).includes(players[6].key));
  // Nothing of it goes to the global ranking, nor to the prizes until it ends.
  assert.equal((await post('/ranking', { key: players[0].key })).place, 0);
  assert.deepEqual((await look(players[0])).skins, []);
  // Whoever hides their name later is hidden here too.
  await post('/save', { key: players[2].key, save: saveOf({ ranking: 3 }), device: DEVICE, revision: 1 });
  assert.equal((await look()).event.top[2].name, '');

  assert.equal((await play(players[0], n + 1, 10)).status, 410);
  assert.equal((await play(players[0], String(n), 10)).status, 410);
  assert.equal((await play({ key: DEVICE }, n, 10)).status, 404);
  for (const wrong of [[141], [3, 1e6], [3, 1, 1e6], [0], ['9'], [2.5]]) assert.equal((await play(players[0], n, ...wrong)).status, 400, String(wrong));

  // Taken out: of this one, of the ranking and of whatever comes later.
  const html = await (await admin()).text();
  assert.match(html, new RegExp(`Evento ${n}`));
  const id = /Jugador 0<td>Infinito, 10[\s\S]*?name="id" value="(\d+)"/.exec(html)[1];
  const press = (out) => admin({ method: 'POST', body: new URLSearchParams({ of: 'event_runs', id, out }).toString(), headers: { Origin: 'http://server' } });
  assert.equal((await press('1')).status, 303);
  assert.equal((await look(players[0])).event.place, 0);
  await play(players[0], n, 60);
  assert.equal((await look(players[0])).event.place, 0);
  await post('/save', { key: players[0].key, save: saveOf({ best: { waves: 30, points: 100, money: 100 } }), device: DEVICE, revision: 1 });
  assert.equal((await post('/ranking', { key: players[0].key })).place, 0);

  await new Promise((done) => setTimeout(done, end - Date.now() + 200));
  assert.equal((await play(players[5], n, 99)).status, 410);
  const [first, sixth, out] = [await look(players[1]), await look(players[5]), await look(players[0])];
  assert.deepEqual([first.event, first.next, first.last.number, first.last.place, first.skins], [null, 0, n, 1, [EVENTS[0].skin]]);
  assert.ok(!('seed' in first.last) && !('cats' in first.last));
  assert.deepEqual([sixth.last.place, sixth.skins], [6, []]);
  assert.deepEqual([out.last.place, out.skins], [0, []]);
  // The fifth of those who stay.
  assert.deepEqual((await look(players[4])).skins, [EVENTS[0].skin]);
});

test('the test builds never reach the players, nor the players them', async () => {
  const best = { waves: 30, points: 2000, money: 500 };
  const body = { name: 'Solo de prueba', save: saveOf({ best }), device: DEVICE };
  const before = await post('/ranking', {});
  const made = await post('/test/new', body);
  assert.equal(made.status, 201);
  assert.deepEqual(await post('/ranking', {}), before);
  assert.equal((await post('/load', { key: made.key })).status, 404);
  assert.equal((await post('/join', { name: made.name, tag: made.tag })).status, 404);
  assert.equal((await post('/test/load', { key: made.key })).status, 200);

  const real = await enter('Solo de verdad');
  assert.equal((await post('/test/load', { key: real.key })).status, 404);
  const { event, next } = await post('/test/event', { key: made.key });
  // Ten minutes in every two hours there is none.
  if (!event) return assert.ok(next > 0);
  assert.ok(event.left <= 110 * 60);
  assert.equal(event.seed, Number(TEST_EVENTS.TEST_SEED));
  const run = { number: event.number, ...best };
  assert.equal((await post('/test/event-run', { key: real.key, ...run })).status, 404);
  assert.equal((await post('/event-run', { key: made.key, ...run })).status, 410);
  assert.equal((await post('/test/event-run', { key: made.key, ...run })).status, 200);
  assert.equal((await post('/test/event', { key: made.key })).event.place, 1);
  assert.notEqual((await look(real)).event?.number, event.number);
});
