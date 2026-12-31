# Cinemáticas (0.8.6)

La historia del juego en 6 escenas sin texto, con 16 viñetas que se mueven y sus sonidos. No es código del juego: es la referencia para montarlas en Unity.

- `historia.html`: visor completo. Se abre en el navegador, sin nada más. El sonido empieza con el primer clic. Los títulos y los botones son del visor, no del juego.
- `escena-1.png` a `escena-6.png`: cada escena con todas sus viñetas.
- `Sonidos`: 21 efectos en WAV, a 44,1 kHz. Son originales, generados por `Fuentes/sounds.cs` sin usar muestras de nadie. El maullido es el del juego, `meow.wav`.
- `Fuentes/comic.js`: las viñetas. En `SC`, `r` es el sitio de cada una en una página de 1600 × 900 y `v`, la parte del dibujo que se ve.
- `Fuentes/comic.css`: los movimientos, con su recorrido y duración.
- `Fuentes/cues.js`: en qué segundo suena cada efecto, con su volumen y su tono, y los tiempos de «Continuar...» y del cierre.
- `Fuentes/story.js`: piezas de los dibujos. Usa también `cats.js` y `bosses.js`, de `Design/Jefes/Fuentes`.
- `Fuentes/player.js`: el visor.
- `Fuentes/to-unity.js`: saca de aquí los dibujos, los prefabs y `story.json` del juego. Vuelve a escribirlos enteros: lo que se haya cambiado en el Inspector se pierde.
- `Fuentes/preview.js`: dibuja las escenas del juego sin abrir Unity, y con `--visor`, también las del visor, para compararlas.

| Escena | Viñetas |
|---|---|
| 1. La postal | 3 |
| 2. La escapada | 3 |
| 3. Un sitio verde | 3 |
| 4. El último tramo | 2 |
| 5. La llegada | 3 |
| 6. Una huella | 2 |

A los 5 segundos sale «Continuar...», abajo a la derecha. A los 15, la escena se cierra sola. La postal de la escena 6 cae una sola vez y se queda en el felpudo; el resto de movimientos se repiten hasta el cierre.
