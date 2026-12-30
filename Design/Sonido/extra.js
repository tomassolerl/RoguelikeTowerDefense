// Los sonidos que faltaban. Usa las piezas de audio.js, así que se carga después. Sin muestras de terceros.
// Cada efecto tiene 2 versiones, en este orden: juguete y casero.
const STYLES = ['Juguete', 'Casero'];

// Voz: una onda que pasa por las alturas de pts y por unos formantes [frecuencia, Q, volumen]
function vox(c, o, t, pts, d, fm, g, { type = 'sawtooth', rough = 0, vib = 0, rate = 6, a = 0.02 } = {}) {
  const s = c.createOscillator(), e = c.createGain(), r = c.createGain(), end = t + d + 0.02;
  s.type = type; s.frequency.setValueAtTime(pts[0], t);
  pts.slice(1).forEach((f, i) => s.frequency.linearRampToValueAtTime(f, t + d * (i + 1) / (pts.length - 1)));
  const lfo = (f, depth, to) => { const l = c.createOscillator(), k = c.createGain(); l.frequency.value = f; k.gain.value = depth; l.connect(k).connect(to); l.start(t); l.stop(end); };
  if (vib) lfo(rate, pts[0] * vib, s.frequency);
  if (rough) { r.gain.value = 0.6; lfo(rough, 0.4, r.gain); }
  e.gain.setValueAtTime(0, t); e.gain.linearRampToValueAtTime(g, t + a); e.gain.setValueAtTime(g, t + Math.max(a, d * 0.65)); e.gain.linearRampToValueAtTime(0, t + d);
  r.connect(e).connect(o);
  if (fm.length) fm.forEach(([f, q, v]) => { const b = c.createBiquadFilter(), k = c.createGain(); b.type = 'bandpass'; b.frequency.value = f; b.Q.value = q; k.gain.value = v * 2; s.connect(b).connect(k).connect(r); });
  else s.connect(r);
  s.start(t); s.stop(end);
}
// Fondos continuos, para los sonidos que se repiten sin corte
function hum(c, o, f, g, type = 'sine', cut = 8000) {
  const s = c.createOscillator(), b = c.createBiquadFilter(), k = c.createGain();
  s.type = type; s.frequency.value = f; b.frequency.value = cut; k.gain.value = g; s.connect(b).connect(k).connect(o); s.start(0);
}
let longNoise;
function wash(c, o, f, q, g, type = 'bandpass', sway = 0, every = 4) {
  if (!longNoise) longNoise = Float32Array.from({ length: 44100 * 14 }, SEED);
  const n = c.createBuffer(1, longNoise.length, 44100), s = c.createBufferSource(), b = c.createBiquadFilter(), k = c.createGain();
  n.copyToChannel(longNoise, 0); s.buffer = n; b.type = type; b.frequency.value = f; b.Q.value = q; k.gain.value = g;
  if (sway) [[b.frequency, f * sway], [k.gain, g * sway]].forEach(([p, depth]) => { const l = c.createOscillator(), d = c.createGain(); l.frequency.value = 1 / every; d.gain.value = depth; l.connect(d).connect(p); l.start(0); });
  s.connect(b).connect(k).connect(o); s.start(0);
}
const paws = (c, o, t, n, gap, g = 0.5) => { for (let i = 0; i < n; i++) hiss(c, o, t + i * gap, 1900 - (i % 2) * 400, 900, 0.045, g); };
const flaps = (c, o, t, n, gap, g = 0.7) => { for (let i = 0; i < n; i++) hiss(c, o, t + i * gap, 700, 260, gap * 0.8, g, 'bandpass', 0.9, 0.02); };
const squeak = (c, o, t, f, g = 0.35) => { tone(c, o, t, f, f * 1.35, 0.05, g, 'triangle'); tone(c, o, t + 0.055, f * 1.25, f * 0.9, 0.06, g, 'triangle'); };
const chirp = (c, o, t, f, g = 0.35) => tone(c, o, t, f, f * 1.35, 0.055, g);
const AH = [[850, 5, 1], [1350, 6, 0.7], [2900, 8, 0.3]], OH = [[480, 4, 1], [850, 5, 0.6], [2400, 8, 0.12]], BEAK = [[1100, 3, 1], [1900, 4, 0.8], [3000, 5, 0.4]];
const howl = (c, o, t, f, d, g, type) => vox(c, o, t, [f, f * 1.5, f * 1.62, f * 1.6, f * 1.5, f * 1.1], d, type === 'triangle' ? [] : [[f * 1.6, 2, 1], [f * 3.2, 4, 0.4]], g, { type, vib: 0.012, a: 0.12 });
const laugh = (c, o, t, f, n, gap, breath) => { for (let i = 0; i < n; i++) { const p = f * (1 - i * 0.045); if (breath) hiss(c, o, t + i * gap, 1800, 1300, 0.05, breath); vox(c, o, t + i * gap + 0.02, [p * 1.12, p, p * 0.85], gap * 0.7, AH, 0.6); } };

