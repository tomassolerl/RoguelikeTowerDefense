// Sonidos y música generados desde cero, sin muestras de terceros.
// SFX: cada sonido tiene 3 versiones, en este orden: juguete, casero, arcade.
const SEED = (() => { let s = 7; return () => (s = (s * 16807) % 2147483647) / 1073741823.5 - 1; })();
const NOISE = Float32Array.from({ length: 96000 }, SEED);

function noiseBuffer(c) {
  if (!c.noise) { c.noise = c.createBuffer(1, NOISE.length, c.sampleRate); c.noise.copyToChannel(NOISE, 0); }
  return c.noise;
}
function env(c, o, t, d, g, a = 0.004) {
  const n = c.createGain();
  n.gain.setValueAtTime(0, t);
  n.gain.linearRampToValueAtTime(g, t + a);
  n.gain.exponentialRampToValueAtTime(g * 0.001, t + Math.max(d, a + 0.01));
  n.connect(o);
  return n;
}
// Tono que va de la frecuencia f a la f2
function tone(c, o, t, f, f2, d, g, type = 'sine', a) {
  const s = c.createOscillator();
  s.type = type;
  s.frequency.setValueAtTime(f, t);
  s.frequency.exponentialRampToValueAtTime(f2, t + d);
  s.connect(env(c, o, t, d, g, a));
  s.start(t); s.stop(t + d + 0.02);
  return s;
}
// Ruido filtrado: golpes, roces, agua
function hiss(c, o, t, f, f2, d, g, type = 'bandpass', q = 1, a) {
  const s = c.createBufferSource(), b = c.createBiquadFilter();
  s.buffer = noiseBuffer(c); s.loop = true;
  b.type = type; b.Q.value = q;
  b.frequency.setValueAtTime(f, t);
  b.frequency.exponentialRampToValueAtTime(f2, t + d);
  s.connect(b).connect(env(c, o, t, d, g, a));
  s.start(t, (t * 0.37 + f / 9000) % 1.5); s.stop(t + d + 0.02);
}
const run = (c, o, t, notes, gap, d, g, type, a) => notes.forEach((f, i) => tone(c, o, t + i * gap, f, f, d, g, type, a));
const mar = (c, o, t, f, g = 0.6) => { tone(c, o, t, f, f, 0.35, g); tone(c, o, t, f * 3.9, f * 3.9, 0.06, g * 0.4); };
const bell = (c, o, t, f, g = 0.4, d = 1) => { tone(c, o, t, f, f, d, g); tone(c, o, t, f * 2.76, f * 2.76, d * 0.4, g * 0.35); };
const knock = (c, o, t, f, g = 0.8) => { tone(c, o, t, f, f * 0.6, 0.09, g); hiss(c, o, t, f * 6, f * 4, 0.03, g * 0.7); };
const arp = (notes, gap, d) => (c, o, t) => { run(c, o, t, notes, gap, d, 0.3, 'square'); };
const drops = (c, o, t, n, g) => { for (let i = 0; i < n; i++) { const f = 500 + (i * 377) % 900; tone(c, o, t + i * 0.045, f, f * 1.7, 0.06, g); } };
// Voz de gato: una sierra que pasa por dos formantes, de la «i» a la «a» y a la «u»
function meow(c, o, t, f, d, bright = 1) {
  const s = c.createOscillator(), v = c.createOscillator(), vg = c.createGain(), e = c.createGain();
  s.type = 'sawtooth';
  s.frequency.setValueAtTime(f * 0.8, t);
  s.frequency.linearRampToValueAtTime(f * 1.25, t + d * 0.3);
  s.frequency.linearRampToValueAtTime(f * 0.75, t + d);
  v.frequency.value = 7; vg.gain.value = f * 0.02; v.connect(vg).connect(s.frequency);
  e.gain.setValueAtTime(0, t);
  e.gain.linearRampToValueAtTime(0.8, t + d * 0.25);
  e.gain.setValueAtTime(0.8, t + d * 0.55);
  e.gain.linearRampToValueAtTime(0, t + d);
  e.connect(o);
  [[450, 1150, 550, 1], [2500, 1700, 950, 0.7], [3600, 3300, 2800, 0.25 * bright]].forEach(([a, b, u, g]) => {
    const q = c.createBiquadFilter(), k = c.createGain();
    q.type = 'bandpass'; q.Q.value = 6; k.gain.value = g;
    q.frequency.setValueAtTime(a, t);
    q.frequency.linearRampToValueAtTime(b, t + d * 0.4);
    q.frequency.linearRampToValueAtTime(u, t + d);
    s.connect(q).connect(k).connect(e);
  });
  s.start(t); s.stop(t + d + 0.02); v.start(t); v.stop(t + d + 0.02);
}

