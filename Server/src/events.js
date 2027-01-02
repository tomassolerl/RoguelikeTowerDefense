// The events: the same run for everybody during some days, and a skin for the best ones. They open and close by themselves.

/** One for each skin. "from" is a Monday, in Spain. The game has to have the drawings of the skin, so a new event needs a new version of it. */
export const EVENTS = [
  // "generation" is that of balance.json: with another one, the same seed gives another run. Do not raise it in the middle of an event.
  { number: 1, skin: 'basic_cat_tortie', from: '2027-01-04', days: 14, generation: 13 },
];

/** How many get the skin. */
export const PRIZES = 5;

const MINUTE = 60 * 1000;
const HOUR = 60 * MINUTE;
const DAY = 24 * HOUR;
const MAX_SEED = (1 << 28) - 1;

const CLOCK = new Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/Madrid', hour: '2-digit', hourCycle: 'h23' });

/** When a day starts in Spain, which is one or two hours ahead of UTC. */
export function startOf(date, daysLater = 0) {
  const midnight = Date.parse(date + 'T00:00:00Z') + daysLater * DAY;
  return [1, 2].map((ahead) => midnight - ahead * HOUR).find((time) => Number(CLOCK.format(time)) === 0);
}

/**
 * All of them, with when they start and end. To test on a computer, TEST_START and TEST_MINUTES put a short one in their place:
 * see "Probar los eventos", in the README. The published server has neither.
 */
export function calendarOf(env) {
  const start = Date.parse(env.TEST_START ?? '');
  const minutes = Number(env.TEST_MINUTES);
  if (start > 0 && minutes > 0) return [{ ...EVENTS[0], number: Math.floor(start / MINUTE), start, end: start + minutes * MINUTE }];
  return EVENTS.map((event) => ({ ...event, start: startOf(event.from), end: startOf(event.from, event.days) }));
}

/** The seed of an event is not here, because everybody can read this: the server draws it when the event opens. */
export const newSeed = () => 1 + (crypto.getRandomValues(new Uint32Array(1))[0] % MAX_SEED);
