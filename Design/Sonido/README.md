# Sonido: música y efectos

Los eligió Tomás el 30/12/2026, entre las opciones que propuso Claude. Están generados por código, sin muestras ni recursos de terceros. Las pistas ya están en `Assets/KingOfTheStreet/Resources/Audio`, y el juego las usa desde la 0.8.0. El encargo que se siguió para integrarlas está en [PROMPT.md](PROMPT.md).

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

## Sonidos de la 0.8.1

Son 55 más, que eligió Tomás el 30/12/2026. El juego los usa desde la 0.8.1. El encargo que se siguió para integrarlos, con el momento y el volumen de cada uno, está en [PROMPT-0.8.1.md](PROMPT-0.8.1.md).

- **Escucharlos:** `faltan.html`. Los genera `extra.js`, que usa las piezas de `audio.js`.
- **Grabarlos otra vez:** `exportar.py`, con `http://127.0.0.1:8792/#nuevos` para no tocar los demás.
- **Formato:** 50 en `Audio/Effects`, en WAV mono de 44,1 kHz sin comprimir, y 5 en `Audio/Ambient`, que Unity comprime.
- **Se repiten sin corte:** `vacuum_hum`, `loud_car_beat`, `tractor_engine`, `hamster_roll` y los cinco ambientes.
- **Descartado:** «Gato que se despierta».

| Estilo | Archivos |
|---|---|
| Juguete | `kite_attack`, `ufo_attack`, `ball_hit`, `toy_car_horn`, `danger`, `countdown`, `ability_bile`, `ability_strike`, `ability_concert`, `truck_bag`, `kid_laugh`, `bulldog_bark`, `scarecrow_whisper`, `hamster_roll`, `egg_hatch`, `prop_move`, `shop_open`, `shop_close` |
| Casero | `surf_attack`, `stone_hit`, `boss_weakened`, `wolf_howl`, `crow_fly`, `umbrella_open`, `net_catch`, `victory`, `ability_hunt`, `ability_bombardment`, `ability_big_wave`, `ability_red_dot`, `ability_whirl`, `ability_party`, `ability_mothership`, `vacuum_hum`, `poodle_dash`, `mop_push`, `parcel_drop`, `loud_car_beat`, `tractor_engine`, `bear_eat`, `bear_drops_pot`, `coat_open`, `pigeon_coo`, `duck_quack`, `vole_dig`, `vole_surface`, `egg_laid`, `enemy_new`, `upgrade_ready`, `record` |
