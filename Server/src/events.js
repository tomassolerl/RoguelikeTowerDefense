// The events: the same run for everybody during some days, and a skin for the best ones. They open and close by themselves.

/**
 * One for each skin: the game has to have its drawings, so a new event needs a new version of it. "from" and "to" are times of Spain.
 * "generation" is that of balance.json: with another one, the same seed gives another run. Do not raise it in the middle of an event.
 * "cats" are what everybody plays with: the last upgrade of each branch, and the ones before come with it. The four cats that every
 * player has are always there, but without upgrades if they are not here. How to choose them, in "Añadir un evento", in the README.
 */
export const EVENTS = [
  {
    number: 1, skin: 'basic_cat_tortie', from: '2027-01-02T20:00', to: '2027-01-09T19:00', generation: 13,
    cats: {
      basic_cat: ['4a', '4b'], stone_cat: ['4a', '4b'], float_cat: ['4a'], sick_cat: ['4b'],
      bowling_cat: ['5b'], laser_cat: ['5a'], kite_cat: ['5c'],
    },
  },
];

/** How many get the skin. */
export const PRIZES = 5;

const MINUTE = 60 * 1000;
const HOUR = 60 * MINUTE;
const MAX_SEED = (1 << 28) - 1;

const CLOCK = new Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/Madrid', day: '2-digit', hour: '2-digit', hourCycle: 'h23' });

/** When it is that time in Spain, which is one or two hours ahead of UTC. */
export function timeOf(text) {
  const there = Date.parse(text + 'Z');
  const [day, hour] = [text.slice(8, 10), text.slice(11, 13)];
  return [1, 2].map((ahead) => there - ahead * HOUR).find((time) => {
    const parts = Object.fromEntries(CLOCK.formatToParts(time).map((part) => [part.type, part.value]));
    return parts.day === day && parts.hour === hour;
  });
}

/**
 * All of them, with when they start and end. To test, TEST_START and TEST_MINUTES put a short one in their place, and TEST_EVERY
 * starts another every so many minutes: see "Probar los eventos", in the README. The published server only has them under /test.
 */
export function calendarOf(env) {
  const start = Date.parse(env.TEST_START ?? '');
  const minutes = Number(env.TEST_MINUTES);
  const every = Number(env.TEST_EVERY) || 0;
  if (start > 0 && minutes > 0) {
    // Up to the one after the last that has started.
    const count = every > 0 ? Math.max(0, Math.floor((Date.now() - start) / (every * MINUTE)) + 1) + 1 : 1;
    return Array.from({ length: count }, (_, i) => start + i * every * MINUTE)
      .map((from) => ({ ...EVENTS[0], seed: Number(env.TEST_SEED) || 0, number: Math.floor(from / MINUTE), start: from, end: from + minutes * MINUTE }));
  }
  return EVENTS.map((event) => ({ ...event, start: timeOf(event.from), end: timeOf(event.to) }));
}

/**
 * The ones of the test builds: from an even hour of Spain in winter, 110 minutes open and 10 closed, one after another. The seed is
 * about as hard as the one of a real event, and always the same.
 */
export const TEST_EVENTS = { TEST_START: '2027-01-02T11:00:00Z', TEST_MINUTES: '110', TEST_EVERY: '120', TEST_SEED: '189769376' };

/** The seed of an event is not here, because everybody can read this. If nobody has left one in the database, the first who asks draws it. */
export const newSeed = () => 1 + (crypto.getRandomValues(new Uint32Array(1))[0] % MAX_SEED);
