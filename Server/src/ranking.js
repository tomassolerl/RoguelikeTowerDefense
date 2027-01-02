// Who has got furthest. The game says it inside each progress, so it needs no question of its own: what the server keeps here
// always comes from the last progress that it has.
import { LIMITS } from './limits.js';

// The same as "ranking" in balance.json, which the game uses to choose the best run of each player. A test compares them.
export const WAVE = 100000000000;
export const MONEY = 25;

/** A single number for the order. The waves weigh more than all the rest can, and everything is whole, so nothing is rounded. */
export const scoreOf = ({ waves, points, money }) => waves * WAVE + Math.min(WAVE - 1, points * waves + money * MONEY);

/** What the players see of a score: how far, and the points that decide among those of the same wave. */
export const partsOf = (score) => ({ waves: Math.floor(score / WAVE), points: score % WAVE });

// What the player has answered. 2 is the "no" of the first 1.3, which promised that they would not appear, so they do not until the game asks again.
const WITH_NAME = 1;
const ANONYMOUS = 3;

export const saysName = (file) => file.ranking === WITH_NAME;

/** The run to show, or null if there is none or it should not be there: the player has not answered, or has used the buttons of development. */
export function runOf(file) {
  if (file.ranking !== WITH_NAME && file.ranking !== ANONYMOUS || file.tampered !== false) return null;
  const run = file.best;
  return run && isPossible(run) ? run : null;
}

/** Whether the game can give that. It only stops the careless: nobody can tell for certain a run that was played from one that was made up. */
export function isPossible({ waves, points, money }) {
  if (![waves, points, money].every((n) => Number.isInteger(n) && n >= 0)) return false;
  return waves > 0 && waves <= LIMITS.length && points <= LIMITS[waves - 1][0] && money <= LIMITS[waves - 1][1];
}
