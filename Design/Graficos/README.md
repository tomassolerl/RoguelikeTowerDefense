# Paquete de gráficos: escenarios e interfaz

Diseño aprobado por Tomás el 30/12/2026. Los gatos, los enemigos y sus proyectiles no cambian. Todos los dibujos son de este proyecto, sin recursos de terceros, salvo las tipografías, que tienen licencia libre.

Esta carpeta está fuera de `Assets/`, así que Unity no la importa hasta que se copien las piezas. El encargo para integrarla está en [PROMPT.md](PROMPT.md).

| Carpeta | Contenido |
|---|---|
| `Unity/` | Piezas en PNG con su `.meta` (escala, pivote y bordes ya puestos) y `scenery.json` |
| `Referencias/` | Capturas de las 7 pantallas (`fase-*`, `menu-principal`, `mejoras`, `pausa`) a 1920 × 1080 |
| `Referencias/piezas-*.png` | Las 4 fases montadas solo con las piezas de `Unity/`, siguiendo las reglas de abajo |
| `Referencias/Maquetas/` | Las pantallas en HTML: ahí están las medidas, colores y tamaños de letra exactos |
| `Referencias/reglas-de-montaje.cs.txt` | El código que montó `piezas-*.png`. Sirve de ejemplo; no es código de Unity |
| `Fuentes/` | Cada pieza en SVG, para retocarla o exportarla a otro tamaño |

## Dónde va cada pieza

| Origen | Destino en `Assets/KingOfTheStreet/Resources/` |
|---|---|
| `Unity/Scenery`, `Unity/Interface` y sus `.meta` | `Sprites/Scenery`, `Sprites/Interface` |
| `Unity/Props/armchair`, `plant`, `container` y `tree` | `Sprites/`, sobre los actuales. **Conserva sus `.meta`**: por eso no vienen aquí |
| `Unity/Props/tree_autumn.png` y su `.meta` | `Sprites/` |
| `Unity/scenery.json` y su `.meta` | `Data/` |

## Encuadre

La propuesta usa 64 unidades de Canvas por casilla. Con la cuadrícula de 20 × 12, sale con estos valores en la escena: `Hud.topHeight` 96, `Hud.shopHeight` 216 y `BoardCamera.margin` 0. Entonces se ven unas 5 casillas a cada lado de la cuadrícula, que es donde van los adornos. En pantallas más anchas se ve más: el suelo y la franja superior tienen que cubrir al menos 48 casillas de ancho.

El comedero se dibuja en la última casilla de dentro (`Route.Goal`), porque la tienda lo tapa si el camino sale por abajo. La meta está en el mismo sitio.

## Escenarios

Las coordenadas son las de `PhaseMap`: casillas enteras en el centro de cada casilla, con la `y` hacia arriba. Los sprites ya tienen la escala correcta con `localScale` 1, salvo donde se dice otra cosa. De abajo arriba:

1. **Suelo.** `ground_<fase>` en modo Tiled. Mide 8 × 8 casillas y no tiene costuras.
2. **Detalles.** Los de `details`, en `scenery.json`: `count` intentos en un área de 30 × 17 casillas, descartando los que caen a menos de `margin` casillas del camino o del agua. Las hojas giran al azar. En la Casa van dos `window_light` fijas, en (3,4; 9,5) y (12,4; 9,5).
3. **Agua.** `water_shape` en modo Sliced, una vez por cada rectángulo máximo de casillas de agua y por cada una de las 5 capas. Dibuja **una capa entera** antes de pasar a la siguiente. Así cualquier unión de río y lago queda limpia. Un río que cruza la cuadrícula de lado a lado se alarga 8 casillas por cada extremo.

   | Capa (`scenery.json`) | Crece por cada lado, en casillas | Baja |
   |---|---|---|
   | `waterEdge` | 0,141 | 0,047 |
   | `waterShore` | 0,094 | 0 |
   | `waterDeep` | −0,047 | 0 |
   | `waterMid` | −0,047 | 0,109 |
   | `waterHighlight` | −0,234 | 0,125 |

   Encima, `water_wave` en la mitad de las casillas y algún `lily` o `lily_flower`, nunca bajo el camino.
