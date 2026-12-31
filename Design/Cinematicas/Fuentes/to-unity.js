// Convierte las viñetas del visor en dibujos, prefabs y datos del juego. Con Playwright y Chromium:
//   node Design/Cinematicas/Fuentes/to-unity.js
// Lo que se mueve queda en su propio objeto, y lo que está quieto y seguido se junta en un solo dibujo.
// Vuelve a escribir los prefabs de Resources/Story, los dibujos de Sprites/Story y story.json: lo que se haya cambiado en el Inspector se pierde.
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), crypto = require('crypto');
const REPO = path.resolve(__dirname, '../../..'), GAME = REPO + '/Assets/KingOfTheStreet/', SPRITES = GAME + 'Resources/Sprites/';
const DETAIL = 1.5;             // Píxeles de cada dibujo por cada unidad de la página, que mide 1600 × 900
const BORDER = 5;               // El marco de cada viñeta
const MARGIN = 60;              // Lo que se dibuja de más alrededor, para lo que se mueve
const SCENES = ['postcard', 'escape', 'green_place', 'last_stretch', 'arrival', 'paw_print'];
const TITLES = ['Postcard', 'Escape', 'Green place', 'Last stretch', 'Arrival', 'Paw print'];
const WHEN = [{ moment: 'run' }, { moment: 'phase', phase: 'street' }, { moment: 'phase', phase: 'park' }, { moment: 'phase', phase: 'countryside' }, { moment: 'endless' }, { moment: 'menu' }];
const PANELS = [['Dream', 'Card in the paw', 'Mice'], ['Door', 'Running away', 'Traffic'], ['Rain', 'Park', 'Pond'], ['Climb', 'Countryside'], ['Dinner', 'Alarm', 'Eyes'], ['Letter box', 'Fridge']];
// Nombre de cada dibujo, por escena, viñeta y sitio. Los que se repiten solo cuentan una vez.
const NAMES = {
  '1.1': ['Kitchen', 'Cloud', 'Window frame', 'Left curtain', 'Right curtain', 'Fridge', 'Postcard', 'Magnet', 'Basic cat from behind', 'Thought'],
  '1.2': ['Rays', 'Postcard', 'Paw'], '1.3': ['Room', 'Surprise'],
  '2.1': ['Doorway', 'Door'], '2.2': ['Sky', 'Stars', 'Street with the house', 'Lit window', 'Speed lines'], '2.3': ['Sky', 'Stars', 'Street', 'Lit window', 'Car', 'Surprise'],
  '3.1': ['Alley', 'Dark clouds', 'Rain'], '3.2': ['Sky', 'Sun rays', 'Sun', 'Cloud', 'Hills', 'Tree', 'Meadow', 'Ripples', 'Flower', 'Surprise'],
  '3.3': ['Sky', 'Sun rays', 'Sun', 'Cloud', 'Hills', 'Tree', 'Meadow', 'Ripples', 'Flower', 'Pond', 'Ripples', 'Splash', 'Waves'],
  '4.1': ['Sky', 'Sun glow', 'Sun', 'Cloud', 'Slope'], '4.2': ['Sky', 'Sun glow', 'Sun', 'Cloud', 'Valley', 'Tree', 'Hill', 'Cat from behind', 'Raised postcard'],
  '5.1': ['Sky', 'Stars', 'Night', 'Fire glow', 'Steam'], '5.2': ['Sky', 'Stars', 'Night', 'Surprise'], '5.3': ['Dark', 'Eyes'],
  '6.1': ['Entrance', 'Fallen postcard'], '6.2': ['Fridge door', 'Postcard with a paw print', 'Photo pin']
};

// Los movimientos, con un nombre que se entienda en el Inspector
const MOTIONS = { cam: 'camera', twk: 'twinkle', win: 'flicker', pushx: 'advance', push: 'approach', bob: 'on_the_waves', blink: 'blink_far' };
const motionName = k => MOTIONS[k] || k;

const md5 = t => crypto.createHash('md5').update('king-of-the-street/' + t).digest('hex');
const id = t => (BigInt('0x' + md5(t).slice(0, 15)) + 1n).toString();
const num = v => { const r = Math.round(v * 1e4) / 1e4; return Object.is(r, -0) ? '0' : String(r); };
const file = name => name.toLowerCase().replace(/ /g, '_');