// [id y archivo, nombre, cuándo suena, dibujo, volumen, versión propuesta, versiones, cada cuánto se repite en una partida]
const EXTRA = [
  ['Lo más importante', 'Los 15 que más se notarían.', [
    ['kite_attack', 'Ataque del Cometa', 'Ráfaga de aire al arañar volando.', 'kite_cat', 0.4, 1, [
      (c, o, t) => { hiss(c, o, t, 800, 3200, 0.16, 0.6, 'bandpass', 1.5, 0.05); tone(c, o, t + 0.02, 900, 1500, 0.12, 0.18); },
      (c, o, t) => { hiss(c, o, t, 600, 2600, 0.2, 0.8, 'bandpass', 1.2, 0.08); hiss(c, o, t + 0.12, 4200, 2200, 0.06, 0.5, 'bandpass', 1.5); }], 0.5],
    ['surf_attack', 'Ataque del Surfista', 'Tabla y ola.', 'surf_cat', 0.45, 1, [
      (c, o, t) => { tone(c, o, t, 240, 700, 0.14, 0.5); drops(c, o, t + 0.08, 5, 0.35); },
      (c, o, t) => { knock(c, o, t, 170, 0.35); hiss(c, o, t, 500, 2400, 0.26, 0.9, 'lowpass', 1, 0.12); hiss(c, o, t + 0.17, 2800, 900, 0.24, 0.5, 'bandpass', 0.7); }], 0.6],
    ['ufo_attack', 'Ataque del OVNI', 'El rayo que levanta.', 'ufo_cat', 0.45, 0, [
      (c, o, t) => vox(c, o, t, [420, 700, 1300], 0.5, [], 0.5, { type: 'sine', vib: 0.14, rate: 15, a: 0.05 }),
      (c, o, t) => { vox(c, o, t, [130, 150, 210], 0.6, [[400, 2, 1], [1200, 4, 0.5]], 0.7, { rough: 24, a: 0.1 }); vox(c, o, t, [1200, 1500, 2100], 0.55, [], 0.1, { type: 'sine', vib: 0.05, rate: 11, a: 0.15 }); }], 2],
    ['cat_wakes', 'Gato que se despierta', 'Al recolocarlo.', 'basic_cat', 0.7, 0, [
      (c, o, t) => { tone(c, o, t, 350, 900, 0.1, 0.5); [784, 1047, 1319].forEach((f, i) => mar(c, o, t + 0.08 + i * 0.07, f, 0.45)); meow(c, o, t + 0.28, 800, 0.24); },
      (c, o, t) => { hiss(c, o, t, 900, 1800, 0.14, 0.4, 'bandpass', 1, 0.05); hiss(c, o, t + 0.12, 1500, 700, 0.1, 0.3); meow(c, o, t + 0.2, 560, 0.45, 1.4); }]],
    ['stone_hit', 'Golpe de la piedra o el corcho', 'Al dar en el enemigo.', 'stone_cat', 0.45, 1, [
      (c, o, t) => { mar(c, o, t, 494, 0.5); tone(c, o, t, 700, 240, 0.07, 0.4); },
      (c, o, t) => { knock(c, o, t, 260, 0.9); hiss(c, o, t, 1800, 800, 0.05, 0.5); }], 0.65],
    ['ball_hit', 'Choque de la bola de Bolos', 'Al tocar a cada enemigo.', 'bowling_cat', 0.55, 1, [
      (c, o, t) => [880, 740, 990].forEach((f, i) => mar(c, o, t + i * 0.035, f, 0.5)),
      (c, o, t) => { [0, 0.03, 0.05, 0.1].forEach((d, i) => knock(c, o, t + d, 700 - i * 70, 0.7 - i * 0.1)); tone(c, o, t, 130, 70, 0.12, 0.6); }], 0.5],
    ['boss_weakened', 'Jefe debilitado', 'Justo antes de «Fase superada».', 'bear', 0.9, 0, [
      (c, o, t) => { tone(c, o, t, 760, 130, 0.55, 0.5, 'triangle', 0.02); knock(c, o, t + 0.55, 90, 1); [1047, 1319, 1568, 2093].forEach((f, i) => bell(c, o, t + 0.68 + i * 0.07, f, 0.3, 0.7)); },
      (c, o, t) => { hiss(c, o, t, 1400, 180, 0.7, 0.9, 'lowpass', 2, 0.03); knock(c, o, t + 0.5, 75, 1.2); hiss(c, o, t + 0.5, 700, 150, 0.4, 0.7, 'lowpass'); [587, 784, 988].forEach((f, i) => bell(c, o, t + 0.8 + i * 0.1, f, 0.4, 1)); }]],
    ['wolf_howl', 'Aullido del lobo', 'Cuando mete prisa a los demás.', 'wolf', 0.75, 1, [
      (c, o, t) => howl(c, o, t, 330, 1.1, 0.5, 'triangle'),
      (c, o, t) => [[0, 1], [0.28, 0.25], [0.55, 0.12]].forEach(([d, g]) => howl(c, o, t + d, 260, 1.6, 0.6 * g, 'sawtooth'))]],
    ['crow_fly', 'Vuelo del cuervo', 'Graznido y aleteo al alzar el vuelo.', 'crow', 0.65, 1, [
      (c, o, t) => { [0, 0.18].forEach(d => vox(c, o, t + d, [760, 640], 0.13, BEAK, 0.5)); flaps(c, o, t + 0.36, 4, 0.09, 0.6); },
      (c, o, t) => { [0, 0.32].forEach(d => { vox(c, o, t + d, [480, 520, 380], 0.26, BEAK, 0.8, { rough: 48 }); hiss(c, o, t + d, 1700, 1200, 0.22, 0.25, 'bandpass', 2, 0.03); }); flaps(c, o, t + 0.62, 6, 0.11, 0.8); }]],
    ['umbrella_open', 'Paraguas que se abre', 'Cada vez que el peatón se cubre.', 'pedestrian', 0.7, 1, [
      (c, o, t) => { tone(c, o, t, 280, 1200, 0.08, 0.6); hiss(c, o, t + 0.05, 500, 1500, 0.14, 0.6, 'lowpass'); mar(c, o, t + 0.13, 988, 0.4); },
      (c, o, t) => { knock(c, o, t, 1400, 0.4); hiss(c, o, t + 0.06, 300, 2000, 0.17, 1, 'lowpass', 1, 0.09); knock(c, o, t + 0.21, 150, 0.9); hiss(c, o, t + 0.22, 2600, 1200, 0.08, 0.35); }]],
    ['net_catch', 'Red de la perrera', 'Al llevarse a un gato.', 'dog_catcher', 0.7, 0, [
      (c, o, t) => { hiss(c, o, t, 800, 2800, 0.18, 0.6, 'bandpass', 1.5, 0.1); vox(c, o, t + 0.18, [620, 300, 420, 260], 0.32, [], 0.45, { type: 'triangle' }); },
      (c, o, t) => { hiss(c, o, t, 500, 2200, 0.22, 0.8, 'bandpass', 1.4, 0.14); knock(c, o, t + 0.22, 190, 0.7); [0.26, 0.31, 0.37, 0.44].forEach(d => hiss(c, o, t + d, 2600, 1700, 0.05, 0.35)); }]],
    ['toy_car_horn', 'Claxon del coche teledirigido', 'Al dormir a los gatos.', 'toy_car', 0.6, 0, [
      (c, o, t) => [0, 0.15].forEach(d => [622, 784].forEach(f => held(c, o, t + d, f, 0.1, 0.3, 'square', 2200, 0.008))),
      (c, o, t) => [[0, 0.12], [0.2, 0.34]].forEach(([d, l]) => [415, 523].forEach(f => held(c, o, t + d, f, l, 0.35, 'sawtooth', 1700, 0.012)))]],
    ['danger', 'Alarma de derrota cercana', 'Una vez, al pasar de 80 presas escapadas.', 'food_bowl', 0.8, 0, [
      (c, o, t) => [0, 0.32].forEach(d => { mar(c, o, t + d, 880, 0.6); mar(c, o, t + d + 0.14, 698, 0.6); }),
      (c, o, t) => [0, 0.2, 0.4].forEach(d => { bell(c, o, t + d, 740, 0.45, 0.35); tone(c, o, t + d, 120, 90, 0.16, 0.5, 'triangle'); })]],
    ['countdown', 'Cuenta atrás de la oleada', 'Los 3 últimos segundos, uno por segundo.', 'speed_slow', 0.5, 1, [
      (c, o, t) => mar(c, o, t, 784, 0.6),
      (c, o, t) => { knock(c, o, t, 820, 0.7); tone(c, o, t, 1100, 1080, 0.05, 0.3, 'triangle'); }], 1],
    ['victory', 'Victoria final', 'Al superar el Campo.', 'crown', 0.95, 1, [
      (c, o, t) => { [[523, 0], [659, 0.12], [784, 0.24], [1047, 0.4], [880, 0.62], [1047, 0.76], [1319, 0.98]].forEach(([f, d]) => { mar(c, o, t + d, f); mar(c, o, t + d, f / 2, 0.4); }); [1047, 1319, 1568, 2093].forEach((f, i) => bell(c, o, t + 1.3 + i * 0.08, f, 0.3, 1.3)); [262, 330, 392].forEach(f => tone(c, o, t + 1.3, f, f, 1.2, 0.25, 'triangle')); meow(c, o, t + 1.75, 740, 0.4); },
      (c, o, t) => { const st = (d, n) => n.split(' ').forEach((x, i) => guitar(c, o, t + d + i * 0.018, hz(x), 1.2, 0.3)); st(0, 'D3 A3 D4 F#4'); st(0.45, 'G2 D3 G3 B3'); st(0.9, 'A2 E3 A3 C#4'); st(1.35, 'D3 A3 D4 F#4 A4'); [['F#5', 0, 0.22], ['A5', 0.22, 0.2], ['B5', 0.45, 0.4], ['A5', 0.9, 0.2], ['C#6', 1.12, 0.2], ['D6', 1.35, 1]].forEach(([n, d, l]) => whistle(c, o, t + d, hz(n), l, 0.4)); [0, 0.22, 0.45, 0.67, 0.9, 1.12, 1.35, 1.46, 1.57].forEach(d => tamb(c, o, t + d, 0.3)); }]]]],

  ['Habilidades activas', 'Una para cada gato, en lugar del sonido común.', [
    ['ability_hunt', 'Caza', 'Gato básico.', 'basic_cat', 0.85, 1, [
      (c, o, t) => { tone(c, o, t, 260, 1000, 0.24, 0.5); knock(c, o, t + 0.3, 160, 1); mar(c, o, t + 0.3, 392, 0.6); [0.32, 0.36, 0.4].forEach(d => hiss(c, o, t + d, 4000, 2200, 0.05, 0.5)); },
      (c, o, t) => { vox(c, o, t, [240, 330, 420, 300], 0.3, OH, 0.7, { rough: 32 }); hiss(c, o, t + 0.2, 500, 2500, 0.18, 0.6, 'bandpass', 1.3, 0.12); knock(c, o, t + 0.38, 110, 1.1); [0.4, 0.43, 0.46, 0.49].forEach(d => hiss(c, o, t + d, 4200, 2000, 0.07, 0.7, 'bandpass', 1.5)); }]],
    ['ability_bombardment', 'Bombardeo', 'Gato lanza piedras.', 'stone_cat', 0.9, 0, [
      (c, o, t) => { tone(c, o, t, 1900, 480, 0.6, 0.3); tone(c, o, t + 0.6, 260, 60, 0.35, 0.9); hiss(c, o, t + 0.6, 2500, 200, 0.4, 0.6, 'lowpass'); [659, 880, 587].forEach((f, i) => mar(c, o, t + 0.75 + i * 0.07, f, 0.3)); },
      (c, o, t) => { tone(c, o, t, 1500, 600, 0.6, 0.18); hiss(c, o, t + 0.1, 900, 2200, 0.5, 0.2, 'bandpass', 2, 0.4); tone(c, o, t + 0.6, 95, 38, 0.6, 1.1); hiss(c, o, t + 0.6, 1300, 90, 0.9, 1, 'lowpass'); [0.85, 0.95, 1.08, 1.2].forEach((d, i) => knock(c, o, t + d, 420 - i * 60, 0.2)); }]],
    ['ability_bile', 'Bilis', 'Gato enfermo.', 'sick_cat', 0.8, 0, [
      (c, o, t) => { [150, 210, 180, 260, 230, 320, 280].forEach((f, i) => tone(c, o, t + i * 0.07, f, f * 2.3, 0.09, 0.6)); hiss(c, o, t + 0.5, 1200, 300, 0.3, 0.6, 'lowpass', 4); },
      (c, o, t) => { vox(c, o, t, [120, 105, 85], 0.4, OH, 0.9, { rough: 27 }); hiss(c, o, t + 0.35, 1000, 220, 0.45, 1, 'lowpass', 5); [0.45, 0.55, 0.68].forEach((d, i) => tone(c, o, t + d, 130 + i * 40, 320, 0.1, 0.5)); }]],
    ['ability_big_wave', 'Gran ola', 'Gato flotador.', 'float_cat', 0.85, 1, [
      (c, o, t) => { tone(c, o, t, 180, 700, 0.5, 0.4, 'sine', 0.2); hiss(c, o, t, 400, 2500, 0.55, 0.4, 'bandpass', 1, 0.35); drops(c, o, t + 0.45, 14, 0.4); },
      (c, o, t) => { hiss(c, o, t, 200, 3200, 0.75, 1, 'lowpass', 1, 0.6); hiss(c, o, t + 0.6, 3800, 500, 1, 0.8, 'lowpass', 0.7, 0.04); hiss(c, o, t + 0.65, 6000, 3500, 0.7, 0.25, 'highpass', 0.7, 0.05); drops(c, o, t + 1, 8, 0.12); }]],
    ['ability_strike', 'Pleno', 'Bolos.', 'bowling_cat', 0.9, 1, [
      (c, o, t) => { tone(c, o, t, 80, 170, 0.6, 0.6, 'triangle', 0.1); for (let i = 0; i < 9; i++) mar(c, o, t + 0.6 + i * 0.035, 520 + (i * 283) % 700, 0.45); bell(c, o, t + 0.95, 1568, 0.4, 0.8); },
      (c, o, t) => { hiss(c, o, t, 130, 320, 0.7, 1.5, 'lowpass', 2, 0.35); tone(c, o, t + 0.66, 120, 55, 0.2, 0.8); for (let i = 0; i < 13; i++) knock(c, o, t + 0.66 + i * 0.032 + (i % 3) * 0.012, 460 + (i * 197) % 420, 0.75 - i * 0.045); }]],
    ['ability_red_dot', 'Punto rojo', 'Puntero Láser.', 'laser_cat', 0.7, 0, [
      (c, o, t) => { tone(c, o, t, 1300, 2600, 0.14, 0.4); tone(c, o, t + 0.2, 1700, 280, 0.4, 0.45, 'triangle'); [0.24, 0.32, 0.4, 0.48].forEach(d => hiss(c, o, t + d, 1800, 900, 0.04, 0.4)); },
      (c, o, t) => { knock(c, o, t, 1800, 0.5); vox(c, o, t + 0.04, [2600, 2640, 2640], 0.3, [], 0.16, { type: 'sine' }); hiss(c, o, t + 0.28, 2800, 500, 0.4, 0.7, 'bandpass', 1.5, 0.03); paws(c, o, t + 0.3, 6, 0.06); }]],
    ['ability_concert', 'Concierto', 'Músico.', 'music_cat', 0.9, 1, [
      (c, o, t) => ['D4', 'F#4', 'A4', 'D5', 'A4', 'D5', 'F#5'].forEach((n, i) => { pizz(c, o, t + i * 0.09, hz(n), 0.2, 0.5); if (i > 2) bell(c, o, t + i * 0.09, hz(n) * 2, 0.2, 0.7); }),
      (c, o, t) => { const st = (d, n, l) => n.split(' ').forEach((x, i) => guitar(c, o, t + d + i * 0.012, hz(x), l, 0.4)); st(0, 'D3 A3 D4 F#4', 0.14); st(0.18, 'D3 A3 D4 F#4', 0.14); st(0.36, 'G2 D3 G3 B3 D4', 0.3); st(0.72, 'D3 A3 D4 F#4 A4', 1.2); [0, 0.18, 0.36, 0.54, 0.72].forEach(d => tamb(c, o, t + d, 0.35)); kick(c, o, t + 0.72, 0.6); }]],
    ['ability_whirl', 'Torbellino', 'Cometa.', 'kite_cat', 0.8, 1, [
      (c, o, t) => [0, 0.2, 0.36, 0.49, 0.6, 0.7].forEach((d, i) => { hiss(c, o, t + d, 700 + i * 150, 2200 + i * 350, 0.16, 0.5, 'bandpass', 2, 0.07); tone(c, o, t + d, 400 + i * 110, 700 + i * 180, 0.12, 0.25); }),
      (c, o, t) => { [0, 0.24, 0.43, 0.58, 0.7, 0.8].forEach((d, i) => hiss(c, o, t + d, 350 + i * 60, 1700 + i * 250, 0.26, 0.8, 'bandpass', 1.6, 0.12)); hiss(c, o, t, 250, 700, 1.2, 0.6, 'lowpass', 1, 0.6); }]],
    ['ability_party', 'Fiesta en la playa', 'Surfista.', 'surf_cat', 0.85, 1, [
      (c, o, t) => ['G4', 'B4', 'D5', '', 'B4', 'E5', 'D5', '', 'G5'].forEach((n, i) => { if (n) { mar(c, o, t + i * 0.12, hz(n)); mar(c, o, t + i * 0.12, hz(n) / 2, 0.3); } hat(c, o, t + i * 0.12, i % 2 ? 0.12 : 0.22, 0.05); }),
      (c, o, t) => { hiss(c, o, t, 500, 2200, 0.5, 0.35, 'lowpass', 1, 0.3); [['G4 B4 D5', 0], ['G4 B4 D5', 0.24], ['C4 E4 G4 C5', 0.36], ['D4 F#4 A4 D5', 0.6], ['G4 B4 D5 G5', 0.96]].forEach(([n, d]) => n.split(' ').forEach((x, i) => guitar(c, o, t + d + i * 0.01, hz(x), d > 0.9 ? 0.7 : 0.16, 0.35))); for (let i = 0; i < 9; i++) tamb(c, o, t + i * 0.12, i % 2 ? 0.15 : 0.32); [0.24, 0.72].forEach(d => clap(c, o, t + d, 0.4)); }]],
    ['ability_mothership', 'Nave nodriza', 'OVNI.', 'ufo_cat', 0.9, 0, [
      (c, o, t) => { vox(c, o, t, [260, 330, 520, 1100], 1.1, [], 0.45, { type: 'sine', vib: 0.16, rate: 9, a: 0.1 }); [523, 659, 988].forEach((f, i) => vox(c, o, t + 0.5 + i * 0.1, [f, f * 1.02], 0.8, [], 0.16, { type: 'triangle', vib: 0.02, a: 0.1 })); },
      (c, o, t) => { [55, 82.5, 110.7].forEach(f => vox(c, o, t, [f, f, f * 1.5], 1.5, [[260, 1.5, 1], [700, 3, 0.4]], 0.5, { rough: 7, a: 0.5 })); hiss(c, o, t + 0.3, 400, 3500, 1.1, 0.35, 'bandpass', 3, 0.8); [1175, 1760].forEach(f => vox(c, o, t + 0.6, [f, f * 1.12], 0.9, [], 0.08, { type: 'sine', vib: 0.02, rate: 12, a: 0.3 })); }]]]],

  ['Resto de jefes', 'Los continuos se repiten sin corte mientras el jefe está en el mapa.', [
    ['vacuum_hum', 'Zumbido del robot aspirador', 'Casa. Continuo.', 'robot_vacuum', 0.28, 1, [
      { L: 2, hold: (c, o) => { hum(c, o, 220, 0.25, 'triangle'); hum(c, o, 222, 0.25, 'triangle'); }, bed: (c, o) => { wash(c, o, 1400, 1.5, 0.15); }, ev: (c, o, t) => { tone(c, o, t + 0.4, 1200, 1500, 0.07, 0.35); tone(c, o, t + 0.5, 1500, 1250, 0.07, 0.35); } },
      { L: 2, hold: (c, o) => { hum(c, o, 118, 0.3, 'sawtooth', 700); hum(c, o, 236.5, 0.12, 'sawtooth', 1400); }, bed: (c, o) => { wash(c, o, 900, 0.7, 0.5); wash(c, o, 3200, 1.2, 0.12); } }]],
    ['poodle_dash', 'Acelerón del caniche', 'Casa.', 'poodle', 0.65, 1, [
      (c, o, t) => { [0, 0.12].forEach(d => vox(c, o, t + d, [850, 1200, 800], 0.09, [], 0.4, { type: 'triangle', a: 0.01 })); tone(c, o, t + 0.24, 300, 1300, 0.25, 0.4); },
      (c, o, t) => { [0, 0.16].forEach(d => { vox(c, o, t + d, [620, 900, 560], 0.11, AH, 0.7, { a: 0.008 }); hiss(c, o, t + d, 2200, 1200, 0.05, 0.3); }); paws(c, o, t + 0.32, 8, 0.05, 0.6); hiss(c, o, t + 0.3, 600, 2400, 0.4, 0.35, 'bandpass', 1.2, 0.15); }]],
    ['mop_push', 'Fregona que mueve a un gato', 'Casa.', 'mop', 0.65, 0, [
      (c, o, t) => { tone(c, o, t, 800, 1500, 0.14, 0.35); tone(c, o, t + 0.16, 1400, 750, 0.16, 0.35); drops(c, o, t + 0.3, 5, 0.35); },
      (c, o, t) => { hiss(c, o, t, 1300, 450, 0.24, 0.8, 'bandpass', 1, 0.07); hiss(c, o, t + 0.24, 500, 1600, 0.24, 0.8, 'bandpass', 1, 0.07); tone(c, o, t + 0.1, 1150, 1500, 0.08, 0.12, 'triangle'); drops(c, o, t + 0.45, 3, 0.2); }]],
    ['truck_bag', 'Bolsa del camión de la basura', 'Calle. Al soltarla.', 'garbage_truck', 0.65, 1, [
      (c, o, t) => { tone(c, o, t, 520, 160, 0.2, 0.45); knock(c, o, t + 0.2, 120, 0.9); [0.26, 0.32, 0.4].forEach(d => hiss(c, o, t + d, 3200, 2200, 0.04, 0.4)); },
      (c, o, t) => { hiss(c, o, t, 5500, 3000, 0.28, 0.4, 'highpass', 0.7, 0.02); knock(c, o, t + 0.32, 85, 1.1); hiss(c, o, t + 0.32, 600, 200, 0.18, 0.8, 'lowpass'); [0.38, 0.43, 0.5, 0.58, 0.67].forEach((d, i) => hiss(c, o, t + d, 3600 - i * 200, 2400, 0.05, 0.35 - i * 0.04)); }]],
    ['parcel_drop', 'Paquete del repartidor', 'Calle. Al dejarlo.', 'courier', 0.6, 1, [
      (c, o, t) => { knock(c, o, t, 190, 0.8); mar(c, o, t + 0.1, 784, 0.45); mar(c, o, t + 0.2, 1047, 0.45); },
      (c, o, t) => { knock(c, o, t, 120, 1); hiss(c, o, t, 900, 400, 0.08, 0.6); knock(c, o, t + 0.07, 170, 0.4); hiss(c, o, t + 0.16, 2500, 5200, 0.16, 0.35, 'bandpass', 3, 0.05); }]],
    ['loud_car_beat', 'Ritmo del coche con música', 'Calle. Continuo: más fuerte al acercarse. Va a compás con la música del jefe de la Calle.', 'loud_car', 0.45, 1, [
      { L: 240 / 110.24, ev: (c, o, t) => { const b = 60 / 110.24; [0, 1, 2, 3].forEach(i => { kick(c, o, t + i * b, 0.7); hat(c, o, t + (i + 0.5) * b, 0.25, 0.05); }); [73.4, 73.4, 110, 98].forEach((f, i) => held(c, o, t + (i + 0.5) * b, f * 2, 0.14, 0.35, 'square', 900, 0.01)); } },
      { L: 240 / 110.24, ev: (c, o, t) => { const b = 60 / 110.24; [0, 1, 2, 3].forEach(i => { tone(c, o, t + i * b, 105, 42, 0.26, 1); hiss(c, o, t + (i + 0.5) * b, 900, 700, 0.06, 0.3, 'lowpass'); hiss(c, o, t + i * b + 0.01, 220, 160, 0.1, 0.5, 'bandpass', 4); }); [73.4, 73.4, 87.3, 98].forEach((f, i) => held(c, o, t + (i + 0.5) * b, f, 0.2, 0.55, 'triangle', 300, 0.02)); } }]],
    ['kid_laugh', 'Risa del niño', 'Parque. Al saludar a un gato.', 'kid', 0.6, 0, [
      (c, o, t) => laugh(c, o, t, 560, 5, 0.12, 0),
      (c, o, t) => { laugh(c, o, t, 440, 4, 0.15, 0.4); laugh(c, o, t + 0.66, 480, 2, 0.17, 0.4); }]],
    ['bulldog_bark', 'Ladrido del bulldog', 'Parque. Cada vez que acelera.', 'bulldog', 0.7, 1, [
      (c, o, t) => [0, 0.17].forEach(d => vox(c, o, t + d, [300, 380, 230], 0.13, AH, 0.7, { a: 0.01 })),
      (c, o, t) => { vox(c, o, t, [90, 100], 0.25, OH, 0.4, { rough: 28, a: 0.08 }); [0.26, 0.52].forEach(d => { vox(c, o, t + d, [180, 230, 130], 0.18, [[480, 3, 1], [1000, 4, 0.9], [2300, 6, 0.3]], 1, { rough: 38, a: 0.01 }); hiss(c, o, t + d, 1400, 700, 0.1, 0.35); }); }]],
    ['scarecrow_whisper', 'Susurro del espantapájaros', 'Campo.', 'scarecrow', 0.7, 1, [
      (c, o, t) => { hiss(c, o, t, 700, 1500, 0.5, 0.4, 'bandpass', 3, 0.25); [659, 622, 523].forEach((f, i) => bell(c, o, t + 0.15 + i * 0.17, f, 0.25, 0.7)); },
      (c, o, t) => { [[0, 0.35, 2600, 1700], [0.3, 0.45, 1500, 900], [0.72, 0.55, 2300, 1100]].forEach(([d, l, a, b]) => { hiss(c, o, t + d, a, b, l, 0.7, 'bandpass', 5, l * 0.4); hiss(c, o, t + d, a / 3, b / 3, l, 0.6, 'bandpass', 5, l * 0.4); }); [0.1, 0.5, 0.9].forEach(d => hiss(c, o, t + d, 4500, 3500, 0.05, 0.12)); }]],
    ['tractor_engine', 'Motor del tractor', 'Campo. Continuo.', 'tractor', 0.35, 1, [
      { L: 1.6, ev: (c, o, t) => { for (let i = 0; i < 8; i++) { tone(c, o, t + i * 0.2, 150, 90, 0.09, 0.7, 'triangle'); tone(c, o, t + i * 0.2 + 0.1, 520, 470, 0.03, 0.2, 'triangle'); } } },
      { L: 1.6, hold: (c, o) => hum(c, o, 60, 0.12, 'sawtooth', 300), bed: (c, o) => { wash(c, o, 500, 0.8, 0.12); }, ev: (c, o, t) => { for (let i = 0; i < 16; i++) { tone(c, o, t + i * 0.1, i % 4 ? 88 : 105, 48, 0.085, i % 4 ? 0.7 : 0.95); hiss(c, o, t + i * 0.1, 500, 220, 0.06, 0.6, 'lowpass'); } } }]],
    ['bear_eat', 'Oso que come', 'Campo.', 'bear_eat', 0.6, 0, [
      (c, o, t) => [0, 0.2, 0.4].forEach((d, i) => { tone(c, o, t + d, 180, 330, 0.09, 0.5); hiss(c, o, t + d + 0.05, 1500, 800, 0.06, 0.4); }),
      (c, o, t) => { [0, 0.24, 0.5].forEach(d => { hiss(c, o, t + d, 1100, 400, 0.12, 0.8, 'lowpass', 4); hiss(c, o, t + d + 0.03, 2400, 1500, 0.06, 0.25); }); vox(c, o, t + 0.62, [95, 110, 80], 0.5, OH, 0.6, { rough: 22, a: 0.1 }); }]],
    ['bear_drops_pot', 'Oso que pierde el tarro', 'Campo.', 'bear_angry', 0.75, 1, [
      (c, o, t) => { tone(c, o, t, 1000, 350, 0.2, 0.4); [880, 1245, 990].forEach((f, i) => bell(c, o, t + 0.2 + i * 0.09, f, 0.4, 0.3)); vox(c, o, t + 0.5, [260, 190, 150], 0.35, OH, 0.6); },
      (c, o, t) => { knock(c, o, t, 240, 0.9); [1130, 1730, 2210, 1480, 2690].forEach((f, i) => bell(c, o, t + 0.01 + i * 0.035, f, 0.3, 0.2)); hiss(c, o, t, 5000, 2800, 0.12, 0.5, 'highpass'); vox(c, o, t + 0.28, [100, 140, 125, 85], 0.8, OH, 1, { rough: 26, a: 0.1 }); }]]]],

  ['Enemigos comunes', 'Se oyen mucho, así que van bajos y cortos.', [
    ['coat_open', 'Gabardina que se abre', 'Al salir los 3 ratones.', 'trench_coat', 0.55, 1, [
      (c, o, t) => { tone(c, o, t, 260, 800, 0.12, 0.4); [0.13, 0.22, 0.31].forEach((d, i) => squeak(c, o, t + d, 1400 + i * 220)); },
      (c, o, t) => { hiss(c, o, t, 700, 1900, 0.13, 0.7, 'bandpass', 1, 0.05); hiss(c, o, t + 0.11, 1500, 500, 0.12, 0.6); [0.2, 0.31, 0.39].forEach((d, i) => squeak(c, o, t + d, 2000 + i * 260, 0.25)); }]],
    ['pigeon_coo', 'Arrullo de las palomas', 'Una vez por bandada, al salir.', 'pigeon', 0.45, 1, [
      (c, o, t) => { vox(c, o, t, [430, 540, 500], 0.18, [], 0.4, { type: 'sine', rough: 24 }); vox(c, o, t + 0.22, [500, 580, 400], 0.32, [], 0.45, { type: 'sine', rough: 24 }); },
      (c, o, t) => { vox(c, o, t, [310, 370], 0.16, OH, 0.6, { type: 'triangle', rough: 27, a: 0.04 }); vox(c, o, t + 0.2, [360, 420, 400, 300], 0.42, OH, 0.7, { type: 'triangle', rough: 27, a: 0.06 }); flaps(c, o, t + 0.66, 3, 0.07, 0.25); }]],
    ['hamster_roll', 'Bola del hámster rodando', 'Continuo: más rápido cuando acelera.', 'hamster', 0.25, 0, [
      { L: 1, ev: (c, o, t) => { for (let i = 0; i < 8; i++) { tone(c, o, t + i * 0.125, i % 2 ? 520 : 440, 380, 0.05, 0.4); hiss(c, o, t + i * 0.125, 1600, 1200, 0.03, 0.2); } } },
      { L: 1, bed: (c, o) => { wash(c, o, 320, 1.5, 0.5); wash(c, o, 1500, 2, 0.08); }, ev: (c, o, t) => { for (let i = 0; i < 6; i++) hiss(c, o, t + i / 6, 700, 450, 0.09, 0.6, 'bandpass', 2); } }]],
    ['duck_quack', 'Graznido del pato', 'Al salir, y cuando algo le resbala.', 'duck', 0.5, 0, [
      (c, o, t) => [0, 0.15].forEach(d => vox(c, o, t + d, [560, 400], 0.11, BEAK, 0.6, { a: 0.01 })),
      (c, o, t) => [0, 0.2, 0.36].forEach((d, i) => vox(c, o, t + d, [330 - i * 15, 350, 230], 0.15, BEAK, 0.9 - i * 0.15, { rough: 55, a: 0.012 }))]],
    ['vole_dig', 'Topillo que se entierra', '', 'vole', 0.5, 1, [
      (c, o, t) => [0, 0.07, 0.14, 0.21].forEach((d, i) => { tone(c, o, t + d, 520 - i * 90, 300 - i * 50, 0.07, 0.45); hiss(c, o, t + d, 1200 - i * 200, 500, 0.05, 0.4); }),
      (c, o, t) => [0, 0.08, 0.16, 0.23, 0.3, 0.36].forEach((d, i) => hiss(c, o, t + d, 1500 - i * 180, 350, 0.09, 0.9 - i * 0.1, 'bandpass', 0.8, 0.02))]],
    ['vole_surface', 'Topillo que sale', '', 'vole', 0.5, 1, [
      (c, o, t) => { tone(c, o, t, 220, 900, 0.1, 0.6); squeak(c, o, t + 0.11, 1600); },
      (c, o, t) => { hiss(c, o, t, 300, 1500, 0.13, 0.9, 'bandpass', 0.8, 0.07); [0.12, 0.17, 0.24].forEach(d => hiss(c, o, t + d, 2400, 1300, 0.04, 0.35)); squeak(c, o, t + 0.2, 2200, 0.2); }]],
    ['egg_laid', 'Huevo que se pone', 'Gallina.', 'hen', 0.55, 1, [
      (c, o, t) => { [0, 0.1].forEach(d => vox(c, o, t + d, [520, 620], 0.06, BEAK, 0.4, { a: 0.008 })); tone(c, o, t + 0.22, 300, 800, 0.07, 0.6); mar(c, o, t + 0.29, 659, 0.35); },
      (c, o, t) => { [0, 0.12, 0.22].forEach(d => vox(c, o, t + d, [400, 460], 0.06, BEAK, 0.7, { a: 0.008 })); vox(c, o, t + 0.33, [430, 720, 560], 0.28, BEAK, 0.8, { rough: 40 }); knock(c, o, t + 0.62, 330, 0.35); }]],
    ['egg_hatch', 'Huevo que se abre', 'Sale el pollito.', 'chick', 0.5, 0, [
      (c, o, t) => { knock(c, o, t, 1500, 0.4); knock(c, o, t + 0.1, 1700, 0.5); [0.2, 0.3, 0.38].forEach((d, i) => chirp(c, o, t + d, 2300 + i * 250)); },
      (c, o, t) => { [0, 0.07, 0.18, 0.22].forEach((d, i) => { knock(c, o, t + d, 1300 + i * 230, 0.5); hiss(c, o, t + d, 5200, 3800, 0.03, 0.35); }); [0.34, 0.46].forEach(d => { chirp(c, o, t + d, 2700, 0.2); tone(c, o, t + d + 0.05, 3600, 2900, 0.05, 0.15); }); }]]]],

  ['Interfaz', '', [
    ['enemy_new', 'Enemigo nuevo', 'Al salir su aviso, a la izquierda.', 'mouse', 0.6, 0, [
      (c, o, t) => { mar(c, o, t, 659, 0.5); mar(c, o, t + 0.11, 988, 0.5); },
      (c, o, t) => { hiss(c, o, t, 1500, 3800, 0.13, 0.5, 'bandpass', 1.2, 0.05); bell(c, o, t + 0.12, 1175, 0.35, 0.6); }]],
    ['prop_move', 'Mover un obstáculo', 'Oleadas 3 y 7.', 'armchair', 0.65, 1, [
      (c, o, t) => { tone(c, o, t, 180, 270, 0.18, 0.5, 'triangle', 0.03); knock(c, o, t + 0.19, 150, 0.9); mar(c, o, t + 0.2, 523, 0.35); },
      (c, o, t) => { hiss(c, o, t, 380, 520, 0.32, 1, 'bandpass', 1.5, 0.08); hiss(c, o, t + 0.05, 1400, 1700, 0.25, 0.15, 'bandpass', 4, 0.05); knock(c, o, t + 0.34, 105, 1.1); }]],
    ['shop_open', 'Abrir la tienda', '', 'coin', 0.5, 1, [
      (c, o, t) => { tone(c, o, t, 320, 760, 0.11, 0.5); mar(c, o, t + 0.08, 880, 0.3); },
      (c, o, t) => { hiss(c, o, t, 500, 1500, 0.15, 0.6, 'bandpass', 1.2, 0.09); knock(c, o, t + 0.15, 300, 0.6); [2300, 3100].forEach((f, i) => bell(c, o, t + 0.17 + i * 0.04, f, 0.12, 0.2)); }]],
    ['shop_close', 'Cerrar la tienda', '', 'coin', 0.5, 1, [
      (c, o, t) => { tone(c, o, t, 760, 320, 0.11, 0.5); mar(c, o, t + 0.08, 440, 0.3); },
      (c, o, t) => { hiss(c, o, t, 1500, 500, 0.14, 0.6, 'bandpass', 1.2, 0.05); knock(c, o, t + 0.13, 190, 0.8); }]],
    ['upgrade_ready', 'Mejora lista para canjear', 'Al reunir la experiencia.', 'experience', 0.7, 0, [
      (c, o, t) => { [784, 1175, 1568].forEach((f, i) => { mar(c, o, t + i * 0.08, f, 0.4); bell(c, o, t + i * 0.08, f * 2, 0.15, 0.6); }); },
      (c, o, t) => { bell(c, o, t, 1319, 0.45, 1); bell(c, o, t + 0.13, 1760, 0.45, 1.2); hiss(c, o, t, 6000, 9000, 0.4, 0.1, 'highpass', 1, 0.15); }]],
    ['record', 'Récord nuevo', 'Al perder en el modo infinito.', 'crown', 0.85, 1, [
      (c, o, t) => { [[659, 0], [784, 0.1], [988, 0.2], [1319, 0.34], [988, 0.5], [1319, 0.62]].forEach(([f, d]) => { mar(c, o, t + d, f); mar(c, o, t + d, f / 2, 0.35); }); [1319, 1661, 1976].forEach(f => bell(c, o, t + 0.62, f, 0.25, 1.1)); },
      (c, o, t) => { [['D4 F#4 A4', 0], ['G4 B4 D5', 0.25], ['A4 C#5 E5', 0.5], ['D4 A4 D5 F#5', 0.75]].forEach(([n, d]) => n.split(' ').forEach((x, i) => guitar(c, o, t + d + i * 0.014, hz(x), d > 0.7 ? 1.2 : 0.2, 0.35))); bell(c, o, t + 0.75, 1175, 0.3, 1.2); for (let i = 0; i < 16; i++) clap(c, o, t + 0.85 + i * 0.07 + (i * 7 % 5) * 0.008, 0.22 - i * 0.009); }]]]],

  ['Ambiente de fondo', 'Muy bajo y sin corte, debajo de la música. Hay uno por zona.', [
    ['ambient_house', 'Casa', 'Reloj y nevera.', '', 0.3, 0, [
      { L: 12, hold: (c, o) => { hum(c, o, 100, 0.16); hum(c, o, 200, 0.05); hum(c, o, 300, 0.02); }, bed: (c, o) => { wash(c, o, 260, 0.6, 0.07, 'lowpass'); }, ev: (c, o, t) => { for (let i = 0; i < 12; i++) { const f = i % 2 ? 1500 : 1900; tone(c, o, t + i, f, f * 0.8, 0.03, 0.22, 'triangle'); hiss(c, o, t + i, 3800, 2600, 0.02, 0.14); } drops(c, o, t + 7.4, 1, 0.08); } }]],
    ['ambient_street', 'Calle', 'Tráfico lejano.', '', 0.3, 0, [
      { L: 12, bed: (c, o) => { wash(c, o, 220, 0.6, 0.45, 'lowpass', 0.25, 6); wash(c, o, 700, 0.8, 0.05); }, ev: (c, o, t) => { [[0.5, 300, 520], [4.6, 420, 280], [8, 260, 480]].forEach(([d, a, b]) => { hiss(c, o, t + d, a, b, 3.4, 0.5, 'bandpass', 1, 1.3); }); [392, 494].forEach(f => { held(c, o, t + 6.3, f, 0.16, 0.03, 'triangle', 900, 0.03); held(c, o, t + 6.6, f, 0.3, 0.03, 'triangle', 900, 0.03); }); [2.8, 3.1].forEach(d => vox(c, o, t + d, [260, 300, 200], 0.13, OH, 0.05)); } }]],
    ['ambient_park', 'Parque', 'Agua y hojas.', '', 0.3, 0, [
      { L: 12, bed: (c, o) => { wash(c, o, 1500, 0.6, 0.14, 'bandpass', 0.15, 3); wash(c, o, 420, 1, 0.16); wash(c, o, 5200, 0.6, 0.06, 'bandpass', 0.6, 6); }, ev: (c, o, t) => { for (let i = 0; i < 46; i++) { const f = 480 + (i * 377) % 800; tone(c, o, t + i * 0.26 + (i * 53 % 17) / 100, f, f * 1.5, 0.06, 0.05 + (i % 4) * 0.02); } [1.6, 1.78, 1.96, 6.9, 7.05, 9.8, 9.98].forEach((d, i) => chirp(c, o, t + d, 2700 + (i % 3) * 300, 0.07)); } }]],
    ['ambient_countryside', 'Campo', 'Viento.', '', 0.3, 0, [
      { L: 12, bed: (c, o) => { wash(c, o, 420, 1.6, 0.5, 'bandpass', 0.45, 6); wash(c, o, 900, 2.5, 0.12, 'bandpass', 0.5, 4); wash(c, o, 4200, 0.7, 0.03, 'bandpass', 0.7, 6); }, ev: (c, o, t) => { [3.2, 3.45, 8.7].forEach(d => { chirp(c, o, t + d, 1900, 0.05); tone(c, o, t + d + 0.08, 2400, 1700, 0.12, 0.05); }); [5.9, 6.5, 10.6].forEach((d, i) => bell(c, o, t + d, 620 + i * 25, 0.035, 0.7)); } }]],
    ['ambient_night', 'Campo de noche', 'Búhos y grillos.', '', 0.3, 0, [
      { L: 12, bed: (c, o) => wash(c, o, 320, 1, 0.12, 'bandpass', 0.4, 6), ev: (c, o, t) => { for (let i = 0; i < 24; i++) for (let j = 0; j < 4; j++) tone(c, o, t + i * 0.5 + j * 0.045, 4300, 4250, 0.035, 0.05 + 0.02 * Math.sin(i / 24 * 6.283)); for (let i = 0; i < 16; i++) for (let j = 0; j < 3; j++) tone(c, o, t + 0.2 + i * 0.75 + j * 0.05, 3650, 3600, 0.04, 0.025); [[2.2, 1], [8.1, 0.6]].forEach(([d, g]) => { vox(c, o, t + d, [350, 370, 350], 0.22, [], 0.07 * g, { type: 'sine', a: 0.05 }); vox(c, o, t + d + 0.45, [340, 375, 365, 320], 0.6, [], 0.08 * g, { type: 'sine', vib: 0.015, a: 0.08 }); }); } }]]]]
];
const MORE = Object.fromEntries(EXTRA.flatMap(g => g[2]).map(([id, name, when, img, v, best, make, rep]) => [id, { name, v, best, make, rep }]));

