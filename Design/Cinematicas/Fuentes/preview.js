// Dibuja las escenas del juego sin Unity, a partir de sus prefabs y de story.json. Con Playwright y Chromium:
//   node Design/Cinematicas/Fuentes/preview.js /tmp/fotogramas 6.5 [escena...]
// Deja una imagen por escena, en ese segundo. Con --visor, también la del visor, para compararlas.
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), { execFileSync } = require('child_process');
const REPO = path.resolve(__dirname, '../../..'), GAME = REPO + '/Assets/KingOfTheStreet/', [out, ...rest] = process.argv.slice(2);
const viewer = rest.includes('--visor'), times = rest[0].split(',').map(Number), story = JSON.parse(fs.readFileSync(GAME + 'Resources/Data/story.json'));
const wanted = rest.slice(1).filter(a => a != '--visor'), scenes = story.scenes.filter(s => !wanted.length || wanted.includes(s.id));

const sprites = {};
(function find(dir) { for (const f of fs.readdirSync(dir, { withFileTypes: true })) if (f.isDirectory()) find(dir + '/' + f.name); else if (f.name.endsWith('.png.meta')) { const m = fs.readFileSync(dir + '/' + f.name, 'utf8'), g = k => m.match(k); sprites[g(/guid: (\w+)/)[1]] = { file: dir + '/' + f.name.slice(0, -5), ppu: +g(/spritePixelsToUnits: ([\d.]+)/)[1], border: g(/spriteBorder: \{x: ([\d.]+)/)[1] }; } })(GAME + 'Resources/Sprites');

function read(file) {
  const parts = {}; for (const p of fs.readFileSync(file, 'utf8').split('\n--- ').slice(1)) { const [, type, id] = p.match(/^!u!(\d+) &(\d+)/); parts[id] = { type, text: p }; }
  const v = (t, k) => { const m = t.match(new RegExp(k + ': \\{([^}]*)\\}')); return Object.fromEntries(m[1].split(', ').map(e => { const [a, b] = e.split(': '); return [a, isNaN(b) ? b : +b]; })); };
  const list = [], byRect = {};
  for (const [id, p] of Object.entries(parts)) if (p.type == '224') {
    const t = p.text, own = t.match(/m_GameObject: \{fileID: (\d+)/)[1], n = { id, name: parts[own].text.match(/m_Name: (.*)/)[1], kids: [...t.split('m_Children:')[1].split('m_Father')[0].matchAll(/fileID: (\d+)/g)].map(m => m[1]), pos: v(t, 'm_AnchoredPosition'), size: v(t, 'm_SizeDelta'), pivot: v(t, 'm_Pivot'), scale: v(t, 'm_LocalScale'), turn: v(t, 'm_LocalEulerAnglesHint').z, father: t.match(/m_Father: \{fileID: (\d+)/)[1] };
    for (const [, c] of parts[own].text.matchAll(/component: \{fileID: (\d+)/g)) {
      const x = parts[c].text;
      if (/UI\.Image\n/.test(x)) { const s = v(x, 'm_Sprite'), col = v(x, 'm_Color'); n.image = { ...(s.guid ? sprites[s.guid] : {}), sliced: /m_Type: 1/.test(x), color: `rgb(${col.r * 255},${col.g * 255},${col.b * 255})` }; }
      if (/RectMask2D\n/.test(x)) n.mask = true;
      if (/StoryMotion\n/.test(x)) n.motion = { id: x.match(/motion: (\w+)/)[1], duration: +x.match(/duration: ([\d.]+)/)[1], ahead: +x.match(/ahead: ([\d.]+)/)[1] };
      if (/StoryPage\n/.test(x)) n.panels = [...x.split('panels:')[1].matchAll(/fileID: (\d+)/g)].map(m => m[1]);
    }
    byRect[id] = n; list.push(n);
  }
  const root = list.find(n => n.father == '0'); root.panels.forEach((id, i) => byRect[id].motion = { id: 'panel', duration: story.panelTime, ahead: -i * story.panelGap });
  return { root, byRect, list };
}

(async () => {
  fs.mkdirSync(out, { recursive: true });
  const pages = scenes.map(s => ({ s, ...read(GAME + 'Resources/Story/' + s.id + '.prefab') }));
  // Las posiciones las calcula el propio código del juego
  const asks = []; for (const t of times) for (const p of pages) for (const n of p.list) if (n.motion) asks.push({ n, t, line: `${n.motion.id} ${n.motion.duration} ${t + n.motion.ahead}` });
  fs.writeFileSync(out + '/asks.txt', asks.map(a => a.line).join('\n'));
  const dll = process.env.CORE_TESTS, cmd = dll ? [dll] : ['run', '-c', 'Release', '--project', REPO + '/Tools/CoreTests', '--'];
  execFileSync('dotnet', [...cmd, '--story', out + '/asks.txt'], { maxBuffer: 1e9 }).toString().trim().split('\n').forEach((l, i) => { (asks[i].n.poses ||= {})[asks[i].t] = l.split(' ').map(Number); });
  const browser = await chromium.launch(), page = await browser.newPage({ viewport: { width: 1600, height: 900 } });
  const seen = await browser.newPage({ viewport: { width: 1700, height: 1200 } });
  if (viewer) { await seen.goto('file://' + path.resolve(__dirname, '../historia.html')); await seen.addStyleTag({ content: 'body{padding:0!important}#page{width:1600px!important;flex:none}' }); }
  for (const p of pages) for (const t of times) {
    const html = (n, parent) => {
      const [x, y, turn, sx, sy, alpha] = n.poses ? n.poses[t] : [0, 0, 0, 1, 1, 1], pw = parent ? parent.size.x : 0, i = n.image;
      const left = parent ? n.pos.x - n.pivot.x * n.size.x : 0, top = parent ? -n.pos.y - (1 - n.pivot.y) * n.size.y : 0;
      const style = [`left:${left}px;top:${top}px;width:${n.size.x}px;height:${n.size.y}px;transform-origin:${n.pivot.x * 100}% ${(1 - n.pivot.y) * 100}%`, `transform:translate(${x}px,${y}px) rotate(${-n.turn + turn}deg) scale(${n.scale.x * sx},${n.scale.y * sy})`, `opacity:${alpha}`];
      if (n.mask) style.push('overflow:hidden'); if (i && !i.file) style.push('background:' + i.color);
      const url = i && i.file && 'file://' + i.file, w = i && i.border * 100 / i.ppu;
      const pic = !url ? '' : i.sliced ? `<div style="inset:0;border:${w}px solid;border-image:url(${url}) ${i.border} fill"></div>` : `<img src="${url}" style="width:100%;height:100%">`;
      return `<div style="${style.join(';')}">${pic}${n.kids.map(k => html(p.byRect[k], n)).join('')}</div>`;
    };
    const f = out + '/page.html'; fs.writeFileSync(f, `<style>*{box-sizing:border-box}body{margin:0;background:#2B3453}div,img{position:absolute;display:block}</style>${html(p.root)}`);
    await page.goto('file://' + f, { waitUntil: 'load' }); await page.screenshot({ path: `${out}/${p.s.id}-${t}.png` });
    if (viewer) {
      // Para en ese segundo todos los movimientos del visor
      await seen.evaluate(async ([i, t]) => { await show(i); document.querySelector('#more').style.display = 'none'; document.getAnimations().forEach(a => { a.pause(); a.currentTime = t * 1000; }); }, [story.scenes.indexOf(p.s), t]);
      await (await seen.$('#page')).screenshot({ path: `${out}/${p.s.id}-${t}-visor.png` });
    }
  }
  await browser.close();
})();