(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 1700, height: 1000 } });
  await page.goto('file://' + path.resolve(__dirname, '../historia.html'));
  const story = await page.evaluate(readPanels);
  const keys = await page.evaluate(readMotions);

  // --- Los dibujos ---------------------------------------------------------------------------------------------------
  const drawings = new Map(), used = new Map();
  const canvas = await browser.newPage({ viewport: { width: 2048, height: 2048 } });
  const raster = async (svg, box, scale) => {
    const w = Math.min(2048, Math.ceil(box.w * scale)), h = Math.min(2048, Math.ceil(box.h * scale));
    await canvas.setViewportSize({ width: w, height: h });
    await canvas.setContent(`<style>*{margin:0;padding:0}svg{display:block}</style><svg width="0" height="0" style="position:absolute">${story.defs}</svg>
      <svg width="${w}" height="${h}" viewBox="${box.x} ${box.y} ${w / scale} ${h / scale}">${svg}</svg>`);
    return canvas.screenshot({ omitBackground: true });
  };
  // Recorta lo transparente. Un lado múltiplo de 4 se puede comprimir.
  const trim = async png => canvas.evaluate(async b64 => {
    const img = new Image(); img.src = 'data:image/png;base64,' + b64; await img.decode();
    const c = document.createElement('canvas'); c.width = img.width; c.height = img.height;
    const g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(img, 0, 0);
    const d = g.getImageData(0, 0, c.width, c.height).data; let x0 = 1e9, y0 = 1e9, x1 = -1, y1 = -1;
    for (let y = 0; y < c.height; y++) for (let x = 0; x < c.width; x++) if (d[(y * c.width + x) * 4 + 3]) { x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
    if (x1 < 0) return null;
    // Un píxel libre alrededor, para que el borde salga suave
    x0--; y0--; x1++; y1++;
    if (x0 <= 0 && x1 >= c.width - 1) { x0 = 0; x1 = c.width - 1; }
    if (y0 <= 0 && y1 >= c.height - 1) { y0 = 0; y1 = c.height - 1; }
    const w = Math.ceil((x1 - x0 + 1) / 4) * 4, h = Math.ceil((y1 - y0 + 1) / 4) * 4, o = document.createElement('canvas'); o.width = w; o.height = h;
    const og = o.getContext('2d'); og.drawImage(img, -x0, -y0);
    // Un dibujo que llena la viñeta no puede acabar en transparente
    if (x0 == 0 && y0 == 0 && d[3] == 255) { og.globalCompositeOperation = 'destination-over'; og.drawImage(img, w - img.width, h - img.height); og.drawImage(img, w - img.width, 0); og.drawImage(img, 0, h - img.height); }
    return { x: x0, y: y0, w, h, png: o.toDataURL('image/png').split(',')[1] };
  }, png.toString('base64'));
  const save = (name, cut) => {
    // Dos iguales son el mismo archivo
    const same = md5(cut.png);
    if (drawings.has(same)) return drawings.get(same);
    let n = name, k = 2; while (used.has(n)) n = name + ' ' + k++;
    used.set(n, 1); drawings.set(same, n);
    fs.writeFileSync(SPRITES + 'Story/' + file(n) + '.png', Buffer.from(cut.png, 'base64'));
    writeMeta(SPRITES + 'Story/' + file(n) + '.png', n);
    return n;
  };
  fs.rmSync(SPRITES + 'Story', { recursive: true, force: true }); fs.mkdirSync(SPRITES + 'Story', { recursive: true });
  fs.rmSync(GAME + 'Resources/Story', { recursive: true, force: true }); fs.mkdirSync(GAME + 'Resources/Story', { recursive: true });
  folderMeta(SPRITES + 'Story'); folderMeta(GAME + 'Resources/Story');

  const shadow = await trim(await raster('<ellipse cx="100" cy="17" rx="100" ry="17" fill="rgba(43,29,27,.25)"/>', { x: -2, y: -2, w: 204, h: 38 }, 1));
  save('Shadow', shadow);
  save('Frame', await trim(await raster(`<path fill="#2B3453" d="M0 0H60V60H0ZM12 0A12 12 0 0 0 0 12V48A12 12 0 0 0 12 60H48A12 12 0 0 0 60 48V12A12 12 0 0 0 48 0Z"/>
    <rect x="${BORDER / 2}" y="${BORDER / 2}" width="${60 - BORDER}" height="${60 - BORDER}" rx="${12 - BORDER / 2}" fill="none" stroke="#2B1D1B" stroke-width="${BORDER}"/>`, { x: 0, y: 0, w: 60, h: 60 }, 2)));

  // Todas las ventanas son la misma, estirada por el centro
  save('Lit window', await trim(await raster('<rect x="4" y="4" width="32" height="32" fill="#FFD96B" stroke="#2B1D1B" stroke-width="5"/>', { x: 0, y: 0, w: 40, h: 40 }, DETAIL)));

  // Los que son un mismo dibujo en otro sitio, tamaño o giro comparten el archivo, con el detalle del más grande
  const placed = /^<g transform="matrix\(1 0 0 1 0 0\)"><g transform="translate\(([-\d.]+),([-\d.]+)\) rotate\(([-\d.]+)\) scale\(([-\d.]+)\)">([\s\S]*)<\/g><\/g>$/;
  const shared = new Map();
  const eachImage = (list, does) => list.forEach(n => { if (n.t == 'img') does(n); if (n.kids) eachImage(n.kids, does); });
  for (const p of story.panels) {
    p.k = Math.max((p.r[2] - 2 * BORDER) / p.v[2], (p.r[3] - 2 * BORDER) / p.v[3]);
    eachImage(p.nodes, n => {
      const m = n.svg.match(placed);
      if (!m || m[5].split('<g transform="translate(').length - 1 != m[5].split('</g>').length - 1 && /<\/g><g/.test(m[5])) return;
      n.place = { x: +m[1], y: +m[2], turn: +m[3], scale: +m[4] }; n.body = m[5];
      shared.set(n.body, Math.max(shared.get(n.body) || 0, n.place.scale * p.k));
    });
  }
  const cuts = new Map();
  const draw = async (n, p, name, reach) => {
    if (n.body) {
      const scale = shared.get(n.body) * DETAIL, big = 540;
      if (!cuts.has(n.body)) {
        const size = Math.min(2 * big, 2048 / scale), box = { x: -size / 2, y: -size / 2, w: size, h: size };
        const cut = await trim(await raster(n.body, box, scale));
        cuts.set(n.body, { name: save(name, cut), x: box.x + cut.x / scale, y: box.y + cut.y / scale, w: cut.w / scale, h: cut.h / scale });
      }
      const c = cuts.get(n.body), s = n.place.scale, a = n.place.turn * Math.PI / 180, cx = (c.x + c.w / 2) * s, cy = (c.y + c.h / 2) * s;
      const x = n.place.x + cx * Math.cos(a) - cy * Math.sin(a), y = n.place.y + cx * Math.sin(a) + cy * Math.cos(a);
      const seen = x + c.w * s > p.v[0] - reach.x1 && x - c.w * s < p.v[0] + p.v[2] - reach.x0 && y + c.h * s > p.v[1] - MARGIN && y - c.h * s < p.v[1] + p.v[3] + MARGIN;
      return seen ? { sprite: c.name, x, y, w: c.w * s, h: c.h * s, turn: n.place.turn, flip: 1 } : null;
    }
    const box = { x: p.v[0] - reach.x1, y: p.v[1] - reach.y1, w: p.v[2] + reach.x1 - reach.x0, h: p.v[3] + reach.y1 - reach.y0 };
    const scale = Math.min(p.k * DETAIL, 2048 / box.w, 2048 / box.h);
    const cut = await trim(await raster(n.svg, box, scale));
    if (!cut) return null;
    // Lo que solo asoma en el margen, y no se mueve hasta la viñeta, no se ve nunca
    const x = box.x + cut.x / scale, y = box.y + cut.y / scale, w = cut.w / scale, h = cut.h / scale;
    if (!reach.moves && (x > p.v[0] + p.v[2] || x + w < p.v[0] || y > p.v[1] + p.v[3] || y + h < p.v[1])) return null;
    return { sprite: save(name, cut), x: x + w / 2, y: y + h / 2, w, h, turn: 0, flip: 1 };
  };

  // --- Los prefabs ---------------------------------------------------------------------------------------------------
  const guidOf = png => fs.readFileSync(png + '.meta', 'utf8').match(/guid: (\w+)/)[1];
  const script = name => fs.existsSync(GAME + 'Game/' + name + '.cs.meta') ? guidOf(GAME + 'Game/' + name + '.cs') : md5(name + '.cs');
  for (let s = 0; s < SCENES.length; s++) {
    const objects = [];
    // x, y: el punto de giro, en las unidades del padre desde su esquina superior izquierda
    const add = (parent, name, o) => { const k = `${s}/${objects.length}/${name}`; const e = { key: k, name, parent, kids: [], ...o }; objects.push(e); if (parent) parent.kids.push(e); return e; };
    const root = add(null, SCENES[s], { x: 0, y: 0, w: 1600, h: 900, px: .5, py: .5, root: true });
    const panels = [];
    for (const p of story.panels.filter(q => q.scene == s)) {
      const names = [...NAMES[`${s + 1}.${p.panel + 1}`]], [rx, ry, rw, rh] = p.r;
      const panel = add(root, `${p.panel + 1}. ${PANELS[s][p.panel]}`, { x: rx + rw / 2, y: ry + rh / 2, w: rw, h: rh, px: .5, py: .5, color: '#FFF3D6', mask: true, group: true });
      panels.push(panel);
      const drawing = add(panel, 'Drawing', { x: rw / 2, y: rh / 2, w: p.v[2], h: p.v[3], px: .5, py: .5, scale: p.k });
      const title = {};
      const build = async (list, parent, ox, oy, reach) => {
        for (const n of list) {
          if (n.t == 'shadow') {
            const [cx, cy, a, b] = n.c, [ma, , , md, me, mf] = n.m;
            add(parent, 'Shadow', { x: cx * ma + me - ox, y: cy * md + mf - oy, w: a * 2.04 * ma, h: b * 2 * 1.12 * md, px: .5, py: .5, sprite: 'Story/shadow' });
          } else if (n.t == 'sprite') addSprite(parent, n, ox, oy);
          else if (n.t == 'img' && n.window) {
            const [x, y, w, h] = n.window;
            add(parent, 'Lit window', { x: x + w / 2 - ox, y: y + h / 2 - oy, w: w + 5, h: h + 5, px: .5, py: .5, sprite: 'Story/lit_window', sliced: true });
          } else if (n.t == 'img') {
            const d = await draw(n, p, nameOf(n, names, title), reach);
            if (d) add(parent, d.sprite, { x: d.x - ox, y: d.y - oy, w: d.w, h: d.h, px: .5, py: .5, turn: d.turn, sprite: 'Story/' + file(d.sprite) });
          } else if (n.t == 'clip') {
            const [x, y, w, h] = n.r;
            const clip = add(parent, 'Below the slot', { x: x + w / 2 - ox, y: y + h / 2 - oy, w, h, px: .5, py: .5, mask: true });
            await build(n.kids, clip, x, y, reach);
          } else await addMove(n, p, parent, ox, oy, reach, names, title, build);
        }
      };
      const addSprite = (parent, n, ox, oy) => {
        const [a, b, , , e, f] = n.m, size = n.box[2], flip = Math.sign(a * n.m[3] - b * n.m[2]), scale = Math.hypot(a, b);
        const sprite = add(parent, n.id[0].toUpperCase() + n.id.slice(1).replace(/_/g, ' '), { x: e - ox, y: f - oy, w: size * scale, h: size * scale, px: .5, py: .5, turn: Math.atan2(b * flip, a * flip) * 180 / Math.PI, flip, sprite: n.id });
        return sprite;
      };
      const addMove = async (n, p, parent, ox, oy, reach, names, title, build) => {
        const motion = { id: n.cls, duration: parseFloat(n.dur) || keys[n.cls].duration, ahead: -parseFloat(n.delay) || 0 };
        const far = keys[n.cls].keys, sum = { moves: true, x0: reach.x0 + Math.min(0, ...far.map(k => k.x)), x1: reach.x1 + Math.max(0, ...far.map(k => k.x)), y0: reach.y0 + Math.min(0, ...far.map(k => k.y)), y1: reach.y1 + Math.max(0, ...far.map(k => k.y)) };
        const [bx, by, bw, bh] = n.box || p.v, o = n.o;
        const holder = { kids: [], key: '', name: '' };
        const start = objects.length;
        // Primero lo de dentro, para saber si es un solo dibujo
        const probe = add(parent, '', { x: bx + o[0] - ox, y: by + o[1] - oy, w: bw, h: bh, px: o[0] / bw, py: o[1] / bh, motion, group: far.some(k => k.alpha != 1) });
        if (!n.box) probe.x = p.v[0] + (o[0] - p.v[0]) - ox, probe.y = p.v[1] + (o[1] - p.v[1]) - oy, probe.px = (o[0] - p.v[0]) / bw, probe.py = (o[1] - p.v[1]) / bh;
        await build(n.kids, probe, bx, by, sum);
        const only = probe.kids[0];
        if (!only) { parent.kids.pop(); objects.length = start; return; }
        const scales = far.some(k => k.scaleX != 1 || k.scaleY != 1);
        if (probe.kids.length == 1 && !only.motion && !only.mask && !only.kids.length && !(scales && only.turn) && !probe.group) {
          // El punto de giro, dentro del propio dibujo
          const dx = probe.px * bw - only.x, dy = probe.py * bh - only.y;
          if (!only.turn && only.flip != -1) { only.px = .5 + dx / only.w; only.py = .5 + dy / only.h; only.x = probe.x; only.y = probe.y; }
          else if (Math.hypot(dx, dy) < .5 || !far.some(k => k.turn) && !scales) { only.x += probe.x - probe.px * bw; only.y += probe.y - probe.py * bh; }
          else { probe.name = only.name + ' motion'; return; }
          only.motion = motion; only.parent = parent; parent.kids[parent.kids.indexOf(probe)] = only; objects.splice(objects.indexOf(probe), 1);
          return;
        }
        probe.name = !n.box ? 'Camera' : probe.kids.length == 1 ? only.name + ' motion' : n.cls == 'peek' || n.cls == 'pushx' ? 'Group' : n.cls == 'breath' ? probe.kids[1].name + ' motion' : 'Together';
      };
      await build(p.nodes, drawing, p.v[0], p.v[1], { x0: -MARGIN, x1: MARGIN, y0: -MARGIN, y1: MARGIN });
      add(panel, 'Frame', { x: rw / 2, y: rh / 2, w: rw, h: rh, px: .5, py: .5, sprite: 'Story/frame', sliced: true });
    }
    // Los gatos que no están asustados parpadean con los párpados del juego. El de la foto, no.
    let blinks = 0;
    for (const o of objects.filter(e => /_cat$/.test(e.sprite || '') && !e.sprite.includes('/') && e.w > 100)) {
      if (s == 5 || o.motion && o.motion.id == 'tremble' || o.parent.motion && o.parent.motion.id == 'tremble') continue;
      add(o, 'Closed eyes', { x: o.w / 2, y: o.h / 2, w: o.w, h: o.h, px: .5, py: .5, sprite: o.sprite + '_lids', group: true, motion: { id: 'blink_eyes', duration: 3.4 + blinks % 4 * .5, ahead: blinks++ * 1.3 % 3 } });
    }
    writePrefab(SCENES[s], root, panels);
  }

  function nameOf(n, names, title) {
    if (n.name) return n.name;
    if (n.body && title[n.body]) return title[n.body];
    const name = names[n.label]; if (n.body) title[n.body] = name;
    if (name === undefined) throw new Error('Un dibujo sin nombre: ' + n.svg.slice(0, 200));
    return name;
  }

  function writePrefab(name, root, panels) {
    const yaml = ['%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:'];
    const base = 'm_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}';
    const ref = (o, what) => id(name + '/' + o.key + '/' + what);
    const list = []; (function all(o) { list.push(o); o.kids.forEach(all); })(root);
    for (const o of list) {
      const parts = ['rect'];
      const picture = o.sprite || o.color;
      if (picture) parts.push('renderer', 'image');
      if (o.group) parts.push('group');
      if (o.mask) parts.push('mask');
      if (o.motion) parts.push('motion');
      if (o.root) parts.push('page');
      const script114 = (what, guid, cls, body) => yaml.push(`--- !u!114 &${ref(o, what)}\nMonoBehaviour:\n  ${base}\n  m_GameObject: {fileID: ${ref(o, 'object')}}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n  m_Script: {fileID: 11500000, guid: ${guid}, type: 3}\n  m_Name: \n  m_EditorClassIdentifier: ${cls}\n${body}`);
      yaml.push(`--- !u!1 &${ref(o, 'object')}\nGameObject:\n  ${base}\n  serializedVersion: 6\n  m_Component:\n${parts.map(p => `  - component: {fileID: ${ref(o, p)}}`).join('\n')}\n  m_Layer: 5\n  m_Name: ${o.name}\n  m_TagString: Untagged\n  m_Icon: {fileID: 0}\n  m_NavMeshLayer: 0\n  m_StaticEditorFlags: 0\n  m_IsActive: 1`);
      const z = -(o.turn || 0), half = z * Math.PI / 360, anchor = o.root ? '0.5' : null, sc = o.scale || 1;
      yaml.push(`--- !u!224 &${ref(o, 'rect')}\nRectTransform:\n  ${base}\n  m_GameObject: {fileID: ${ref(o, 'object')}}\n  serializedVersion: 2\n  m_LocalRotation: {x: 0, y: 0, z: ${z ? Math.sin(half) : 0}, w: ${z ? Math.cos(half) : 1}}\n  m_LocalPosition: {x: 0, y: 0, z: 0}\n  m_LocalScale: {x: ${num(sc * (o.flip || 1))}, y: ${num(sc)}, z: 1}\n  m_ConstrainProportionsScale: 0\n  m_Children:${o.kids.length ? '\n' + o.kids.map(k => `  - {fileID: ${ref(k, 'rect')}}`).join('\n') : ' []'}\n  m_Father: {fileID: ${o.parent ? ref(o.parent, 'rect') : 0}}\n  m_LocalEulerAnglesHint: {x: 0, y: 0, z: ${num(z)}}\n  m_AnchorMin: {x: ${anchor || 0}, y: ${anchor || 1}}\n  m_AnchorMax: {x: ${anchor || 0}, y: ${anchor || 1}}\n  m_AnchoredPosition: {x: ${num(o.x)}, y: ${num(-o.y)}}\n  m_SizeDelta: {x: ${num(o.w)}, y: ${num(o.h)}}\n  m_Pivot: {x: ${num(o.px)}, y: ${num(1 - o.py)}}`);
      if (picture) {
        yaml.push(`--- !u!222 &${ref(o, 'renderer')}\nCanvasRenderer:\n  ${base}\n  m_GameObject: {fileID: ${ref(o, 'object')}}\n  m_CullTransparentMesh: 1`);
        const c = o.color ? [1, 3, 5].map(i => num(parseInt(o.color.slice(i, i + 2), 16) / 255)) : [1, 1, 1];
        const sprite = o.sprite ? `{fileID: 21300000, guid: ${guidOf(SPRITES + o.sprite + '.png')}, type: 3}` : '{fileID: 0}';
        script114('image', 'fe87c0e1cc204ed48ad3b37840f39efc', 'UnityEngine.UI::UnityEngine.UI.Image', `  m_Material: {fileID: 0}\n  m_Color: {r: ${c[0]}, g: ${c[1]}, b: ${c[2]}, a: 1}\n  m_RaycastTarget: 0\n  m_RaycastPadding: {x: 0, y: 0, z: 0, w: 0}\n  m_Maskable: 1\n  m_OnCullStateChanged:\n    m_PersistentCalls:\n      m_Calls: []\n  m_Sprite: ${sprite}\n  m_Type: ${o.sliced ? 1 : 0}\n  m_PreserveAspect: 0\n  m_FillCenter: 1\n  m_FillMethod: 4\n  m_FillAmount: 1\n  m_FillClockwise: 1\n  m_FillOrigin: 0\n  m_UseSpriteMesh: 0\n  m_PixelsPerUnitMultiplier: 1`);
      }
      if (o.group) yaml.push(`--- !u!225 &${ref(o, 'group')}\nCanvasGroup:\n  ${base}\n  m_GameObject: {fileID: ${ref(o, 'object')}}\n  m_Enabled: 1\n  m_Alpha: ${o.name == 'Closed eyes' ? 0 : 1}\n  m_Interactable: 1\n  m_BlocksRaycasts: 1\n  m_IgnoreParentGroups: 0`);
      if (o.mask) script114('mask', '3312d7739989d2b4e91e6319e9a96d76', 'UnityEngine.UI::UnityEngine.UI.RectMask2D', '  m_Padding: {x: 0, y: 0, z: 0, w: 0}\n  m_Softness: {x: 0, y: 0}');
      if (o.motion) script114('motion', script('StoryMotion'), 'KingOfTheStreet.Game::KingOfTheStreet.Game.StoryMotion', `  motion: ${motionName(o.motion.id)}\n  duration: ${num(o.motion.duration)}\n  ahead: ${num(o.motion.ahead)}`);
      if (o.root) script114('page', script('StoryPage'), 'KingOfTheStreet.Game::KingOfTheStreet.Game.StoryPage', `  panels:\n${panels.map(p => `  - {fileID: ${ref(p, 'rect')}}`).join('\n')}`);
    }
    const out = GAME + 'Resources/Story/' + name + '.prefab';
    fs.writeFileSync(out, yaml.join('\n') + '\n');
    fs.writeFileSync(out + '.meta', `fileFormatVersion: 2\nguid: ${md5('Story/' + name)}\nPrefabImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
  }

  function folderMeta(dir) { fs.writeFileSync(dir + '.meta', `fileFormatVersion: 2\nguid: ${md5(path.relative(GAME, dir) + '/')}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }

  function writeMeta(png, name) {
    // Los mismos ajustes que un dibujo de la interfaz, con más calidad, porque ocupan toda la pantalla
    let meta = fs.readFileSync(SPRITES + 'Interface/Icons/lock_left.png.meta', 'utf8');
    meta = meta.replace(/guid: \w+/, 'guid: ' + md5('Sprites/Story/' + name)).replace(/spriteID: \w+/, 'spriteID: ' + md5('sprite/' + name)).replace(/textureCompression: 1/g, 'textureCompression: 2').replace(/spritePixelsToUnits: 400/, 'spritePixelsToUnits: ' + ({ Frame: 200, 'Lit window': 150 }[name] || 100));
    if (name == 'Frame') meta = meta.replace(/spriteBorder: .*/, 'spriteBorder: {x: 28, y: 28, z: 28, w: 28}');
    if (name == 'Lit window') meta = meta.replace(/spriteBorder: .*/, 'spriteBorder: {x: 12, y: 12, z: 12, w: 12}');
    fs.writeFileSync(png + '.meta', meta);
  }

  // --- Los datos -----------------------------------------------------------------------------------------------------
  const cues = await page.evaluate(() => ({ more: MORE, end: END, cues: CUES.map(c => c.q) }));
  keys.blink_eyes = { ease: [0, 0, 1, 1], hold: true, keys: [{ at: 0, alpha: 0 }, { at: .95, alpha: 1 }, { at: 1, alpha: 0 }].map(k => ({ x: 0, y: 0, turn: 0, scaleX: 1, scaleY: 1, ...k })) };
  keys.nudge = { alternate: true, ease: [.42, 0, .58, 1], keys: [{ at: 0 }, { at: 1, x: 7 }] };
  const plain = { x: 0, y: 0, turn: 0, scaleX: 1, scaleY: 1, alpha: 1 };
  const data = {
    continueAt: cues.more, closeAt: cues.end, panelGap: 1.8, panelTime: .45,
    scenes: SCENES.map((name, i) => ({ id: name, ...WHEN[i], sounds: cues.cues[i].map(([at, sound, volume, pitch]) => ({ at, sound: sound == 'meow' ? 'Effects/meow' : 'Story/scene_' + sound, volume, pitch })) })),
    motions: Object.entries(keys).filter(([k]) => k != 'panel').concat([['panel', keys.panel]]).map(([k, m]) => ({ id: motionName(k), ...(m.alternate ? { alternate: true } : {}), ...(m.once ? { once: true } : {}), ...(m.hold ? { hold: true } : {}), ease: m.ease, keys: m.keys.map(q => ({ at: q.at, ...plain, ...q })) }))
  };
  // Una línea por sonido y por posición, para que se lea bien
  const text = JSON.stringify(data, null, 2).replace(/\{\s+("(?:at)"[^{}]*?)\s+\}/g, (_, t) => '{ ' + t.replace(/\s*\n\s*/g, ' ') + ' }').replace(/"ease": \[([^\]]*)\]/g, (_, t) => '"ease": [' + t.replace(/\s+/g, ' ').trim() + ']');
  fs.writeFileSync(GAME + 'Resources/Data/story.json', text + '\n');
  if (!fs.existsSync(GAME + 'Resources/Data/story.json.meta')) fs.writeFileSync(GAME + 'Resources/Data/story.json.meta', `fileFormatVersion: 2\nguid: ${md5('Data/story.json')}\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
  console.log([...used.keys()].join(', '));
  await browser.close();
})();

// Dentro del visor: separa cada viñeta en lo que se mueve, los sprites del juego, las sombras y el resto
function readPanels() {
  const style = document.createElement('style');
  style.textContent = '#probe g[class]{transform-box:fill-box;transform-origin:center;animation:none!important}#probe .cam,#probe .push{transform-box:view-box!important}';
  document.head.appendChild(style);
  const host = document.createElement('div'); document.body.appendChild(host);
  const panels = [];
  SC.forEach((scene, si) => scene.p.forEach((q, pi) => {
    const [, , pw, ph] = q.r, [x, y, w] = q.v, h = w * ph / pw;
    host.innerHTML = `<svg id="probe" width="${w}" height="${h}" viewBox="${x} ${y} ${w} ${h}">${q.s()}</svg>`;
    const svg = host.firstChild, base = svg.getScreenCTM().inverse(), mat = e => base.multiply(e.getScreenCTM()), arr = m => [m.a, m.b, m.c, m.d, m.e, m.f];
    const kind = e => e.tagName == 'use' ? 'sprite' : e.tagName == 'ellipse' && e.getAttribute('fill') == 'rgba(43,29,27,.25)' ? 'shadow' : e.tagName != 'g' ? '' : e.hasAttribute('class') ? 'move' : e.hasAttribute('clip-path') ? 'clip' : '';
    const deep = e => kind(e) || [...e.children].some(deep);
    const walk = (e, list) => {
      for (const c of e.children) {
        const t = kind(c);
        if (c.tagName == 'defs' || c.tagName == 'clipPath') continue;
        if (t == 'sprite') list.push({ t, id: c.getAttribute('href').slice(3), m: arr(mat(c)), box: ['x', 'y', 'width', 'height'].map(k => +c.getAttribute(k)) });
        else if (t == 'shadow') list.push({ t, m: arr(mat(c)), c: ['cx', 'cy', 'rx', 'ry'].map(k => +c.getAttribute(k)) });
        else if (t == 'move') {
          const view = c.classList.contains('cam') || c.classList.contains('push'), b = c.getBBox(), m = mat(c);
          const o = getComputedStyle(c).transformOrigin.split(' ').map(parseFloat);
          // Un grupo que está dentro de otro desplazado
          const n = { t, cls: c.getAttribute('class'), dur: c.style.animationDuration, delay: c.style.animationDelay, box: view ? null : [b.x + m.e, b.y + m.f, b.width, b.height], o, kids: [] };
          list.push(n); walk(c, n.kids);
        } else if (t == 'clip') {
          const r = svg.querySelector(c.getAttribute('clip-path').slice(4, -1) + ' rect'), n = { t, r: ['x', 'y', 'width', 'height'].map(k => +r.getAttribute(k)), kids: [] };
          list.push(n); walk(c, n.kids);
        } else if (c.tagName == 'g' && deep(c)) walk(c, list);
        else {
          const m = arr(mat(c.parentNode)).map(v => Math.round(v * 1e6) / 1e6), s = `<g transform="matrix(${m.join(' ')})">${new XMLSerializer().serializeToString(c).replace(/ xmlns(:\w+)?="[^"]*"/g, '')}</g>`;
          const last = list[list.length - 1];
          if (last && last.t == 'img') last.svg += s; else list.push({ t: 'img', svg: s });
        }
      }
    };
    let nodes = []; walk(svg, nodes);
    // Las ventanas que se apagan van delante de la ciudad, que así es un solo dibujo. Las que tapa la casa sobran.
    const city = list => {
      const first = list.findIndex(n => n.cls == 'win'); if (first < 0) return list;
      const last = list.map(n => n.cls).lastIndexOf('win'), all = list.slice(first - 1, last + 2), houses = si == 1 && pi == 1 ? 480 : 0;
      return [...list.slice(0, first - 1), { t: 'img', svg: all.filter(n => n.t == 'img').map(n => n.svg).join('') }, ...all.filter(n => n.cls == 'win' && n.box[0] > houses), ...list.slice(last + 2)];
    };
    nodes = city(nodes); nodes.forEach(n => { if (n.kids) n.kids = city(n.kids); });
    const windows = list => list.forEach(n => { if (n.cls == 'win') n.kids[0].window = ['x', 'y', 'width', 'height'].map(k => +n.kids[0].svg.match(new RegExp(' ' + k + '="([-\\d.]+)"'))[1]); if (n.kids) windows(n.kids); });
    windows(nodes);
    // La postal cae encima del felpudo, no debajo
    if (si == 5 && pi == 0) { const [room, card, mat] = nodes; room.svg += mat.svg; nodes = [room, card]; }
    panels.push({ scene: si, panel: pi, r: q.r, v: [x, y, w, h], nodes });
  }));
  // El nombre de cada dibujo, en orden
  const group = { twk: 'Stars', win: 'Lit window', blink: 'Eyes' };
  for (const p of panels) {
    let i = 0; const seen = new Map();
    const label = (list, cls) => list.forEach(n => {
      if (n.kids) label(n.kids, n.cls);
      if (n.t != 'img') return;
      const body = n.svg.replace(/translate\([^)]*\) rotate\([^)]*\) scale\([^)]*\)/, ''), key = group[cls] || (cls == 'drive' ? 'car' : p.scene == 2 && p.panel == 0 && cls == 'drift' ? 'clouds' : /<circle/.test(n.svg) ? 'flower' : cls == 'sway' && /M-12 0/.test(n.svg) ? 'tree' : p.scene == 3 && p.panel == 1 && cls == 'breath' ? 'cat' : body);
      n.hidden = false; if (!seen.has(key)) seen.set(key, i++); n.label = seen.get(key);
    });
    label(p.nodes, '');
    if (location.hash == '#labels') console.log(p.scene + 1, p.panel + 1, i);
  }
  return { panels, defs: DEFS.replace(/^<svg[^>]*>/, '').replace(/<symbol[\s\S]*<\/symbol>/, '').replace(/<\/svg>$/, '') };
}

