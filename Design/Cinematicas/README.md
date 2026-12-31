# Cinemáticas (0.8.6)

La historia del juego en 6 escenas sin texto, con 16 viñetas que se mueven y sus sonidos. No es código del juego: es la referencia para montarlas en Unity.

- `historia.html`: visor completo. Se abre en el navegador, sin nada más. El sonido empieza con el primer clic. Los títulos y los botones son del visor, no del juego.
- `escena-1.png` a `escena-6.png`: cada escena con todas sus viñetas.
- `Sonidos`: 21 efectos en WAV, a 44,1 kHz. Son originales, generados por `Fuentes/sounds.cs` sin usar muestras de nadie. El maullido es el del juego, `meow.wav`.
- `Fuentes/comic.js`: las viñetas. En `SC`, `r` es el sitio de cada una en una página de 1600 × 900 y `v`, la parte del dibujo que se ve.
- `Fuentes/comic.css`: los movimientos, con su recorrido y duración.
- `Fuentes/cues.js`: cuánto dura cada escena y en qué segundo suena cada efecto, con su volumen y su tono.
- `Fuentes/story.js`: piezas de los dibujos. Usa también `cats.js` y `bosses.js`, de `Design/Jefes/Fuentes`.
- `Fuentes/player.js`: el visor.

| Escena | Viñetas | Duración |
|---|---|---|
| 1. La postal | 3 | 8 s |
| 2. La escapada | 3 | 8 s |
| 3. Un sitio verde | 3 | 8 s |
| 4. El último tramo | 2 | 6,5 s |
| 5. La llegada | 3 | 8,5 s |
| 6. Una huella | 2 | 7 s |
