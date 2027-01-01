// A player is a name that they choose and a tag of 3 characters that the server adds, such as Tomás#4YN.

// I, L, O and U are out, because they look like 1, 1, 0 and V. PlayerName.cs, in the game, reads the same ones.
const CHARACTERS = '0123456789ABCDEFGHJKMNPQRSTVWXYZ';
const TAG_LENGTH = 3;

const MAX_NAME = 16;
const MIN_NAME = 6;
// Two characters of these are already a whole name.
const SHORT_ALPHABETS = /[\p{Script=Han}\p{Script=Hiragana}\p{Script=Katakana}\p{Script=Hangul}]/u;
const MIN_SHORT_NAME = 2;

/** The name as the player sees it, or null if it is not good. They may use any alphabet. */
export function cleanName(text) {
  if (typeof text !== 'string' || text.length > 100) return null;
  const name = text.normalize('NFKC').trim().replace(/\s+/g, ' ');
  // Letters, the marks that some alphabets put over them, and digits.
  if (!/^[\p{L}\p{M}\p{N} _.-]+$/u.test(name) || !/[\p{L}\p{N}]/u.test(name)) return null;
  const length = [...name].length;
  return length >= (SHORT_ALPHABETS.test(name) ? MIN_SHORT_NAME : MIN_NAME) && length <= MAX_NAME ? name : null;
}

/** What two names have in common when they count as the same one: capitals and accents make no difference. */
export const keyOf = (name) => name.normalize('NFD').replace(/[\u0300-\u036f]/g, '').normalize('NFC').toLowerCase();

export const newTag = () => [...crypto.getRandomValues(new Uint8Array(TAG_LENGTH))].map((byte) => CHARACTERS[byte & 31]).join('');

/** Only as the game sends it, in capitals. */
export const isTag = (text) => typeof text === 'string' && text.length === TAG_LENGTH && [...text].every((c) => CHARACTERS.includes(c));