async function offline(sec, fn) { const c = new OfflineAudioContext(1, Math.round(44100 * sec), 44100); fn(c); return (await c.startRendering()).getChannelData(0); }
// Bucle sin corte: el fondo funde su final con el principio y los golpes del final siguen sonando al empezar
// (hold son tonos que dan vueltas enteras en L segundos: ya encajan y no se funden)
async function renderLoop({ L, hold, bed, ev }) {
  const n = Math.round(L * 44100), F = 22050, x = new Float32Array(n);
  if (bed) {
    const b = await offline(L + 1, c => bed(c, c.destination)), s = 11025; // se salta el arranque de los filtros
    for (let i = 0; i < n; i++) x[i] = b[i + s];
    for (let i = 0; i < F; i++) { const k = i / F; x[i] = b[i + s] * Math.sqrt(k) + b[i + s + n] * Math.sqrt(1 - k); }
  }
  if (hold) { const b = await offline(L + 1, c => hold(c, c.destination)); for (let i = 0; i < n; i++) x[i] += b[i + 11025]; }
  if (ev) (await offline(L + 2, c => ev(c, c.destination, 0))).forEach((v, i) => { x[i % n] += v; });
  let e = 0, p = 0; for (const v of x) { e += v * v; p = Math.max(p, Math.abs(v)); }
  const g = Math.min(0.12 / Math.sqrt(e / n), 0.9 / p);
  return x.map(v => v * g);
}
async function renderExtra(id, i) {
  const m = MORE[id].make[i];
  if (m.L) return renderLoop(m);
  const x = await offline(4.5, c => m(c, c.destination, 0.005)), W = 2205;
  let best = 0, peak = 0, end = 0;
  for (let i = 0; i < x.length; i += W) { let e = 0; for (let j = i; j < i + W && j < x.length; j++) { e += x[j] ** 2; const a = Math.abs(x[j]); if (a > peak) peak = a; if (a > 0.0008) end = j; } best = Math.max(best, e / W); }
  const g = Math.min(0.2 / Math.sqrt(best), 0.95 / peak);
  return x.slice(0, end + 400).map(v => v * g);
}