const FAMILIES = ['Juguete', 'Casero', 'Arcade'];
// v es el volumen relativo dentro de la mezcla
const GROUPS = [
  ['Interfaz', 'coin', [
    ['click', 'Pulsar un botón', 0.5, [
      (c, o, t) => tone(c, o, t, 420, 900, 0.06, 0.6),
      (c, o, t) => knock(c, o, t, 520, 0.6),
      (c, o, t) => tone(c, o, t, 880, 880, 0.04, 0.3, 'square')]],
    ['place', 'Colocar un gato', 0.8, [
      (c, o, t) => { tone(c, o, t, 200, 620, 0.13, 0.7); mar(c, o, t + 0.09, 784, 0.4); },
      (c, o, t) => { knock(c, o, t, 150, 1); hiss(c, o, t + 0.02, 900, 400, 0.14, 0.3); },
      arp([330, 494, 659], 0.05, 0.08)]],
    ['upgrade', 'Mejorar', 0.8, [
      (c, o, t) => [523, 659, 784, 1047].forEach((f, i) => mar(c, o, t + i * 0.07, f)),
      (c, o, t) => { hiss(c, o, t, 600, 5000, 0.22, 0.3, 'bandpass', 2, 0.12); bell(c, o, t + 0.2, 1568, 0.5, 0.9); },
      arp([392, 523, 659, 784, 1047], 0.055, 0.09)]],
    ['sell', 'Vender', 0.7, [
      (c, o, t) => { tone(c, o, t, 700, 260, 0.14, 0.5); bell(c, o, t + 0.12, 1760, 0.35, 0.4); },
      (c, o, t) => [2300, 3100, 2700, 3500].forEach((f, i) => bell(c, o, t + [0, 0.05, 0.13, 0.17][i], f, 0.3, 0.22)),
      arp([988, 1319], 0.08, 0.22)]],
    ['no', 'No se puede', 0.6, [
      (c, o, t) => { tone(c, o, t, 260, 190, 0.12, 0.6, 'triangle'); tone(c, o, t + 0.13, 200, 140, 0.17, 0.6, 'triangle'); },
      (c, o, t) => { knock(c, o, t, 110, 0.8); knock(c, o, t + 0.12, 95, 0.8); },
      (c, o, t) => run(c, o, t, [165, 131], 0.09, 0.12, 0.3, 'square')]]]],
  ['Gatos', 'basic_cat', [
    ['meow', 'Maullido al colocarlo', 0.7, [
      (c, o, t) => meow(c, o, t, 720, 0.32),
      (c, o, t) => meow(c, o, t, 520, 0.6, 1.6),
      (c, o, t) => { tone(c, o, t, 600, 1100, 0.12, 0.3, 'square'); tone(c, o, t + 0.11, 1100, 500, 0.22, 0.3, 'square'); }]],
    ['scratch', 'Zarpazo del básico', 0.45, [
      (c, o, t) => { hiss(c, o, t, 1500, 4500, 0.09, 0.6, 'bandpass', 2, 0.03); tone(c, o, t + 0.05, 500, 220, 0.06, 0.4); },
      (c, o, t) => [0, 0.022, 0.044].forEach(d => hiss(c, o, t + d, 4200, 2200, 0.06, 0.6, 'bandpass', 1.5)),
      (c, o, t) => hiss(c, o, t, 6000, 900, 0.08, 0.5, 'lowpass')]],
    ['cork', 'Piedra o corcho', 0.5, [
      (c, o, t) => { tone(c, o, t, 300, 1100, 0.05, 0.8); hiss(c, o, t, 2500, 1200, 0.03, 0.3); },
      (c, o, t) => { hiss(c, o, t, 500, 1600, 0.08, 0.4, 'bandpass', 2, 0.04); knock(c, o, t + 0.08, 380, 0.8); },
      (c, o, t) => tone(c, o, t, 900, 180, 0.09, 0.3, 'square')]],
    ['sick', 'Mancha del enfermo', 0.55, [
      (c, o, t) => [180, 240, 160].forEach((f, i) => tone(c, o, t + i * 0.07, f, f * 2.2, 0.08, 0.6)),
      (c, o, t) => { hiss(c, o, t, 900, 250, 0.22, 0.9, 'lowpass', 4); tone(c, o, t + 0.04, 120, 260, 0.1, 0.5); },
      (c, o, t) => { tone(c, o, t, 300, 90, 0.2, 0.3, 'sawtooth'); }]],
    ['water', 'Salpicadura del flotador', 0.5, [
      (c, o, t) => drops(c, o, t, 4, 0.5),
      (c, o, t) => { hiss(c, o, t, 2200, 700, 0.25, 0.6, 'bandpass', 0.7); drops(c, o, t + 0.08, 3, 0.2); },
      (c, o, t) => { hiss(c, o, t, 5000, 1500, 0.12, 0.4, 'highpass'); tone(c, o, t, 500, 1200, 0.08, 0.2, 'square'); }]],
    ['ball', 'Bola del Bolos', 0.7, [
      (c, o, t) => { tone(c, o, t, 90, 130, 0.35, 0.6, 'triangle'); [0.36, 0.41, 0.44].forEach((d, i) => mar(c, o, t + d, 620 + i * 130, 0.5)); },
      (c, o, t) => { hiss(c, o, t, 160, 260, 0.45, 1.4, 'lowpass', 2, 0.1); [0.42, 0.45, 0.5, 0.56].forEach((d, i) => knock(c, o, t + d, 700 - i * 60, 0.6)); },
      (c, o, t) => { run(c, o, t, [110, 104, 98, 92], 0.07, 0.06, 0.3, 'square'); hiss(c, o, t + 0.3, 5000, 700, 0.14, 0.5, 'lowpass'); }]],
    ['laser', 'Puntero Láser', 0.35, [
      (c, o, t) => tone(c, o, t, 1400, 1900, 0.16, 0.4),
      (c, o, t) => { tone(c, o, t, 220, 225, 0.2, 0.3, 'triangle', 0.03); tone(c, o, t, 2640, 2660, 0.2, 0.12, 'sine', 0.03); },
      (c, o, t) => tone(c, o, t, 1800, 300, 0.14, 0.25, 'square')]]]],
  ['Enemigos', 'mouse', [
    ['mouse', 'Ratón debilitado', 0.6, [
      (c, o, t) => { tone(c, o, t, 1300, 2100, 0.06, 0.5); tone(c, o, t + 0.07, 1700, 600, 0.13, 0.5); },
      (c, o, t) => { tone(c, o, t, 2400, 3100, 0.05, 0.3, 'triangle'); tone(c, o, t + 0.06, 2900, 2000, 0.07, 0.3, 'triangle'); hiss(c, o, t + 0.1, 700, 300, 0.12, 0.4); },
      (c, o, t) => run(c, o, t, [784, 523, 392], 0.045, 0.06, 0.3, 'square')]],
    ['bird', 'Pájaro debilitado', 0.6, [
      (c, o, t) => { [0, 0.07].forEach(d => tone(c, o, t + d, 2200, 3000, 0.05, 0.4)); tone(c, o, t + 0.15, 1500, 500, 0.16, 0.5); },
      (c, o, t) => { [0, 0.05, 0.1, 0.15].forEach(d => hiss(c, o, t + d, 1300, 600, 0.05, 0.6)); tone(c, o, t + 0.02, 2600, 1900, 0.1, 0.25); },
      (c, o, t) => run(c, o, t, [1319, 988, 1319, 659], 0.04, 0.05, 0.3, 'square')]],
    ['escape', 'Una presa llega a la comida', 0.75, [
      (c, o, t) => { [0, 0.1, 0.2].forEach(d => hiss(c, o, t + d, 1800, 900, 0.05, 0.6)); tone(c, o, t + 0.32, 400, 180, 0.25, 0.6, 'triangle'); },
      (c, o, t) => { [0, 0.09, 0.19, 0.27].forEach(d => { hiss(c, o, t + d, 3000, 1400, 0.045, 0.9, 'bandpass', 1.5); }); bell(c, o, t + 0.35, 900, 0.4, 0.4); },
      (c, o, t) => { tone(c, o, t, 440, 220, 0.12, 0.3, 'square'); tone(c, o, t + 0.13, 330, 130, 0.22, 0.3, 'square'); }]]]],
  ['Momentos de la partida', 'food_bowl', [
    ['wave', 'Empieza la oleada', 0.8, [
      (c, o, t) => { mar(c, o, t, 523); mar(c, o, t + 0.14, 523); mar(c, o, t + 0.28, 784, 0.8); },
      (c, o, t) => [0, 0.07, 0.14, 0.21, 0.36].forEach((d, i) => { hiss(c, o, t + d, 1800, 1400, 0.09, 0.4 + i * 0.12); tone(c, o, t + d, 180, 150, 0.09, 0.4); }),
      arp([262, 262, 392, 523], 0.09, 0.12)]],
    ['clear', 'Oleada superada', 0.8, [
      (c, o, t) => [659, 784, 988, 1319].forEach((f, i) => mar(c, o, t + [0, 0.1, 0.2, 0.36][i], f)),
      (c, o, t) => [784, 1175].forEach((f, i) => bell(c, o, t + i * 0.16, f, 0.5, 1.1)),
      arp([523, 659, 784, 659, 1047], 0.08, 0.13)]],
    ['boss', 'Aparece el jefe', 0.9, [
      (c, o, t) => { [147, 139, 131].forEach((f, i) => { tone(c, o, t + i * 0.24, f, f * 0.97, 0.24, 0.6, 'triangle', 0.02); tone(c, o, t + i * 0.24, f * 2, f * 1.95, 0.2, 0.2, 'triangle'); }); tone(c, o, t + 0.75, 98, 90, 0.7, 0.7, 'triangle', 0.02); },
      (c, o, t) => { tone(c, o, t, 70, 170, 0.8, 0.5, 'sawtooth', 0.3); hiss(c, o, t, 300, 1600, 0.95, 0.6, 'bandpass', 1, 0.4); knock(c, o, t + 0.9, 80, 1); },
      (c, o, t) => [0, 0.3, 0.6].forEach(d => tone(c, o, t + d, 220, 440, 0.24, 0.3, 'square', 0.02))]],
    ['active', 'Habilidad activa', 0.85, [
      (c, o, t) => { tone(c, o, t, 250, 1300, 0.28, 0.5, 'sine', 0.15); bell(c, o, t + 0.28, 1319, 0.5, 0.7); mar(c, o, t + 0.28, 659, 0.6); },
      (c, o, t) => { hiss(c, o, t, 300, 3500, 0.35, 0.6, 'bandpass', 1.4, 0.25); knock(c, o, t + 0.33, 100, 1.1); hiss(c, o, t + 0.33, 900, 200, 0.4, 0.5, 'lowpass'); },
      (c, o, t) => { tone(c, o, t, 200, 1600, 0.3, 0.3, 'square', 0.02); hiss(c, o, t + 0.3, 6000, 300, 0.35, 0.5, 'lowpass'); }]],
    ['sleep', 'Un gato se duerme', 0.65, [
      (c, o, t) => [784, 659, 523].forEach((f, i) => bell(c, o, t + i * 0.2, f, 0.35, 0.7)),
      (c, o, t) => [0, 0.55].forEach(d => { hiss(c, o, t + d, 350, 600, 0.42, 0.8, 'bandpass', 1.5, 0.2); tone(c, o, t + d, 85, 95, 0.4, 0.3, 'triangle', 0.18); }),
      (c, o, t) => [440, 392, 330, 262].forEach((f, i) => tone(c, o, t + i * 0.13, f, f * 0.96, 0.14, 0.25, 'square', 0.02))]],
    ['newcat', 'Gato nuevo', 0.9, [
      (c, o, t) => { [523, 659, 784, 1047, 1319].forEach((f, i) => { mar(c, o, t + i * 0.1, f); bell(c, o, t + i * 0.1, f * 2, 0.15, 0.6); }); meow(c, o, t + 0.65, 740, 0.35); },
      (c, o, t) => { knock(c, o, t, 900, 0.5); hiss(c, o, t + 0.08, 5000, 3000, 0.08, 0.5); [784, 988, 1175, 1568].forEach((f, i) => bell(c, o, t + 0.22 + i * 0.09, f, 0.35, 1.2)); meow(c, o, t + 0.75, 560, 0.55, 1.5); },
      arp([392, 392, 523, 659, 784, 659, 784, 1047], 0.09, 0.14)]],
    ['phase', 'Fase superada', 0.9, [
      (c, o, t) => { [[523, 0], [523, 0.15], [523, 0.3], [659, 0.45], [784, 0.75], [1047, 1.05]].forEach(([f, d]) => { mar(c, o, t + d, f); mar(c, o, t + d, f / 2, 0.4); }); [523, 659, 784].forEach(f => bell(c, o, t + 1.05, f * 2, 0.2, 1.2)); },
      (c, o, t) => [[392, 0], [494, 0.18], [587, 0.36], [784, 0.6], [988, 0.6], [1175, 0.6]].forEach(([f, d]) => bell(c, o, t + d, f, 0.4, 1.5)),
      (c, o, t) => { run(c, o, t, [523, 523, 523, 659, 784, 1047], 0.13, 0.15, 0.25, 'square'); run(c, o, t, [262, 262, 262, 330, 392, 523], 0.13, 0.15, 0.3, 'triangle'); tone(c, o, t + 0.78, 1047, 1047, 0.6, 0.25, 'square'); }]],
    ['lose', 'Derrota', 0.8, [
      (c, o, t) => [523, 494, 440, 349].forEach((f, i) => { tone(c, o, t + i * 0.26, f, f * 0.94, i > 2 ? 0.8 : 0.26, 0.5, 'triangle', 0.02); mar(c, o, t + i * 0.26, f / 2, 0.4); }),
      (c, o, t) => { meow(c, o, t, 430, 0.95, 0.8); bell(c, o, t + 0.95, 330, 0.4, 1.1); },
      arp([392, 370, 349, 330, 262, 196], 0.14, 0.2)]]]]
];
const SOUNDS = Object.fromEntries(GROUPS.flatMap(g => g[2]).map(s => [s[0], { name: s[1], v: s[2], make: s[3] }]));

