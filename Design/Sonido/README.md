# Sonido: música y efectos

Los eligió Tomás el 30/12/2026, entre las opciones que propuso Claude. Están generados por código, sin muestras ni recursos de terceros. Las pistas ya están en `Assets/KingOfTheStreet/Resources/Audio`, pero **el juego todavía no las usa**. El sonido entra en la 0.8.0: el encargo para integrarlas está en [PROMPT.md](PROMPT.md).

| Archivo | Contenido |
|---|---|
| `index.html` | La página para escuchar y comparar las opciones. Se abre en el navegador |
| `audio.js` | El código que genera todos los sonidos, también los que no se eligieron |
| `exportar.py` | Graba en WAV los elegidos. Al cambiar un sonido en `audio.js`, hay que volver a pasarlo. Los `.meta` se conservan |

## Música

Una por fase, todas de la familia de «Patio de vecinos»: comparten el motivo y casi todas la guitarra. Están en `Audio/Music`, en WAV mono de 32 kHz.

| Archivos | Fase (`id`) | Nombre | Pulsos por minuto | Duración |
|---|---|---|---|---|
| `house_*` | Casa (`house`) | Patio en casa | 98 | 19,59 s |
| `street_*` | Calle (`street`) | Patio de vecinos | 104 | 18,46 s |
| `park_*` | Parque (`park`) | Patio en el parque | 94 | 20,43 s |
| `countryside_*` | Campo (`countryside`) | Patio al atardecer | 116 | 16,55 s |
| `night_*` | Modo infinito (`night`) | Patio de noche | 86 | 22,33 s |

Cada música son tres pistas de la misma duración, que se repiten sin corte y suenan a la vez:

- `_calm`: melodía y acordes. Suena siempre.
- `_wave`: percusión y bajo. Se suma durante la oleada.
- `_boss`: tambores graves y cuerda insistente. Se suma con el jefe.

Las tres tienen ya el volumen que les toca entre sí. No hay que igualarlas ni activar `Normalize`.

## Efectos

Están en `Audio/Effects`, en WAV mono de 44,1 kHz. Todos se han grabado con una intensidad parecida, y la columna «Volumen» es el que tenía cada uno en la página, para que ninguno destaque de más.

| Archivo | Cuándo suena | Estilo | Volumen |
|---|---|---|---|
| `button` | Pulsar un botón | Casero | 0,5 |
| `place_cat` | Colocar un gato | Casero | 0,8 |
| `upgrade` | Mejorar | Juguete | 0,8 |
| `sell` | Vender | Juguete | 0,7 |
| `denied` | No se puede | Juguete | 0,6 |
| `meow` | Maullido al colocarlo | Arcade | 0,7 |
| `scratch` | Zarpazo del básico | Arcade | 0,45 |
| `throw` | Piedra o corcho | Casero | 0,5 |
| `stain` | Mancha del enfermo | Juguete | 0,55 |
| `splash` | Salpicadura del flotador | Arcade | 0,5 |
| `bowling_ball` | Bola del Bolos | Casero | 0,7 |
| `laser` | Puntero Láser | Juguete | 0,35 |
| `mouse_weakened` | Ratón debilitado | Juguete | 0,6 |
| `bird_weakened` | Pájaro debilitado | Juguete | 0,6 |
| `enemy_escaped` | Una presa llega a la comida | Casero | 0,75 |
| `wave_start` | Empieza la oleada | Casero | 0,8 |
| `wave_cleared` | Oleada superada | Juguete | 0,8 |
| `boss` | Aparece el jefe | Casero | 0,9 |
| `ability` | Habilidad activa | Casero | 0,85 |
| `cat_asleep` | Un gato se duerme | Juguete | 0,65 |
| `new_cat` | Gato nuevo | Arcade | 0,9 |
| `phase_cleared` | Fase superada | Casero | 0,9 |
| `defeat` | Derrota | Juguete | 0,8 |