4. **Camino.** Una pieza por casilla, según los lados por los que sigue: `road_<fase>_h`, `_v`, `_ne`, `_nw`, `_se`, `_sw` (n arriba, e derecha). `_ne` une arriba y derecha. No hay que girarlas: la sombra ya cae hacia abajo en todas. El camino sigue recto fuera de la cuadrícula hasta el borde de la pantalla.
5. **Bordes del camino.** `roadsideSprite` a 0,46 casillas del centro, con probabilidad `roadsideChance`, en tramos rectos y lejos del agua.
6. **Puentes.** `bridge_h` o `bridge_v` sobre cada casilla de camino con agua.
7. **Pasos de cebra.** Solo en la Calle: uno o dos `crossing_h` o `crossing_v`, con al menos dos casillas rectas a cada lado.
8. **Sombra exterior.** Un cuadrado grande con el color `tint` y opacidad `tintAlpha`, visible solo fuera de `board_mask` (`SpriteMask`, 20 × 12 casillas, centrada en la cuadrícula). Marca dónde se puede colocar.
9. **Franja superior.** `top_<fase>` en modo Tiled, solo a lo ancho. Su pivote va en el borde superior de la cuadrícula, `y` = 11,5.
10. **Adornos.** `surroundings`, con posición y escala. Si alguno pisa el camino o el agua que salen de la cuadrícula, no se dibuja.
11. **Atardecer.** Solo en el Campo: `sunset` a pantalla completa, sin bloquear clics.

**Campo de noche**, el mapa del modo infinito. Añadido en la 0.5.0. Son las piezas del Campo pasadas a azul, con el sufijo `_night`, y `moonlight` en lugar de `sunset`. Los gatos y los enemigos no se oscurecen, para que se vean bien. Las luciérnagas son `firefly`, y la ventana del granero está encendida. En `scenery.json` es `night`.

Obstáculos, gatos y enemigos van por encima, como ahora. Los obstáculos se ven en su tamaño con la escala 1,15 que ya tienen sus prefabs.

`tree_autumn` es solo otro dibujo del árbol del Campo. No lo añadas a `scenery.props` de `balance.json`: cambiaría los mapas y obligaría a subir `run.generation`.

El azar de los adornos y detalles es solo visual: usa una secuencia propia que salga del número del mapa, sin tocar las de mapas y oleadas. La misma seed debe verse igual.

## Interfaz

Los sprites de `Interface` tienen los bordes puestos: úsalos en modo Sliced con `Pixels Per Unit Multiplier` 1. Las sombras van dentro del sprite.

| Sprite | Uso |
|---|---|
| `card` | Paneles, tarjetas, indicadores, diálogos |
| `card_locked` | Mejora que todavía no se puede canjear |
| `tab` | Pestaña «Tienda», pegada al borde del panel |
| `paper` | Recuadro interior. Es blanco para teñirlo: `#FFF3D6` normal, `#D8CBB8` no disponible, y el color de cada gato en su retrato |
| `message` | Avisos en el centro de la barra superior |
| `button_red` | Acción principal: Jugar, Continuar, Siguiente fase. Solo uno por pantalla |
| `button_green` | Mejorar, canjear y comprar |
| `button_blue` | Velocidad y copiar la seed |
| `button_kraft` | El resto |
| `button_grey` | Desactivado |
| `button_yellow` | Solo botones de desarrollo, que no salen en la versión final |
| `selection` | Marco amarillo de lo elegido, 6 unidades por fuera |
| `bar_frame`, `bar_fill` | Barra de progreso. El relleno es blanco: tíñelo de `#E8A21C` |
| `dot` | Oleadas, 10 en fila. Verde `#2E7D46` superada, amarillo `#F7C53F` en curso, `#FFF3D6` pendiente y rojo `#C93A2E` el jefe, que es más grande |
| `fish_pattern` | Fondo de Mejoras y de Colección, en modo Tiled |
| `cat_silhouette`, `Icons/lock` | Gatos por desbloquear, en Colección. Añadidos en la 0.5.0 |
| `menu_background`, `crown` | Menú principal. Los gatos, los enemigos y el comedero son los sprites del juego |
| `Abilities/` | El icono de cada habilidad activa, en la pestaña «Habilidades». Añadidos en la 1.2.1; los dibuja `Fuentes/Interface/Abilities/abilities.js` |
| `Icons/` | Moneda, pausa, velocidades y datos de la tropa. `experience` y `coin` acompañan también al coste de cada mejora |

Color de cada gato: básico `#8FC7E8`, lanza piedras `#F5B277`, enfermo `#C9A6DC`, flotador `#6CC4E8`. Texto oscuro `#2B1D1B`; sobre rojo, verde, azul y gris, blanco.

El panel de la tropa mide 296 de ancho y empieza en x = 1608, para no tapar la cuadrícula.

**Tipografías:** Lilita One en títulos y botones y Nunito ExtraBold en el resto. Tomás las aceptó el 30/12/2026. Están en `Assets/KingOfTheStreet/Fonts`, y su licencia, anotada en el README del proyecto.

## Comprobado y sin comprobar

- Comprobado: las piezas montan sin costuras un mapa real de cada fase, y los paneles se estiran sin deformarse. Se hizo en un navegador.
- Sin comprobar: nada se ha abierto en Unity. Los `.meta` son copias del de `tree.png` con otros valores.
- Las maquetas se hicieron con los datos anteriores al cambio del jefe, del 30/12/2026. Si una cifra o un texto no coincide con el juego, manda el juego.