// ---------- Música ----------
const RATE = 32000;
const PITCH = { C: 0, D: 2, E: 4, F: 5, G: 7, A: 9, B: 11 };
const hz = n => { const m = /^([A-G])(#|b)?(\d)$/.exec(n); return 440 * 2 ** ((PITCH[m[1]] + (m[2] === '#' ? 1 : m[2] === 'b' ? -1 : 0) + (m[3] - 4) * 12 - 9) / 12); };

// Cuerda pulsada (Karplus-Strong)
const strings = new Map();
function pluck(c, o, t, f, d, g, damp = 0.5, decay = 0.996) {
  const N = Math.floor(RATE / f), id = [N, damp, decay].join();
  if (!strings.has(id)) {
    const len = Math.floor(RATE * 2), x = new Float32Array(len);
    let prev = 0;
    for (let i = 0; i < N; i++) x[i] = prev = NOISE[i + 500] * (1 - damp) + prev * damp;
    for (let i = N; i < len; i++) x[i] = decay * 0.5 * (x[i - N] + (i > N ? x[i - N - 1] : 0));
    let p = 0; for (const v of x) p = Math.max(p, Math.abs(v));
    for (let i = 0; i < len; i++) x[i] /= p;
    strings.set(id, x);
  }
  const x = strings.get(id), b = c.createBuffer(1, x.length, RATE), s = c.createBufferSource(), e = c.createGain();
  b.copyToChannel(x, 0); s.buffer = b; s.playbackRate.value = f / (RATE / (N + 0.5));
  e.gain.setValueAtTime(g, t); e.gain.setValueAtTime(g, t + d); e.gain.linearRampToValueAtTime(0, t + d + 0.08);
  s.connect(e).connect(o); s.start(t); s.stop(t + d + 0.1);
}
const guitar = (c, o, t, f, d, g) => pluck(c, o, t, f, d, g, 0.6, 0.997);
const pizz = (c, o, t, f, d, g) => pluck(c, o, t, f, Math.min(d, 0.22), g * 1.2, 0.8, 0.985);
const upright = (c, o, t, f, d, g) => { pluck(c, o, t, f, d, g * 0.7, 0.88, 0.996); tone(c, o, t, f, f, d + 0.1, g * 0.6); };
const marimba = (c, o, t, f, d, g) => { tone(c, o, t, f, f, 0.5, g); tone(c, o, t, f * 3.95, f * 3.95, 0.08, g * 0.3); };
const glock = (c, o, t, f, d, g) => { tone(c, o, t, f, f, 1.1, g * 0.6); tone(c, o, t, f * 2.76, f * 2.76, 0.35, g * 0.15); };
const vibes = (c, o, t, f, d, g) => { tone(c, o, t, f, f, Math.max(d, 0.4) + 0.8, g * 0.8); tone(c, o, t, f * 4, f * 4, 0.25, g * 0.18); };
function rhodes(c, o, t, f, d, g) {
  const m = c.createOscillator(), k = c.createGain(), s = tone(c, o, t, f, f, d + 0.7, g, 'sine', 0.008);
  m.frequency.value = f; k.gain.setValueAtTime(f * 1.3, t); k.gain.exponentialRampToValueAtTime(f * 0.05, t + 0.6);
  m.connect(k).connect(s.frequency); m.start(t); m.stop(t + d + 0.8);
}
function held(c, o, t, f, d, g, type, cut, a, vib = 0) {
  const s = c.createOscillator(), b = c.createBiquadFilter(), e = c.createGain();
  s.type = type; s.frequency.value = f; b.frequency.value = cut; b.Q.value = 0.3;
  if (vib) { const v = c.createOscillator(), k = c.createGain(); v.frequency.value = 5.2; k.gain.setValueAtTime(0, t); k.gain.linearRampToValueAtTime(f * vib, t + 0.3); v.connect(k).connect(s.frequency); v.start(t); v.stop(t + d + a + 0.1); }
  e.gain.setValueAtTime(0, t); e.gain.linearRampToValueAtTime(g, t + a); e.gain.setValueAtTime(g, t + Math.max(a, d - 0.05)); e.gain.linearRampToValueAtTime(0, t + Math.max(a, d) + a);
  s.connect(b).connect(e).connect(o); s.start(t); s.stop(t + Math.max(a, d) + a + 0.02);
}
const whistle = (c, o, t, f, d, g) => { held(c, o, t, f, d * 0.92, g * 0.6, 'sine', 9000, 0.04, 0.008); hiss(c, o, t, f, f, d, g * 0.12, 'bandpass', 12, 0.04); };
const pad = (c, o, t, f, d, g) => [0.997, 1.003].forEach(k => held(c, o, t, f * k, d, g, 'triangle', 1100, 0.9));
const kick = (c, o, t, g = 0.7) => tone(c, o, t, 130, 48, 0.18, g);
const snare = (c, o, t, g = 0.3) => { hiss(c, o, t, 2200, 1500, 0.13, g, 'bandpass', 0.6); tone(c, o, t, 210, 170, 0.07, g * 0.6); };
const brush = (c, o, t, g = 0.15, d = 0.16) => hiss(c, o, t, 3500, 2600, d, g, 'bandpass', 0.5, 0.03);
const hat = (c, o, t, g = 0.1, d = 0.04) => hiss(c, o, t, 8000, 8000, d, g, 'highpass');
const tamb = (c, o, t, g = 0.14) => { hiss(c, o, t, 9000, 7500, 0.12, g, 'bandpass', 3); hiss(c, o, t, 6200, 6200, 0.06, g, 'bandpass', 6); };
const rim = (c, o, t, g = 0.25) => tone(c, o, t, 1150, 850, 0.035, g, 'triangle');
const tom = (c, o, t, f = 95, g = 0.7) => tone(c, o, t, f * 1.5, f, 0.28, g);

// k.play(instrumento, 'nota:tiempos …', volumen, tiempo inicial). Un «-» es silencio y «C4+E4», un acorde
const TRACKS = [
  { id: 'siesta', name: 'Siesta al sol', style: 'Lo-fi con piano eléctrico y vibráfono', note: 'La más relajada. Cansa poco en partidas largas, pero le falta empuje en las oleadas finales.', cat: 'sick_cat', bpm: 78, beats: 32, swing: 0.6,
    calm: k => {
      ['F3+A3+C4+E4', 'E3+G3+B3+D4', 'D3+F3+A3+E4', 'Eb3+G3+Bb3+D4', 'D3+F3+A3+Bb3', 'C3+E3+G3+A3', 'Bb2+D3+F3+A3', 'Bb2+E3+A3+D4'].forEach((h, i) => k.play(rhodes, `${h}:1.5 ${h}:2.5`, 0.13, i * 4));
      k.play(upright, 'F2:3 C2:1 E2:2 A2:2 D2:3 A2:1 C2:2 F2:2 Bb2:3 F2:1 A2:4 G2:3 D2:1 C2:4', 0.4);
      k.play(vibes, '-:1 A4:.5 C5:.5 E5:2 D5:1 B4:1 C#5:2 -:1 F5:.5 E5:.5 D5:1 A4:1 Bb4:3 -:1 -:1 D5:.5 F5:.5 A5:2 G5:1.5 E5:.5 C5:2 -:.5 Bb4:.5 D5:1 F5:1 A5:1 G5:3 -:1', 0.2);
    },
    beat: k => { for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.6); k.hit(kick, b + 2.5, 0.45); k.hit(snare, b + 1, 0.22); k.hit(snare, b + 3, 0.22); for (let i = 0; i < 8; i++) k.hit(hat, b + i / 2, i % 2 ? 0.05 : 0.09); } },
    roots: ['F2', 'E2', 'D2', 'C2', 'Bb1', 'A1', 'G1', 'C2'] },
  { id: 'patio', name: 'Patio de vecinos', style: 'Guitarra española, silbido y pandereta', note: 'Alegre y de barrio. Encaja con la Calle y el Parque, y tiene acento propio.', cat: 'music_cat', bpm: 104, beats: 32, swing: 0.5,
    calm: k => {
      [['D3', 'A3', 'D4', 'F#4'], ['A2', 'E3', 'A3', 'C#4'], ['B2', 'F#3', 'B3', 'D4'], ['G2', 'D3', 'G3', 'B3'], ['D3', 'A3', 'D4', 'F#4'], ['F#2', 'C#3', 'F#3', 'A#3'], ['G2', 'D3', 'G3', 'B3'], ['A2', 'E3', 'G3', 'C#4']].forEach(([a, b, c, d], i) => k.play(guitar, `${a}:.5 ${c}:.5 ${d}:.5 ${b}:.5 ${a}:.5 ${c}+${d}:.5 ${b}:.5 ${c}+${d}:.5`, 0.28, i * 4));
      k.play(whistle, 'F#5:1 A5:.5 F#5:.5 D5:1 E5:.5 F#5:.5 E5:1.5 C#5:.5 A4:2 D5:1 F#5:.5 D5:.5 B4:1 C#5:.5 D5:.5 B4:3 -:1 F#5:1 A5:.5 F#5:.5 D5:1 F#5:.5 A5:.5 A#5:1.5 G#5:.5 F#5:2 G5:.5 F#5:.5 E5:.5 D5:.5 B4:1 D5:1 E5:1 C#5:1 D5:1 -:1', 0.24);
    },
    beat: k => { for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.5); k.hit(kick, b + 1.5, 0.35); k.hit(kick, b + 2, 0.45); [1, 3].forEach(i => k.hit(tamb, b + i, 0.3)); [0.5, 1.5, 2.5, 3.5].forEach(i => k.hit(tamb, b + i, 0.12)); k.hit(rim, b + 3.5, 0.2); k.hit(rim, b + 3.75, 0.2); }
      k.play(upright, 'D2:1.5 A2:.5 D2:2 A1:1.5 E2:.5 A1:2 B1:1.5 F#2:.5 B1:2 G1:1.5 D2:.5 G1:2 D2:1.5 A2:.5 D2:2 F#1:1.5 C#2:.5 F#1:2 G1:1.5 D2:.5 G1:2 A1:1.5 E2:.5 A1:2', 0.4); },
    roots: ['D2', 'A1', 'B1', 'G1', 'D2', 'F#1', 'G1', 'A1'] },
  { id: 'caja', name: 'Caja de juguetes', style: 'Vals de marimba, campanillas y cuerda pellizcada', note: 'La más infantil y de dibujos animados. Encaja con la Casa y con los jefes de juguete.', cat: 'basic_cat', bpm: 138, beats: 48, swing: 0.5, meter: 3,
    calm: k => {
      [['G2', 'B3+D4'], ['D2', 'A3+C4'], ['E2', 'G3+B3'], ['B1', 'F#3+B3'], ['C2', 'G3+C4'], ['G2', 'G3+B3'], ['A2', 'G3+C#4'], ['D2', 'F#3+C4'], ['G2', 'B3+D4'], ['D2', 'A3+C4'], ['E2', 'G3+B3'], ['B1', 'F#3+B3'], ['C2', 'G3+C4'], ['C2', 'G3+Eb4'], ['D2', 'F#3+C4'], ['G2', 'B3+D4']].forEach(([r, h], i) => k.play(pizz, `${r}:1 ${h}:1 ${h}:1`, 0.35, i * 3));
      const a = 'D5:1 G5:.5 F#5:.5 G5:1 A5:1 F#5:1 D5:1 B5:1 A5:.5 G5:.5 E5:1 F#5:2 D5:1 E5:1 G5:.5 E5:.5 C5:1 D5:1 G5:1 B5:1 ', b = 'A5:1 C#5:1 E5:1 D5:2 -:1 ', z = 'D5:1 G5:.5 F#5:.5 G5:1 A5:1 F#5:1 D5:1 B5:1 A5:.5 G5:.5 E5:1 F#5:2 D5:1 E5:1 G5:.5 E5:.5 C5:1 Eb5:1 G5:1 C6:1 B5:1 A5:1 F#5:1 G5:2 -:1';
      k.play(marimba, a + b + z, 0.3); k.play(glock, a.replace(/\d(?=:)/g, n => +n + 1) + b.replace(/\d(?=:)/g, n => +n + 1), 0.09);
    },
    beat: k => { for (let b = 0; b < 48; b += 3) { k.hit(kick, b, 0.55); k.hit(rim, b + 1, 0.22); k.hit(rim, b + 2, 0.22); k.hit(hat, b + 1, 0.12); k.hit(hat, b + 2, 0.12); if (b % 12 === 9) k.hit(snare, b + 2.5, 0.2); } },
    roots: ['G1', 'D2', 'E2', 'B1', 'C2', 'G1', 'A1', 'D2', 'G1', 'D2', 'E2', 'B1', 'C2', 'C2', 'D2', 'G1'] },
  { id: 'tejado', name: 'Ronda por los tejados', style: 'Jazz sigiloso con contrabajo, escobillas y vibráfono', note: 'La más gatuna: travesura nocturna. Aguanta bien la tensión y sigue siendo tranquila.', cat: 'bowling_cat', bpm: 118, beats: 32, swing: 0.66,
    calm: k => {
      k.play(upright, 'A1:1 C2:1 D2:1 E2:1 A1:1 G2:1 E2:1 C2:1 D2:1 F2:1 A2:1 F2:1 A1:1 C2:1 E2:1 G2:1 F2:1 A2:1 C3:1 A2:1 E2:1 G#2:1 B2:1 G#2:1 A2:1 G2:1 F#2:1 F2:1 E2:1 D2:1 B1:1 E2:1', 0.55);
      ['C4+E4+F#4', 'C4+E4+G4', 'C4+F4+A4', 'C4+E4+G4', 'Eb4+G4+A4', 'D4+G#4+B4', 'C4+E4+F#4', 'D4+F4+G#4'].forEach((h, i) => k.play(rhodes, `-:1.5 ${h}:.5 -:2`, 0.09, i * 4));
      k.play(vibes, 'A4:.5 C5:.5 D5:.5 D#5:.5 E5:1 -:1 -:1.5 E5:.5 D5:.5 C5:.5 A4:1 D5:.5 F5:.5 A5:1 G5:.5 F5:.5 D5:1 E5:2 -:2 A5:.5 G5:.5 F5:.5 D#5:.5 C5:1 -:1 B4:.5 D5:.5 E5:.5 G#5:.5 B5:1 -:1 A5:1 E5:.5 D#5:.5 D5:.5 C5:.5 A4:1 G#4:.5 B4:.5 D5:.5 E5:.5 -:2', 0.27);
    },
    beat: k => { for (let b = 0; b < 32; b += 4) { [0, 1, 1.5, 2, 3, 3.5].forEach(i => k.hit(hat, b + i, 0.11, 0.09)); [1, 3].forEach(i => { k.hit(brush, b + i, 0.3); k.hit(rim, b + i, 0.12); }); k.hit(brush, b, 0.12, 0.3); k.hit(kick, b, 0.35); k.hit(kick, b + 2.5, 0.25); } },
    roots: ['A1', 'A1', 'D2', 'A1', 'F1', 'E1', 'A1', 'E1'] },
  { id: 'luna', name: 'Luna en el campo', style: 'Ambiental, con colchón suave y campanillas', note: 'Pensada para el Campo de noche. Como música de toda la partida puede quedarse corta.', cat: 'laser_cat', bpm: 66, beats: 32, swing: 0.5,
    calm: k => {
      ['D3+A3+C4+F4', 'Bb2+F3+A3+D4', 'F3+C4+E4+A4', 'C3+G3+D4+E4', 'D3+A3+C4+F4', 'G2+D3+Bb3+F4', 'Bb2+F3+A3+D4', 'A2+E3+G3+D4'].forEach((h, i) => k.play(pad, `${h}:4`, 0.07, i * 4));
      k.play(glock, '-:1 A5:1 F5:.5 E5:1.5 -:1 D5:1 F5:2 -:.5 C6:.5 A5:1 G5:2 -:1 E5:1 D5:.5 G5:1.5 -:1 A5:1 D6:.5 C6:1.5 -:1 Bb5:1 G5:2 -:.5 A5:.5 F5:1 D5:2 E5:4', 0.2);
      k.play(guitar, 'D3:1 A3:1 C4:2 Bb2:1 F3:1 A3:2 F3:1 C4:1 E4:2 C3:1 G3:1 D4:2 D3:1 A3:1 F4:2 G2:1 D3:1 Bb3:2 Bb2:1 F3:1 A3:2 A2:1 E3:1 G3:2', 0.24);
    },
    beat: k => { for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.5); k.hit(kick, b + 0.5, 0.25); k.hit(rim, b + 2, 0.2); for (let i = 0; i < 8; i++) k.hit(hat, b + i / 2, i % 2 ? 0.09 : 0.05, 0.06); k.hit(tom, b + 3.5, 110, 0.2); } },
    roots: ['D2', 'Bb1', 'F1', 'C2', 'D2', 'G1', 'Bb1', 'A1'] }
];
// Familia de «Patio de vecinos»: el mismo motivo y la misma guitarra, con otro tono, ritmo y color en cada fase
const flute = (c, o, t, f, d, g) => { held(c, o, t, f, d * 0.94, g * 0.75, 'triangle', 2600, 0.05, 0.006); hiss(c, o, t, f * 2, f * 2, d, g * 0.1, 'bandpass', 6, 0.05); };
const clap = (c, o, t, g = 0.3) => [0, 0.012, 0.025].forEach(d => hiss(c, o, t + d, 1500, 1200, 0.07, g, 'bandpass', 1.2));
const bars = s => s.split('|').map(b => b.trim().split(' '));
const picking = (k, h, g, fn = guitar) => h.forEach(([a, b, c, d], i) => k.play(fn, `${a}:.5 ${c}:.5 ${d}:.5 ${b}:.5 ${a}:.5 ${c}+${d}:.5 ${b}:.5 ${c}+${d}:.5`, g, i * 4));
const low = n => n.replace(/\d/, d => d - 1);
const bassline = (k, h, g) => h.forEach(([a, b], i) => k.play(upright, `${low(a)}:1.5 ${low(b)}:.5 ${low(a)}:2`, g, i * 4));
const CASA = bars('C3 G3 C4 E4|A2 E3 A3 C4|F2 C3 F3 A3|G2 D3 G3 B3|C3 G3 C4 E4|E2 B2 E3 G#3|F2 C3 F3 A3|G2 D3 F3 B3');
const PARQUE = bars('G2 D3 F#3 B3|E2 B2 G3 D4|A2 E3 G3 C4|D3 A3 C4 F#4|G2 D3 F#3 B3|B2 F#3 A3 D#4|C3 G3 B3 E4|D3 A3 C4 F#4');
const CAMPO = bars('A2 E3 A3 C4|G2 D3 G3 B3|F2 C3 F3 A3|E2 B2 E3 G#3|A2 E3 A3 C4|D3 A3 D4 F4|F2 C3 F3 A3|E2 B2 E3 G#3');
const NOCHE = bars('D3 A3 D4 F4|Bb2 F3 Bb3 D4|F2 C3 A3 C4|C3 G3 C4 E4|D3 A3 D4 F4|G2 D3 G3 Bb3|Bb2 F3 Bb3 D4|A2 E3 G3 C#4');
const roots = h => h.map(([a]) => low(a));
TRACKS.push(
  { id: 'patio-casa', name: 'Patio en casa', style: 'Cuerda pellizcada, marimba y silbido', note: 'El mismo motivo en pequeño y juguetón, para empezar sin prisa.', bpm: 98, beats: 32, swing: 0.58,
    calm: k => {
      picking(k, CASA, 0.3, pizz);
      const m = 'E5:1 G5:.5 E5:.5 C5:1 D5:.5 E5:.5 C5:1.5 B4:.5 A4:2 A4:.5 C5:.5 F5:1 E5:.5 D5:.5 C5:1 D5:1 B4:1 G4:2 ';
      k.play(marimba, m, 0.32); k.play(whistle, 'E5:1 G5:.5 E5:.5 C5:1 E5:.5 G5:.5 G#5:1.5 F#5:.5 E5:2 F5:.5 A5:.5 G5:.5 F5:.5 E5:1 D5:1 D5:1 B4:1 G4:1 -:1', 0.2, 16);
    },
    beat: k => { bassline(k, CASA, 0.35); for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.45); k.hit(kick, b + 2, 0.4); [1, 3].forEach(i => k.hit(clap, b + i, 0.2)); for (let i = 0; i < 8; i++) k.hit(tamb, b + i / 2, i % 2 ? 0.12 : 0.06); } },
    roots: roots(CASA) },
  { id: 'patio-parque', name: 'Patio en el parque', style: 'Guitarra con aire de bossa y flauta', note: 'Más abierto y soleado. Es el descanso antes del Campo.', bpm: 94, beats: 32, swing: 0.5,
    calm: k => {
      picking(k, PARQUE, 0.28);
      k.play(flute, 'B4:1 D5:.5 B4:.5 A4:.5 G4:1.5 B4:.5 D5:.5 G5:1 F#5:.5 E5:1.5 C5:1 E5:.5 C5:.5 A4:1 G4:1 A4:2 F#4:2 B4:1 D5:.5 B4:.5 G4:1 D5:1 D#5:1.5 F#5:.5 B4:2 E5:.5 G5:.5 E5:1 D5:.5 C5:.5 B4:1 A4:1 C5:1 F#4:1 -:1', 0.27);
    },
    beat: k => { bassline(k, PARQUE, 0.4); for (let b = 0; b < 32; b += 4) { [0, 1.5, 2, 3.5].forEach(i => k.hit(kick, b + i, 0.35)); (b % 8 ? [1, 2.5] : [0, 1.5, 3]).forEach(i => k.hit(rim, b + i, 0.28)); for (let i = 0; i < 8; i++) k.hit(brush, b + i / 2, i % 2 ? 0.1 : 0.06, 0.07); } },
    roots: roots(PARQUE) },
  { id: 'patio-campo', name: 'Patio al atardecer', style: 'Guitarra flamenca, palmas y silbido', note: 'En tono menor y más rápida: la fase final se nota seria sin dejar de ser alegre.', bpm: 116, beats: 32, swing: 0.5,
    calm: k => {
      picking(k, CAMPO, 0.3);
      k.play(whistle, 'C5:1 E5:.5 C5:.5 A4:1 B4:.5 C5:.5 D5:1.5 B4:.5 G4:2 A4:.5 C5:.5 F5:1 E5:.5 D5:.5 C5:1 B4:.5 C5:.5 B4:.5 A4:.5 G#4:2 C5:1 E5:.5 C5:.5 A4:1 E5:.5 A5:.5 F5:1.5 E5:.5 D5:2 C5:.5 D5:.5 E5:.5 F5:.5 A5:1 F5:1 E5:1 G#4:1 B4:1 -:1', 0.25);
    },
    beat: k => { bassline(k, CAMPO, 0.42); for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.55); k.hit(kick, b + 2.5, 0.45); [1, 3].forEach(i => k.hit(snare, b + i, 0.16)); [0, 1.5, 3].forEach(i => k.hit(clap, b + i, 0.3)); [0.5, 1, 2, 2.5, 3.5].forEach(i => k.hit(clap, b + i, 0.1)); } },
    roots: roots(CAMPO) },
  { id: 'patio-noche', name: 'Patio de noche', style: 'Guitarra lenta, campanillas y fondo suave', note: 'El motivo en menor y a la luz de la luna. Tranquila, para aguantar muchas oleadas.', bpm: 86, beats: 32, swing: 0.5,
    calm: k => {
      picking(k, NOCHE, 0.26);
      NOCHE.forEach(([a, b, c], i) => k.play(pad, `${a}+${b}+${c}:4`, 0.035, i * 4));
      const m = 'F5:1 A5:.5 F5:.5 D5:2 F5:1.5 D5:.5 Bb4:2 C5:1 F5:.5 C5:.5 A4:1 C5:1 E5:1.5 D5:.5 C5:2 F5:1 A5:.5 F5:.5 D5:1 F5:1 G5:1.5 F5:.5 D5:2 D5:.5 F5:.5 Bb5:1 A5:1 F5:1 E5:1 C#5:1 A4:1 -:1';
      k.play(glock, m, 0.24); k.play(flute, m.replace(/\d(?=:)/g, n => n - 1), 0.1);
    },
    beat: k => { bassline(k, NOCHE, 0.4); for (let b = 0; b < 32; b += 4) { k.hit(kick, b, 0.45); k.hit(kick, b + 1.5, 0.3); k.hit(rim, b + 2, 0.25); k.hit(tom, b + 3.5, 110, 0.2); for (let i = 0; i < 8; i++) k.hit(tamb, b + i / 2, i % 2 ? 0.1 : 0.05); } },
    roots: roots(NOCHE) });
