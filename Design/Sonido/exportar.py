"""Graba en WAV los sonidos elegidos de audio.js y de extra.js, dentro de Resources/Audio.

Uso: python Design/Sonido/exportar.py, y abrir http://127.0.0.1:8792 en el navegador. Al terminar se cierra solo.
Con http://127.0.0.1:8792/#nuevos graba solo los de extra.js.
"""
import array
import http.server
import pathlib
import threading
import wave

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "Assets/KingOfTheStreet/Resources/Audio"
PAGE = """<!DOCTYPE html><meta charset="utf-8"><title>Exportar</title><p id="p">Grabando…</p><script src="audio.js"></script><script src="extra.js"></script><script>
// Nombre del archivo: [sonido de audio.js, estilo]. 0 es Juguete; 1, Casero, y 2, Arcade.
const EFFECTS = { button: ['click', 1], place_cat: ['place', 1], upgrade: ['upgrade', 0], sell: ['sell', 0], denied: ['no', 0],
  meow: ['meow', 2], scratch: ['scratch', 2], throw: ['cork', 1], stain: ['sick', 0], splash: ['water', 2], bowling_ball: ['ball', 1], laser: ['laser', 0],
  mouse_weakened: ['mouse', 0], bird_weakened: ['bird', 0], enemy_escaped: ['escape', 1],
  wave_start: ['wave', 1], wave_cleared: ['clear', 0], boss: ['boss', 1], ability: ['active', 1], cat_asleep: ['sleep', 0], new_cat: ['newcat', 2], phase_cleared: ['phase', 1], defeat: ['lose', 0] };
const MUSIC = { house: 'patio-casa', street: 'patio', park: 'patio-parque', countryside: 'patio-campo', night: 'patio-noche' };
// Los de extra.js se llaman igual que su archivo. Los que no están en la lista son Casero, y el ambiente tiene una sola versión.
const TOY = ['kite_attack', 'ufo_attack', 'ball_hit', 'toy_car_horn', 'danger', 'countdown', 'ability_bile', 'ability_strike', 'ability_concert', 'truck_bag', 'kid_laugh',
  'bulldog_bark', 'scarecrow_whisper', 'hamster_roll', 'egg_hatch', 'prop_move', 'shop_open', 'shop_close'], DISCARDED = ['cat_wakes'];
const send = async (name, rate, x) => { const r = await fetch(name + '?' + rate, { method: 'POST', body: x }); if (!r.ok) throw await r.text(); };
(async () => {
  for (const name in MORE) if (!DISCARDED.includes(name)) { const one = MORE[name].make.length === 1; await send((one ? 'Ambient/' : 'Effects/') + name, 44100, await renderExtra(name, one || TOY.includes(name) ? 0 : 1)); }
  if (location.hash !== '#nuevos') {
  for (const name in EFFECTS) await send('Effects/' + name, 44100, await renderSound(...EFFECTS[name]));
  for (const name in MUSIC) {
    const r = await renderTrack(TRACKS.find(t => t.id === MUSIC[name]));
    await send(`Music/${name}_calm`, RATE, r.calm); await send(`Music/${name}_wave`, RATE, r.beat); await send(`Music/${name}_boss`, RATE, r.boss);
  }
  }
  document.getElementById('p').textContent = await (await fetch('fin', { method: 'POST' })).text();
})().catch(e => document.getElementById('p').textContent = 'Error: ' + e);
</script>"""


class Handler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *args):
        super().__init__(*args, directory=str(HERE))

    def reply(self, text, kind="text/plain", status=200):
        body = text.encode()
        self.send_response(status)
        self.send_header("Content-Type", kind + "; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path == "/":
            self.reply(PAGE, "text/html")
        else:
            super().do_GET()

    def do_POST(self):
        data = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path == "/fin":
            self.reply("Listo. Ya puedes cerrar esta página.")
            threading.Thread(target=self.server.shutdown).start()
            return
        name, rate = self.path[1:].split("?")
        samples = array.array("f", data)
        peak = max(abs(v) for v in samples)
        if peak > 1 or ".." in name:
            self.reply(f"{name}: pico {peak:.2f}, se cortaría", status=400)
            return
        path = OUT / (name + ".wav")
        path.parent.mkdir(parents=True, exist_ok=True)
        with wave.open(str(path), "wb") as f:
            f.setparams((1, 2, int(rate), 0, "NONE", ""))
            f.writeframes(array.array("h", (round(v * 32767) for v in samples)).tobytes())
        print(f"{name}: {len(samples) / int(rate):.2f} s, pico {peak:.2f}", flush=True)
        self.reply("ok")

    def log_message(self, *args):
        pass


http.server.ThreadingHTTPServer(("127.0.0.1", 8792), Handler).serve_forever()
