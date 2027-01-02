// The names that must not be seen in the ranking, in the four languages of the game. A list never catches everything: for the
// rest, whoever keeps the server can take a player out in /admin. To add a word, write it in small letters and without accents.
import { keyOf } from './names.js';

// Wherever they are in the name. Only the ones that are not part of any good word.
const ANYWHERE = [
  // Spanish
  'hijoputa', 'hijodeputa', 'hijaputa', 'putamadre', 'mierda', 'cabron', 'gilipolla', 'maricon', 'subnormal', 'imbecil', 'pendej', 'chingad',
  'chingat', 'comemela', 'chupamela', 'follador', 'negrata', 'sudaca', 'pedofil', 'mamahuevo', 'malparid', 'hdp123',
  // English
  'fuck', 'shit', 'bitch', 'cunt', 'nigger', 'nigga', 'faggot', 'whore', 'asshole', 'arsehole', 'wanker', 'motherf', 'blowjob', 'dickhead', 'pedophil',
  'paedophil', 'porn', 'hitler', 'rapist',
  // Chinese, also as it is written with letters
  '傻逼', '傻b', '煞笔', '傻屄', '操你', '操逼', '肏', '草泥马', '尼玛', '你妈', '他妈', '妈的', '婊子', '贱人', '贱货', '王八蛋', '混蛋', '狗屎', '狗日', '去死', '鸡巴', '屌', '屄',
  '脑残', '白痴', '强奸', '妓女', '肛交', 'shabi', 'caonima', 'nimabi',
  // Japanese. The katakana count as hiragana.
  '死ね', '殺す', '糞', 'ちんこ', 'ちんぽ', 'ちんちん', 'まんこ', 'きちがい', '気違い', 'がいじ', '馬鹿野郎', 'ばかやろう', 'くそやろう', 'くそったれ', '売春', 'れいぷ', '強姦', 'せっくす', 'おっぱい', 'うんこ',
];

// Only as a whole word, because they are also inside good ones, such as «disputa», «pussycat» or «やくそく».
const WORDS = [
  'puta', 'puto', 'putas', 'putos', 'putita', 'putito', 'putero', 'polla', 'pollas', 'marica', 'maricas', 'coño', 'pene', 'verga', 'follar', 'folla', 'joder', 'culo',
  'idiota', 'zorron', 'mongolo', 'retrasado', 'retrasada', 'violador', 'nazi', 'nazis', 'hdp', 'picha', 'chocho', 'tetas',
  'fag', 'fags', 'dick', 'dicks', 'cock', 'cocks', 'pussy', 'slut', 'sluts', 'bastard', 'twat', 'rape', 'retard', 'retarded', 'penis', 'vagina', 'cum', 'tits', 'boobs',
  'ass', 'arse', 'sex', 'sexo', 'anal', 'kkk',
  '操', '滚', '傻', 'しね', 'くそ', 'ばか', '馬鹿', 'ぶす', 'あほ', '変態',
];

const DIGITS = { 0: 'o', 1: 'i', 3: 'e', 4: 'a', 5: 's', 7: 't' };

const small = (text) => text.toLowerCase().replace(/[\u30a1-\u30f6]/g, (c) => String.fromCharCode(c.charCodeAt(0) - 0x60));

/** Also with digits for letters, with something between the letters or with letters repeated. */
export function isRude(name) {
  // keyOf takes the mark of the «ñ» away, which changes some words.
  for (const text of [small(name.normalize('NFC')), small(keyOf(name))])
    for (const read of [text, text.replace(/[013457]/g, (d) => DIGITS[d]), text.replace(/\p{N}/gu, ' ')])
      for (const short of [read, read.replace(/(.)\1{2,}/gu, '$1'), read.replace(/(.)\1{2,}/gu, '$1$1')]) {
        // Letters on their own make a word together, as in «p.u.t.a».
        const words = short.replace(/(?<![\p{L}\p{N}])(\p{L})[ _.-]+(?=\p{L}(?![\p{L}\p{N}]))/gu, '$1').split(/[ _.-]+/).filter(Boolean);
        const whole = words.join('');
        if (ANYWHERE.some((rude) => whole.includes(rude)) || WORDS.includes(whole) || words.some((word) => WORDS.includes(word))) return true;
      }
  return false;
}