const PHASES = [
  ['casa', 'Casa', 'basic_cat', ['patio-casa', 'caja']],
  ['calle', 'Calle', 'music_cat', ['patio']],
  ['parque', 'Parque', 'sick_cat', ['patio-parque', 'siesta']],
  ['campo', 'Campo', 'bowling_cat', ['patio-campo', 'tejado']],
  ['noche', 'Modo infinito', 'laser_cat', ['patio-noche', 'luna']]];
// Capa del jefe, igual para todas: tambores graves y cuerda insistente sobre la nota de cada compás
function bossLayer(k, tr) {
  const m = tr.meter || 4;
  tr.roots.forEach((r, i) => {
    const up = r.replace(/\d/, n => +n + 1);
    for (let b = 0; b < m; b++) { k.play(pizz, `${up}:.5 ${up}:.5`, 0.42, i * m + b); k.play((c, o, t, f, d, g) => held(c, o, t, f, 0.12, g, 'sawtooth', 500, 0.015), `${r}:.5 ${r}:.5`, 0.3, i * m + b); }
    k.hit(tom, i * m, 70, 0.8); k.hit(tom, i * m + m / 2, 90, 0.5); k.hit(tom, i * m + m - 0.5, 90, 0.6);
  });
}
async function renderStem(tr, part, wet) {
  const beat = 60 / tr.bpm, L = tr.beats * beat;
  // Se toca dos veces y se guarda la segunda, para que el final se funda con el principio
  const c = new OfflineAudioContext(1, Math.round(2 * L * RATE), RATE);
  const dry = c.createGain(), v = c.createConvolver(), w = c.createGain(), ir = c.createBuffer(1, RATE * 1.3, RATE), x = ir.getChannelData(0);
  for (let i = 0; i < x.length; i++) x[i] = NOISE[(i * 7) % 96000] * (1 - i / x.length) ** 3;
  v.buffer = ir; w.gain.value = wet; dry.connect(c.destination); dry.connect(v).connect(w).connect(c.destination);
  for (let pass = 0; pass < 2; pass++) {
    const at = b => { const i = Math.floor(b), f = b - i; return (pass * tr.beats + i + (f < 0.5 ? f * 2 * tr.swing : tr.swing + (f - 0.5) * 2 * (1 - tr.swing))) * beat; };
    const k = {
      hit: (fn, b, ...a) => fn(c, dry, at(b), ...a),
      play: (fn, line, g, from = 0) => { let b = from; for (const tk of line.trim().split(/\s+/)) { const [n, d] = tk.split(':'); if (n !== '-') n.split('+').forEach(p => fn(c, dry, at(b), hz(p), d * beat, g)); b += +d; } }
    };
    part(k);
  }
  const all = (await c.startRendering()).getChannelData(0);
  return all.slice(Math.round(L * RATE));
}
async function renderTrack(tr) {
  const [calm, beat, boss] = await Promise.all([renderStem(tr, tr.calm, 0.5), renderStem(tr, tr.beat, 0.2), renderStem(tr, k => bossLayer(k, tr), 0.25)]);
  let s = 0; for (let i = 0; i < calm.length; i++) s += calm[i] ** 2;
  const g = 0.09 / Math.sqrt(s / calm.length);
  let sb = 0, sc = 0; for (let i = 0; i < calm.length; i++) { sb += beat[i] ** 2; sc += boss[i] ** 2; }
  const n = calm.length, gb = 0.048 / Math.sqrt(sb / n), gc = 0.045 / Math.sqrt(sc / n);
  for (let i = 0; i < n; i++) { calm[i] *= g; beat[i] *= gb; boss[i] *= gc; }
  return { calm, beat, boss };
}
// Cada efecto se graba una vez y se iguala de volumen, para comparar en igualdad de condiciones
async function renderSound(id, fam) {
  const c = new OfflineAudioContext(1, 44100 * 3, 44100), s = SOUNDS[id];
  s.make[fam](c, c.destination, 0.005);
  const x = (await c.startRendering()).getChannelData(0), W = 2205;
  let best = 0, peak = 0, end = 0;
  for (let i = 0; i < x.length; i += W) { let e = 0; for (let j = i; j < i + W && j < x.length; j++) { e += x[j] ** 2; const a = Math.abs(x[j]); if (a > peak) peak = a; if (a > 0.0008) end = j; } best = Math.max(best, e / W); }
  const g = Math.min(0.2 / Math.sqrt(best), 0.95 / peak);
  return x.slice(0, end + 400).map(v => v * g);
}