// Dentro del visor: el recorrido de cada movimiento de comic.css
function readMotions() {
  const eases = { linear: [0, 0, 1, 1], 'ease-in-out': [.42, 0, .58, 1], 'ease-out': [0, 0, .58, 1] };
  const frames = {}, rules = [...document.styleSheets].flatMap(s => [...s.cssRules]);
  rules.filter(r => r.type == CSSRule.KEYFRAMES_RULE).forEach(r => frames[r.name] = r);
  const read = text => {
    const v = { x: 0, y: 0, turn: 0, scaleX: 1, scaleY: 1 }; let scale = 1;
    for (const [, f, a] of (text || '').matchAll(/(\w+)\(([^)]*)\)/g)) {
      const n = a.split(',').map(parseFloat);
      if (f == 'translate') { v.x = n[0]; v.y = n[1] || 0; } else if (f == 'translateX') v.x = n[0]; else if (f == 'translateY') v.y = n[0] * scale;
      else if (f == 'rotate') v.turn = n[0]; else if (f == 'scaleX') v.scaleX = n[0]; else if (f == 'scale') { v.scaleX = n[0]; v.scaleY = n.length > 1 ? n[1] : n[0]; scale = n[0]; }
    }
    return v;
  };
  const motions = {};
  const names = [...new Set(SC.flatMap(s => s.p.flatMap(p => [...p.s().matchAll(/class="(\w+)"/g)].map(m => m[1]))))];
  for (const name of [...names, 'panel']) {
    const st = Object.assign({}, ...rules.filter(r => r.selectorText == '.' + name).map(r => ({ name: r.style.animationName, ease: r.style.animationTimingFunction, dir: r.style.animationDirection, count: r.style.animationIterationCount, dur: r.style.animationDuration })));
    const ks = []; [...frames[st.name || name].cssRules].forEach(k => k.keyText.split(',').forEach(t => ks.push({ at: Math.round(parseFloat(t) * 10) / 1000, ...read(k.style.transform), alpha: k.style.opacity === '' ? 1 : +k.style.opacity })));
    ks.sort((a, b) => a.at - b.at);
    const rest = { x: 0, y: 0, turn: 0, scaleX: 1, scaleY: 1, alpha: 1 };
    if (ks[0].at > 0) ks.unshift({ at: 0, ...rest });
    if (ks[ks.length - 1].at < 1) ks.push({ at: 1, ...rest });
    const ease = st.ease || 'ease-in-out', bezier = ease.match(/cubic-bezier\(([^)]*)\)/), once = st.count == '1' || name == 'panel';
    motions[name] = { alternate: !once && !(st.dir == 'normal'), once, hold: /steps/.test(ease), ease: bezier ? bezier[1].split(',').map(Number) : eases[ease] || [0, 0, 1, 1], keys: ks, duration: parseFloat(st.dur) || 2 };
  }
  return motions;
}
