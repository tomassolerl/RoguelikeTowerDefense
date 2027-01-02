# King of the Street

Tower defense con elementos roguelike: gatos que defienden su comida de ratones y pájaros. Proyecto de Unity 6.7 LTS en 2D.

## Resumen del desarrollo

El juego parte del documento de diseño (GDD) de Tomás y se empezó desde cero el 29/12/2026. Hoy se puede jugar una partida completa: 4 fases de 10 oleadas, con un jefe al final de cada una, 10 tipos de gato con mejoras, progreso que se conserva entre partidas, mapas distintos cada vez y un modo infinito para quien gana.

**Situación a 02/01/2027:** la 1.4, con los [eventos](#14-eventos-con-aspectos), está terminada. Tomás la probó, la dio por buena y autorizó publicarla en itch.io: [King of the Street](https://tsolerdeveloper.itch.io/king-of-the-street). Se juega en el navegador o se descarga para Windows.

| Versión | Qué aportó | Pull requests | Pruebas de las reglas | Estado |
|---|---|---|---|---|
| [Preparación](#preparación-reglas-del-proyecto) | Líneas rojas e información del proyecto | [1](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/1) | — | En `main`, 29/12/2026 |
| [0.1.0](#010-base-jugable) | Partida completa con 2 gatos, 3 enemigos y 4 mapas fijos | [2](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/2) y [3](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/3) | 23 | En `main`, 29/12/2026 |
| [0.2.0](#020-clases-de-gatos-y-entorno) | Gato enfermo y flotador, agua, obstáculos y dificultad progresiva | [4](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/4) | 33 | En `main`, 29/12/2026 |
| [0.3.0](#030-mejoras-e-interfaces) | Mejoras por ramas, experiencia guardada, menús y escena editable | [5](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/5) y [6](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/6) | 58 | En `main`, 29/12/2026 |
| [0.4.0](#040-mapas-al-azar-seed-y-equilibrio) | Mapas al azar, seed, equilibrio, escenarios e interfaz nuevos | [7](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/7), [8](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/8) y [9](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/9) | 78 | En `main`, 30/12/2026 |
| [0.4.1](#041-gatos-que-se-distraen-y-obstáculos-que-se-mueven) | Gatos que se distraen y obstáculos que se mueven | [10](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/10) | 85 | En `main`, 30/12/2026 |
| [0.5.0](#050-modo-infinito-colección-y-costes-por-rama) | Modo infinito, colección de gatos y costes por rama | [12](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/12), [13](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/13), [14](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/14) y [15](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/15) | 101 | En `main`, 30/12/2026 |
| [0.6.0](#060-tres-gatos-nuevos-tienda-y-desbloqueo) | Gatos Bolos, Músico y Puntero Láser, tienda nueva y desbloqueo de gatos | [16](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/16), [17](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/17), [18](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/18) y [19](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/19) | 118 | En `main`, 30/12/2026 |
| [0.6.5](#065-gatos-que-se-mueven-y-ramas-del-flotador) | Gatos Cometa, Surfista y OVNI, y ramas B y C del flotador | [20](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/20), [21](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/21), [23](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/23), [24](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/24) y [26](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/26) | 134 | En `main`, 30/12/2026 |
| [0.7.0](#070-estadísticas) | Pantalla de estadísticas | [27](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/27) | 139 | En `main`, 30/12/2026 |
| [0.7.1](#071-jefes-de-la-casa) | Los 4 jefes de la Casa | [29](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/29) | 152 | En `main`, 30/12/2026 |
| [0.7.2](#072-jefes-de-la-calle) | Los 4 jefes de la Calle | [31](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/31) | 165 | En `main`, 30/12/2026 |
| [0.7.3](#073-jefes-del-parque) | Los 4 jefes del Parque | [32](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/32) | 179 | En `main`, 30/12/2026 |
| [0.7.4](#074-jefes-del-campo) | Los 4 jefes del Campo | [33](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/33) | 193 | En `main`, 30/12/2026 |
| [0.7.5](#075-enemigos-comunes-nuevos) | 6 enemigos comunes nuevos, aparición por fases y «Por descubrir» en las estadísticas | [36](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/36) | 213 | En `main`, 30/12/2026 |
| [0.8.0](#080-música-y-sonido) | Música por capas, 23 efectos y dos volúmenes | [37](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/37) | 219 | En `main`, 31/12/2026 |
| [0.8.1](#081-más-sonidos) | 55 sonidos: habilidades, jefes, enemigos, interfaz y ambiente | [38](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/38) | 231 | En `main`, 31/12/2026 |
| [0.8.5](#085-animaciones) | Gatos, enemigos y jefes que se mueven, gato dormido, gato distraído y candado que se rompe | [39](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/39) | 238 | En `main`, 31/12/2026 |
| [0.8.6](#086-escenas-de-la-historia) | 6 escenas que cuentan la historia, con sus sonidos | [40](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/40) | 251 | En `main`, 31/12/2026 |
| [0.9.0](#090-tutorial) | Tutorial jugable y una frase sobre cada gato en la tienda | [41](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/41) | 258 | En `main`, 31/12/2026 |
| [1.0](#10-equilibrio-idiomas-y-publicación) | Equilibrio revisado, inicio de fase en pausa, chino y japonés, seeds de 8 caracteres y publicación en itch.io | [42](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/42), [43](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/43), [44](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/44), [45](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/45), [46](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/46), [47](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/47) y [48](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/48) | 274 | En `main`, 31/12/2026 |
| [1.1](#11-versión-web-para-pc-y-móvil) | Versión web para PC y móvil, controles con el dedo, y código para guardar y pasar la partida | [50](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/50) | 285 | En `main`, 01/01/2027 |
| [1.2](#12-la-partida-en-el-servidor) | La partida se guarda en un servidor y se carga en la web y en Windows con un nombre y una etiqueta | [51](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/51) | 290 | En `main` y publicada, 01/01/2027 |
| [1.2.1](#121-pestaña-de-habilidades) | Pestaña para usar las habilidades sin pulsar antes el gato, y número de versión en el menú | [52](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/52) | 292 | En `main` y publicada, 01/01/2027 |
| [1.3](#13-ranking-global) | Ranking global, filtro de insultos y página para quitar jugadores | [53](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/53) y [54](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/54) | 300 | Publicada, 02/01/2027 |
| [1.4](#14-eventos-con-aspectos) | Eventos de 7 días, con un aspecto de gato para los 5 primeros | [56](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/56) | 308 | Terminada y autorizada su publicación, 02/01/2027 |

### Qué tiene el juego hoy

- **Partida:** Casa, Calle, Parque y Campo. Cada fase empieza en pausa, para prepararse. Se pierde con 100 presas escapadas o si el jefe llega a la comida.
- **Gatos:** básico, lanza piedras, enfermo y flotador desde el principio. Bolos, Músico, Puntero Láser, Cometa, Surfista y OVNI se encuentran jugando. Cada uno admite hasta 5 mejoras y tiene 3 ramas; de cada tipo, solo un gato por rama puede tener la quinta.
- **Enemigos:** ratón y pájaro desde la Casa; ratones con gabardina y palomas desde la Calle; hámster en su bola y pato desde el Parque; topillo y gallina en el Campo. Todos tienen variantes resistentes y rápidas, y los pájaros, también una que vuela alto.
- **Jefes:** en la Casa sale uno al azar entre el robot aspirador, el caniche, la fregona y el coche teledirigido, cada uno con su efecto. En la Calle, entre el camión de la basura, el repartidor, el coche con música y el peatón con paraguas. En el Parque, entre el cuervo, el niño, el bulldog y el señor de la perrera. En el Campo, entre el lobo, el espantapájaros, el tractor y el oso goloso.
- **Progreso:** cada tipo de gato gana experiencia, que se gasta en abrir mejoras para siempre. La colección reúne los gatos y sus ramas.
- **Modo infinito:** al ganar la fase 4 se puede seguir en el Campo de noche, con oleadas sin fin y un récord.
- **Estadísticas:** partidas, fases superadas, gatos colocados, mejoras compradas, y enemigos y jefes debilitados a lo largo de todas las partidas. Lo que falta por descubrir sale con silueta y candado.
- **Mapas:** el camino, el agua y los obstáculos cambian en cada partida, dentro de la dificultad de cada fase. Una seed, que es un código de 8 caracteres, permite repetirlos.
- **Imprevistos:** de vez en cuando un gato se duerme hasta que el jugador lo mueve, el coche teledirigido distrae a otros, y en las oleadas 3 y 7 de cada fase se puede mover un obstáculo.
- **Historia:** 6 escenas en viñetas, al empezar, en los cambios de fase y tras ganar, cuentan el viaje de los gatos de la casa al campo.
- **Tutorial:** la primera vez, el Gato básico enseña a jugar en una partida corta y fácil. Se puede saltar y repetir desde el menú.
- **Animaciones:** gatos, enemigos y jefes se mueven según lo que hacen: andan, vuelan, atacan, respiran, se duermen o se distraen.
- **Sonido:** una música por fase, que crece con la oleada y con el jefe, un ambiente para cada zona y efectos para los gatos, las habilidades, los enemigos, los jefes y los botones. La música y los efectos tienen cada uno su volumen en Ajustes.
- **Plataformas:** Windows y navegador, en PC y en móvil. En el móvil se juega en horizontal y con el dedo.
- **Partida en el servidor:** con un nombre y su etiqueta, el progreso se carga en cualquier dispositivo, en la web o en Windows. Es opcional, y sin conexión se juega igual.
- **Código de la partida:** todo el progreso cabe en un texto que se copia y se carga desde Ajustes, para no perderlo o seguir en otro dispositivo.
- **Eventos:** durante 7 días, todos juegan la misma partida con los mismos gatos. Los 5 primeros ganan un aspecto para un gato, que se pone desde la Colección. Todavía sin publicar.
- **Idiomas:** inglés, español de España, chino simplificado y japonés. Empieza en el idioma del dispositivo. Se cambia sin reiniciar.

### Qué ha cambiado respecto al GDD

| Punto | GDD | Juego |
|---|---|---|
| Golpe del gato básico | A todos los que estén a su alcance | Al más adelantado y a los que tiene muy cerca, hasta 3 |
| Mejora 3B del básico | Golpea a 2 enemigos | Golpea a 4 |
| Mejora 3C del enfermo | Alcance largo | Alcance muy largo |
| Mejora 3A del flotador | «1 por segundo» | El límite se aplica al empujón; además, ataca cada 0,30 s |
| Experiencia por rama | De 11⁵ a 14⁵ puntos | La que pida entre 30 y 50 partidas |
| Jefe que llega a la meta | — | Se pierde la partida al momento |
| Daño de Caza y Bombardeo | 15 y 10 | 100 y 150, provisionales |
| Presas escapadas en el modo infinito | — | Cada enemigo que llega suma 5 |
| Gatos que alcanzan a los pájaros altos | — | Lanza piedras, Puntero Láser, Cometa, OVNI y el flotador con su rama B |
| Gatos con la mejora 5 | — | Uno por rama de cada tipo, a la vez |
| Idiomas | Inglés y español de España | También chino simplificado y japonés |
| Desniveles del mapa | Sí | Fuera, de momento |
| Cazador como jefe del Campo | De ejemplo | Fuera, por PEGI 7 |

Las reglas y decisiones vigentes están en [CLAUDE.md](CLAUDE.md). Este documento cuenta cómo se llegó hasta ellas.

### Índice

- **Historia:** [preparación](#preparación-reglas-del-proyecto), [0.1.0](#010-base-jugable), [0.2.0](#020-clases-de-gatos-y-entorno), [0.3.0](#030-mejoras-e-interfaces), [0.4.0](#040-mapas-al-azar-seed-y-equilibrio), [0.4.1](#041-gatos-que-se-distraen-y-obstáculos-que-se-mueven), [0.5.0](#050-modo-infinito-colección-y-costes-por-rama), [0.6.0](#060-tres-gatos-nuevos-tienda-y-desbloqueo), [0.6.5](#065-gatos-que-se-mueven-y-ramas-del-flotador), [0.7.0](#070-estadísticas), [0.7.1](#071-jefes-de-la-casa), [0.7.2](#072-jefes-de-la-calle), [0.7.3](#073-jefes-del-parque), [0.7.4](#074-jefes-del-campo), [0.7.5](#075-enemigos-comunes-nuevos), [0.8.0](#080-música-y-sonido), [0.8.1](#081-más-sonidos), [0.8.5](#085-animaciones), [0.8.6](#086-escenas-de-la-historia), [0.9.0](#090-tutorial), [1.0](#10-equilibrio-idiomas-y-publicación), [1.1](#11-versión-web-para-pc-y-móvil), [1.2](#12-la-partida-en-el-servidor), [1.2.1](#121-pestaña-de-habilidades), [1.3](#13-ranking-global), [1.4](#14-eventos-con-aspectos) y [lo que viene](#lo-que-viene)
- **Uso:** [jugar en el editor](#jugar-en-el-editor), [estructura](#estructura), [editar la escena y los prefabs](#editar-la-escena-y-los-prefabs), [compilar la versión web](#compilar-la-versión-web), [el servidor de las partidas](#el-servidor-de-las-partidas) y [progreso guardado](#progreso-guardado)
- **Ajustes:** [tropas y mapas](#ajustar-las-tropas-y-los-mapas), [escenarios](#ajustar-los-escenarios), [mejoras](#ajustar-las-mejoras), [oleadas](#ajustar-las-oleadas), [escenas de la historia](#ajustar-las-escenas-de-la-historia), [tutorial](#ajustar-el-tutorial) y [sonido](#ajustar-el-sonido)
- **Otros:** [licencias](#licencias) y [probar las reglas sin Unity](#probar-las-reglas-sin-unity)

## Historia de las versiones

Cada apartado describe la versión **tal como se cerró**. Si algo cambió después, se indica en la versión que lo cambió. Los resultados de equilibrio salen de partidas simuladas, no de jugadores reales.

Las imágenes se montaron fuera de Unity con los dibujos del juego: no son capturas del editor.

### Preparación: reglas del proyecto

[PR 1](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/1), 29/12/2026.

- `CLAUDE.md` recoge el GDD y 16 líneas rojas, que son las normas que no se cruzan sin permiso de Tomás.
- Tomás eligió Unity 6.7 LTS y un juego en 2D.
- Tomás decidió que los enemigos no mueren: se debilitan, al estilo de Pokémon.
- Los textos se piden por un código, como `menu.jugar`, y hay un archivo por idioma. Fue idea de Tomás, en lugar de usar el paquete de traducción de Unity.

### 0.1.0: base jugable

[PR 2](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/2) y [PR 3](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/3), 29/12/2026.

**Primera parte: el juego funciona (PR 2)**

- Los enemigos recorren el mapa, los gatos los debilitan y la partida avanza por 4 fases de 10 oleadas.
- **Gatos:** básico y lanza piedras, sin mejoras.
- **Enemigos:** ratón, pájaro desde la fase 3 y robot aspirador como jefe.
- **Mapas:** 4 fijos, uno por fase, en una cuadrícula de 20 × 12.
- **Interfaz:** menú principal, marcadores, tienda, pausa y pantallas de fin, en español e inglés.
- **Al cambiar de fase** se devuelve lo gastado en gatos, y se conservan el dinero y las presas escapadas.

**Segunda parte: combate y oleadas (PR 3)**

- **Oleadas al azar:** los enemigos salen en grupos con cuatro patrones: goteo, columna, horda y parejas. Un límite de puntos evita que la suerte haga una oleada mucho más fácil o difícil.
- **Variantes:** suponen el 15 % de los enemigos en la primera oleada y hasta el 60 % en la última.

  | Variante | Vida | Velocidad | Aspecto |
  |---|---|---|---|
  | Resistente | × 2 | × 0,65 | Más grande, con un cazo de casco |
  | Rápida | × 0,5 | × 1,6 | Más pequeña, con una cinta roja |

- **Gato básico:** deja de golpear a todos. Ataca al más adelantado y a los que tiene muy cerca, hasta 3.
- **Botones de desarrollo:** ir a la oleada 10, saltar de fase y sumar 10000 Felipesos.

![Ratón y pájaro en sus versiones normal, resistente y rápida](Design/Historia/0.1.0-variantes-de-enemigos.jpg)

**Por qué hizo falta la segunda parte.** Con los primeros valores, 4 gatos ganaban la partida entera en las simulaciones, porque el básico golpeaba a todos a la vez y añadir enemigos apenas subía la dificultad.

| Valor | PR 2 | PR 3 |
|---|---|---|
| Dinero inicial | 150 | 300 |
| Precio del gato básico | 50 | 150 |
| Precio del lanza piedras | 80 | 60 |
| Vida del ratón y el pájaro | 30 siempre | De 12 a 426, según la oleada |
| Vida del robot aspirador | 600 siempre | De 1178 en la fase 1 a 8525 en la 4 |

**Comprobado:** 23 pruebas de las reglas. Tomás jugó la primera parte en el editor y la dio por buena como primera versión.

### 0.2.0: clases de gatos y entorno

[PR 4](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/4), 29/12/2026.

- **Gato enfermo:** no hace daño. Ralentiza un 50 % durante 3 segundos y deja una mancha que afecta a los 4 enemigos siguientes. Cuesta 80.
- **Gato flotador:** solo se coloca en el agua y golpea al enemigo más cercano. Cuesta 80.
- **Obstáculos:** contenedores en la Calle y árboles en el Campo. Ocupan su casilla y tapan la visión. El camino que un gato no ve se pinta de rojo.
- **Agua:** lagos en el Parque, y un lago y un río en el Campo, con el camino por encima.
- **Pájaros que vuelan alto:** solo los alcanzan el lanza piedras y el enfermo.
- **Dificultad progresiva:** lo que gana cada variante crece hasta un 40 % en la última oleada.

![Mapas de la Calle, el Parque y el Campo en la 0.2.0](Design/Historia/0.2.0-mapas.jpg)

**Equilibrio.** Con los pájaros altos y los obstáculos, ninguna forma de jugar simulada ganaba. Por eso la vida de los enemigos de las fases 3 y 4 bajó poco a poco, hasta un 25 % en la última oleada.

| 20 partidas simuladas de cada forma | Ganadas |
|---|---|
| Los cuatro gatos, en las mejores casillas | 20 |
| Los cuatro gatos, colocados con descuido | 17 |
| Básico y lanza piedras, con descuido | 11 |
| Solo lanza piedras | 0 |

**Comprobado:** 33 pruebas de las reglas. Tomás probó en el editor lo que pedía el pull request y lo dio por bueno.

### 0.3.0: mejoras e interfaces

[PR 5](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/5) y [PR 6](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/6), 29/12/2026.

**Mejoras de los gatos (PR 5)**

- Cada gato admite 5 mejoras. Las dos primeras son comunes y en la tercera se elige una rama, que cierra las otras dos para ese gato.
- Cada mejora tiene su dibujo.
- Tres habilidades activas, al final de la rama C: **Caza** (básico), **Bombardeo** (lanza piedras) y **Bilis** (enfermo).
- Las ramas B y C del flotador salen como «Próximamente», hasta que Tomás las diseñe.
- Los gatos se pueden vender por el 70 % de lo gastado.

![Dibujos de las mejoras de los cuatro gatos](Design/Historia/0.3.0-dibujos-de-mejoras.jpg)

**Experiencia y progreso (PR 5)**

- Cada ataque suma experiencia a su tipo de gato, más cuantas más mejoras tiene el que ataca.
- Cada gato en el mapa reduce lo que ganan todos, para que mejorar compense más que repetir gatos.
- La experiencia se gasta: cada canje abre una sola mejora, para siempre. Completar una rama pide entre 30 y 50 partidas.
- El progreso se guarda en `progress.json`, con copia de seguridad y conversión de los archivos anteriores.

**Pantallas (PR 5):** inicio, carga, menú, ajustes de idioma y pantalla completa, mejoras y panel del gato elegido. Teclas nuevas: U para las mejoras y D para vender.

![Pantallas de la 0.3.0 durante su desarrollo](Design/Historia/0.3.0-pantallas.jpg)

*La imagen es de mitad del desarrollo: los costes de experiencia y el daño de Caza cambiaron antes de cerrar la versión.*

**Escena de Unity (PR 6).** El juego se creaba entero por código al arrancar. Tomás pidió pasarlo a la estructura habitual de Unity: `Main.unity` tiene la cámara, el tablero y las pantallas, y los gatos, enemigos y tarjetas son prefabs. Así, los tamaños, colores y dibujos se cambian en el Inspector.

**Cambios durante el desarrollo**

- La experiencia empezó abriendo mejoras al acumularse y pasó a gastarse en canjes.
- Los costes de experiencia del GDD se sustituyeron por el objetivo de 30 a 50 partidas por rama.
- Se añadieron cuatro botones de prueba: desbloquear mejoras, sumar 1000 o 500.000 de experiencia y reiniciarla.

**Comprobado:** 58 pruebas de las reglas y una partida automática en el editor de Unity, sin errores del juego. Tomás probó los dos pull requests y los dio por listos.

### 0.4.0: mapas al azar, seed y equilibrio

[PR 7](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/7), [PR 8](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/8) y [PR 9](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/9), 30/12/2026.

**Mapas al azar (PR 7)**

- El camino, el agua y los obstáculos cambian en cada partida. El camino no se cruza ni se toca consigo mismo.
- Cada mapa tiene una dificultad, que sale de la longitud del camino, la parte que tapan los obstáculos y las vueltas que da. Si se sale del rango de su fase, se genera otro. La fórmula está en [Dificultad de un mapa](#dificultad-de-un-mapa).
- La Casa estrena obstáculos, un sillón y una planta, y el Parque, árboles.

| Fase | Dificultad | Longitud del camino, en casillas | Obstáculos |
|---|---|---|---|
| Casa | 28 a 36 | 44 a 56 | 2 a 4 |
| Calle | 37 a 45 | 38 a 52 | 8 a 14 |
| Parque | 46 a 54 | 32 a 46 | 4 a 7 |
| Campo | 55 a 63 | 26 a 42 | 8 a 14 |

![Ejemplos de mapas al azar de las cuatro fases, con su dificultad](Design/Historia/0.4.0-mapas-al-azar.jpg)

*Los mapas de la imagen son anteriores a los árboles del Parque y a los escenarios nuevos.*

**Seed (PR 7)**

- Cada partida tiene una seed, que se ve y se copia en la pausa y al terminar.
- «Jugar con una seed» repite los mapas y los enemigos de las 4 fases. Es una práctica: los gatos no ganan experiencia.
- La seed lleva su versión delante. Las de la 0.4.0 empiezan por `5-`.

**Equilibrio (PR 7)**

- Cada fase pide un nivel de mejora: 2 en la Casa, 3 en la Calle, 4 en el Parque y varios gatos al máximo en el Campo.
- Los enemigos tienen más vida, y los gatos con el nivel que pide la fase les hacen más daño.
- Si el jefe llega a la comida, se pierde la partida. Para que se le pueda parar, su vida base baja de 240 a 65.
- Las mejoras altas cuestan más Felipesos, y las oleadas 5 a 9 del Campo dan entre 1900 y 2400.

| Precio en Felipesos | Mejora 3 | Mejora 4 | Mejora 5 |
|---|---|---|---|
| Básico | 180 | 420 | 3600 (3960 en la rama A) |
| Lanza piedras | 150 | 350 | 3000 |
| Enfermo y flotador | 140 | 320 | 2700 |

| Gestión del dinero, 300 partidas simuladas por caso | Gana sin fijarse al colocar | Gana colocando bien |
|---|---|---|
| Planifica y ahorra | 29 % | 74 % |
| Llena el mapa antes de ahorrar | 13 % | 38 % |
| Vende y recompra a menudo | 7 % | 41 % |
| Nunca ahorra | 13 % | 30 % |
| Compra un gato al máximo al entrar en el Campo | 3 % | 9 % |

Sin ningún gato al máximo no se gana. Empezando de cero, la primera victoria llega entre las partidas 39 y 49.

**Escenarios (PR 8).** Las 4 fases se dibujan por capas: suelo, detalles, agua, camino con curvas, puentes, adornos y, en el Campo, atardecer. La decoración está en `scenery.json` y no cambia las reglas.

![Las cuatro fases con los escenarios nuevos](Design/Historia/0.4.0-escenarios.jpg)

**Interfaz (PR 9).** Partida, tienda, panel del gato, menús y mejoras estrenan aspecto, con las tipografías Lilita One y Nunito. La oleada se ve también con 10 puntos, y las mejoras se canjean o compran con un botón verde.

![Pantallas con la interfaz nueva](Design/Historia/0.4.0-interfaz.jpg)

*El fondo gris es el lugar del mapa. Los textos y las cifras son de muestra.*

**Cambios durante el desarrollo**

- **El escudo oculto se quitó.** Para premiar las mejoras, los enemigos llevaban un escudo que absorbía los golpes. Al probarlo, Tomás notó ataques que no hacían nada y pidió que todo golpe quitara vida. Lo sustituyen la vida extra y el daño por nivel.
- **Las vueltas del camino se añadieron a la dificultad.** La fórmula inicial solo contaba la longitud y los obstáculos. Con las vueltas explica el 86 % de la dificultad simulada, en vez del 71 %.
- **La economía del Campo se rehízo** para que los gatos al máximo lleguen en las últimas oleadas y no antes.

**Comprobado:** 78 pruebas de las reglas, contando las de los gráficos, y compilación con las librerías de Unity 6000.7.1f1. Tomás probó la 0.4.0 y la dio por finalizada el 30/12/2026. Sus valores de equilibrio siguen siendo provisionales.

### 0.4.1: gatos que se distraen y obstáculos que se mueven

[PR 10](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/10), 30/12/2026. Tomás la añadió a la hoja de ruta al cerrar la 0.4.0.

**Gatos que se distraen**

- De vez en cuando, un gato se duerme y no ataca ni usa su habilidad hasta que el jugador lo arrastra a otra casilla libre. Moverlo es gratis.
- El primero de cada partida la pone en pausa y muestra un aviso que lo explica. Al recolocarlo, la partida sigue a la velocidad que tenía.
- Nunca pasa en la primera oleada de una fase.

| Fase | Oleadas con distracciones, provisional | Gatos a la vez, como mucho |
|---|---|---|
| Casa | 1 a 2 | 1 |
| Calle | 2 a 3 | 1 |
| Parque | 3 a 5 | 2 |
| Campo | 4 a 6 | 3 |

![Gatos dormidos, con un ovillo y tres zetas](Design/Historia/0.4.1-gatos-dormidos.jpg)

**Obstáculos que se mueven.** En las oleadas 3 y 7 de cada fase, la partida se para hasta que el jugador arrastra un obstáculo a una de las 8 casillas de alrededor o pulsa «Omitir». El aviso ocupa la zona de la tienda, y el botón de velocidad no reanuda la partida. Si ningún obstáculo tiene sitio, no hay aviso. El camino de los enemigos no cambia.

**Seeds.** Las nuevas empiezan por `6-`, y las de la 0.4.0 dejan de valer.

**Equilibrio.** Son 200 partidas simuladas de cada tipo, colocando bien los gatos.

| Forma de jugar | Ganadas |
|---|---|
| Sin distracciones, como en la 0.4.0 | 79 % |
| Mueve al gato en unos 3 segundos | 69 % |
| Tarda unos 15 segundos | 48 % |
| No lo mueve nunca | 2 % |

Colocando sin fijarse, se gana el 30 % con y sin distracciones. La primera victoria llega entre las partidas 42 y 47. Mover también los obstáculos apenas cambia los resultados.

**Cambios durante el desarrollo**

- El gato distraído jugaba con un ovillo y tenía una nube de pensamiento. Tomás pidió tres zetas encima, y el ovillo se quedó.
- Tras recolocar al gato, la partida iba a seguir en «Lento». Ahora recupera la velocidad que tenía.
- Los obstáculos se podían llevar a cualquier casilla libre, sin aviso. Tomás lo limitó a las de al lado y pidió la pausa.
- El aviso de los obstáculos era un diálogo con «Mover uno» y «Omitir». Pasó a la zona de la tienda, para dejar el mapa a la vista.

**Para desarrollar:** botón nuevo, «Dormir a un gato».

**Comprobado:** 85 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la probó en el editor y la dio por buena el 30/12/2026. El reparto de oleadas con distracciones sigue siendo provisional.

### 0.5.0: modo infinito, colección y costes por rama

[PR 12](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/12), [PR 13](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/13), [PR 14](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/14) y [PR 15](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/15), 30/12/2026.

**Colección (PR 12).** Sustituye al botón «Mejoras» del menú principal y del de pausa. Muestra una tarjeta por gato, y cada una abre sus ramas. Seis huecos con una silueta y un candado anuncian los gatos que faltan. En una partida, las ramas se siguen abriendo desde el propio gato.

![Colección, con 4 gatos y 6 huecos con candado](Design/Historia/0.5.0-coleccion.jpg)

**Coste en experiencia de cada rama (PR 12).** Las ramas más fuertes en las simulaciones cuestan más y las más flojas, menos. Las mejoras 1 y 2 y el flotador no cambian, y lo ya canjeado se conserva.

| Rama | Mejora 3 | Mejora 4 | Mejora 5 |
|---|---|---|---|
| Básico A | 7100 | 45.400 | 260.000 |
| Básico B | 6035 | 38.590 | 221.000 |
| Básico C | 7810 | 49.940 | 286.000 |
| Lanza piedras A | 6545 | 48.600 | 279.000 |
| Lanza piedras B | 7527 | 55.890 | 320.850 |
| Lanza piedras C | 5236 | 38.880 | 223.200 |
| Enfermo A | 1322 | 7475 | 55.200 |
| Enfermo B | 1150 | 6500 | 48.000 |
| Enfermo C | 978 | 5525 | 40.800 |

**Modo infinito (PR 14 y PR 15)**

- Al ganar la fase 4, el jugador puede seguir en el Campo de noche. Recupera lo gastado en gatos, conserva las presas escapadas y empieza en pausa.
- No hay tope de enemigos: cada oleada trae más y con más vida, y cada 5 hay un salto claro que se mantiene.
- Cada enemigo que llega a la comida suma 5 escapados en vez de 1. El límite sigue en 100.
- Sale un jefe cada 10 oleadas hasta la 50 y cada 5 desde ahí, al azar entre los de todas las fases. Hoy solo existe el robot aspirador.
- Los gatos se duermen a rachas, con descansos de 1 a 2 minutos. Pueden llegar a estar dormidos a la vez el 75 %.
- No da experiencia.
- El récord es la oleada en la que se pierde. Se ve en el menú principal y al perder. Las partidas con seed no cuentan, y salir sin perder tampoco lo guarda.

![Campo de noche](Design/Historia/0.5.0-campo-de-noche.jpg)

| Valor provisional | Modo infinito |
|---|---|
| Enemigos | 40 en la oleada 1 y 5 más en cada una; cada 5 oleadas, el total × 1,5 |
| Tiempo entre enemigos | 0,45 s al empezar; baja un 2 % por oleada y un 40 % en cada salto |
| Vida | Sube un 13 % por oleada |
| Felipesos por oleada | 2000 |

**Progreso guardado.** Pasa a la versión 3, que añade las victorias y el récord. Las versiones anteriores se convierten sin perder nada. Las victorias todavía no se muestran.

**Equilibrio.** Son 100 partidas simuladas de cada tipo, a velocidad lenta. Las tres primeras filas cuentan solo las que ganan la fase 4.

| Forma de jugar | Llegan | La mitad pierde antes de la oleada | Uno de cada diez pasa de la |
|---|---|---|---|
| Coloca bien | 65 | 19 | 23 |
| Coloca bien y tarda 15 segundos en mover a los dormidos | 47 | 16 | 21 |
| Coloca sin fijarse | 29 | 10 | 14 |
| Empieza con 11 gatos al máximo y no compra más | 100 | 17 | 20 |

Con estos valores, ninguna partida simulada pasó de la oleada 28, así que no se llega a la 50, desde la que los jefes salen cada 5. Tomás lo dejó así de momento, para revisarlo más adelante.

**Cambios durante el desarrollo**

- Tomás subió un 15 % la mejora 3 del enfermo y bajó un 15 % la del lanza piedras, en todas sus ramas.
- La primera versión del modo infinito era mucho más suave: 5 enemigos más por oleada, sin saltos, con un 5,5 % más de vida. Tomás jugó unas 16 oleadas con 11 gatos al máximo sin dificultad, y pidió los saltos y los 5 escapados por enemigo. En las simulaciones, la oleada en la que pierde la mitad bajó de la 42 a la 19.

**Para desarrollar (PR 13 y PR 15).** Todo lo que es solo de desarrollo se ve de amarillo chillón, a petición de Tomás. Botón nuevo, «Borrar récord».

**Comprobado:** 101 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás dio por buenas la colección y los botones amarillos, jugó unas 16 oleadas de la primera versión del modo infinito y pidió cerrar la 0.5.0 el 30/12/2026. Queda por comprobar en el editor si el juego va fluido en las oleadas altas: en las simulaciones llega a haber más de 900 enemigos a la vez.

### 0.6.0: tres gatos nuevos, tienda y desbloqueo

[PR 16](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/16), [PR 17](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/17), [PR 18](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/18) y [PR 19](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/19), 30/12/2026.

**Los gatos (PR 17 y PR 19).** Las cifras y las mejoras las propuso Claude y las aprobó Tomás. La tabla completa está en «Gatos nuevos», en [CLAUDE.md](CLAUDE.md).

| Gato | Se encuentra en | Precio | Qué hace | Habilidad |
|---|---|---|---|---|
| Bolos | Calle | 130 | Lanza una bola que rueda por el camino, en contra de los enemigos, y golpea a todos hasta frenarse. Solo se coloca pegado al camino | «Pleno»: una bola recorre todo el camino |
| Puntero Láser | Parque | 140 | Su daño sube mientras no cambia de objetivo | «Punto rojo»: el enemigo más adelantado retrocede |
| Músico | Parque | 120 | No ataca: los gatos a su alcance atacan más rápido | «Concierto»: despierta a todos y les da más ritmo un rato |

Cada mejora tiene su dibujo, hecho por Claude a partir de los diseños de Tomás:

![Aspecto de los tres gatos y de cada mejora](Design/Gatos/mejoras-0.6.0.png)

**Desbloqueo (PR 17).** Al entrar en una zona con gatos por encontrar hay 1 posibilidad entre 50 de que aparezca uno, y en la entrada 31 sale seguro. La cuenta es de cada zona y vuelve a empezar con cada gato. Con una seed introducida no se desbloquea nada ni suma la cuenta.

**Tienda, candados y aviso (PR 18)**

- La tienda ocupa todo el ancho y tiene sitio para 10 gatos.
- Seis candados anuncian los que faltan, en la tienda y en la colección. «Por desbloquear» son los que ya se pueden encontrar; «Próximamente», los que aún no están en el juego.
- El aviso «¡Nuevo gato!» pausa la partida y se cierra con un clic. El candado deja paso a la tarjeta, y el gato se puede comprar ya en esa partida.

![Aviso de gato nuevo y tienda después de cerrarlo](Design/Historia/0.6.0-tienda-y-aviso.jpg)

**Progreso guardado.** Pasa a la versión 4, que añade los gatos encontrados y las entradas en cada zona. Las versiones anteriores se convierten sin perder nada.

**Equilibrio.** Son 100 partidas simuladas de cada tipo, con todas las mejoras abiertas. En cada gato, el rango va de su peor rama a la mejor.

| Equipo | Gana colocando bien | Gana sin fijarse |
|---|---|---|
| Los cuatro gatos de antes | 68 % | 29 % |
| Con Bolos | 85 a 94 % | 30 a 38 % |
| Con Puntero Láser | 63 a 86 % | 35 a 59 % |
| Con Músico | 85 a 91 % | 26 a 44 % |
| Los siete a la vez | 61 % | 16 % |

Con los siete, el dinero se reparte demasiado. La primera rama de cada gato nuevo pide entre 36 y 50 partidas. Queda por revisar jugando que los gatos de antes tardan más en ganar experiencia si se usan más tipos: con Bolos, el básico pasa de unas 43 a unas 72 partidas.

**Cambios durante el desarrollo**

- El gato enfermo, su mancha y «Bilis» ya no alcanzan a los pájaros altos. De los gatos de antes, solo los alcanza el lanza piedras, por decisión de Tomás.
- Tomás pidió que la experiencia del Músico no tuviera picos. Gana la media de lo que ganan los gatos a los que ayuda, en lugar del 80, 50 o 15 % según cuántos fueran.

**Para desarrollar (PR 18).** Botones nuevos, «Encontrar un gato» y «Perder los gatos». Todos los amarillos pasan a la izquierda, porque la tienda los taparía.

**Comprobado:** 118 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la probó en el editor, la dio por buena y pidió cerrarla el 30/12/2026.

### 0.6.5: gatos que se mueven y ramas del flotador

[PR 20](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/20), [PR 21](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/21), [PR 23](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/23), [PR 24](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/24) y [PR 26](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/26), 30/12/2026.

**Los gatos (PR 20, 21 y 23).** Las cifras y las mejoras las propuso Claude y las aprobó Tomás. La tabla completa está en «Gatos nuevos», en [CLAUDE.md](CLAUDE.md).

| Gato | Se encuentra en | Precio | Qué hace | Habilidad |
|---|---|---|---|---|
| Cometa | Calle | 200 | Vuela en un circuito pequeño y rápido, y araña a los enemigos al pasar | «Torbellino»: vuela y ataca el triple de rápido un rato |
| Surfista | Parque | 110 | Recorre el agua y golpea a quien pasa por la orilla | «Fiesta en la playa»: todos se paran a bailar |
| OVNI | Campo | 320 | Levanta a varios enemigos, les hace daño y los suelta más atrás | «Nave nodriza»: levanta a todos |

- En su casilla queda una base, que es lo que se pulsa para mejorarlos o venderlos.
- En los voladores, el jugador elige el centro del circuito arrastrándolo dentro del alcance de la base. Es gratis y se puede hacer siempre.
- Cuando se duermen vuelven a su base, y se despiertan al arrastrarla a otra casilla.

**Flotador (PR 23).** Tiene ya sus ramas B, «Pistola de agua», y C, «Remojón», con la habilidad «Gran ola».

Cada mejora tiene su dibujo, hecho por Claude a partir de los diseños de Tomás:

![Aspecto de los tres gatos, de cada mejora y de las ramas nuevas del flotador](Design/Gatos/mejoras-0.6.5.png)

**Tras una prueba con otras personas (PR 24)**

- Los enemigos escapan justo al llegar al comedero. Antes, la meta estaba una casilla más allá: los gatos podían debilitar a ratones que ya parecían escapados, y no sumaban. Es la causa más probable de un fallo que vio un jugador, con unos 8 ratones y solo uno contado; esa partida no se pudo reproducir.
- El coste de cada mejora lleva una estrella si se paga con experiencia y una moneda si se paga con Felipesos.
- Una flecha señala por dónde salen los enemigos hasta que empieza la primera oleada de cada fase y del modo infinito.

![Iconos en el coste de las mejoras](Design/Historia/0.6.5-iconos-en-el-coste.jpg)

**Equilibrio.** Con Cometa, Surfista y OVNI juntos y bien colocados se gana el 96 % de las partidas simuladas, y el 19 % sin fijarse. Tomás lo dejó así de momento, porque desbloquearlos premia el esfuerzo. Al adelantar la meta una casilla, con los cuatro gatos de siempre se pasa del 67 al 64 % colocando bien y del 33 al 28 % sin fijarse. Estas dos cifras son de 100 partidas de cada tipo.

**Para desarrollar (PR 26).** Botón nuevo, «Reiniciar todo», que deja el progreso guardado como el de alguien que nunca ha jugado.

**Comprobado:** 134 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la probó en el editor y la dio por buena el 30/12/2026.

### 0.7.0: estadísticas

[PR 27](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/27), 30/12/2026.

**Añadido.** Un botón del menú principal, debajo de «Colección», abre una pantalla con cuatro apartados:

- **General:** partidas jugadas, veces que se ha superado cada fase y ronda más alta.
- **Gatos:** veces que se ha colocado cada uno. Al pulsarlo, veces que se ha comprado cada mejora. Los que faltan salen con silueta y candado.
- **Enemigos:** total de debilitados y cuántos de cada subtipo.
- **Jefes:** veces que se ha debilitado a cada uno.

![Los apartados General, Gatos y Enemigos, y las mejoras de un gato, con cifras inventadas](Design/Historia/0.7.0-estadisticas.jpg)

**Cómo cuenta**

- Una partida cuenta al empezar su primera oleada. Un gato vendido sigue contando, igual que sus mejoras.
- El modo infinito suma en todo. Una partida con una seed introducida no suma nada.
- La ronda más alta es la última que se ha empezado a jugar, aunque luego se salga al menú. Por eso puede ser mayor que el récord.

**Progreso guardado.** Pasa a la versión 5 y conserva todo lo anterior. De lo ya jugado solo se conocían las victorias y el récord: cada victoria cuenta como una partida y como las 4 fases superadas, y el récord, como ronda más alta. Lo demás empieza en 0.

**Cambios durante el desarrollo.** La 0.7.0 iba a traer también enemigos y jefes nuevos. Tomás los pasó a la 0.7.1.

**Comprobado:** 139 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la dio por buena el 30/12/2026.

### 0.7.1: jefes de la Casa

[PR 29](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/29), 30/12/2026.

**Añadido.** Tres jefes nuevos, que se suman al robot aspirador. En la última oleada de la Casa sale uno de los cuatro, según la seed:

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Robot aspirador | 65 | 0,65 | Ninguno más: es el más lento y el que tiene más vida |
| Caniche | 46 | 0,8 | Da 2 acelerones cortos, uno en cada mitad del camino |
| Fregona | 49 | 0,8 | Mueve de sitio, con un 25 % de probabilidad, a cada gato pegado al camino |
| Coche teledirigido | 48 | 0,8 | Duerme a la mitad de los gatos como mucho, de 1 en 1 o de 2 en 2 |

![Los cuatro jefes de la Casa y sus variantes con más vida y con más velocidad](Design/Jefes/variantes.png)

- **Aviso:** la primera vez que sale cada jefe, la partida se pausa y un aviso cuenta lo que hace.
- **Modo infinito:** los cuatro entran en el sorteo. Solo ahí pueden salir con más vida o con más velocidad.
- **Gatos dormidos:** en las 4 fases, un gato se duerme una vez por oleada como mucho. En el modo infinito pasan al menos 60 segundos desde que se despierta.
- **Desarrollo:** un botón amarillo, «Jefe», elige cuál sale.

**Progreso guardado.** Pasa a la versión 6, que añade los jefes ya vistos, y conserva todo lo anterior. Las seeds empiezan por `7-`; las anteriores ya no sirven.

**Cambios durante el desarrollo**

- La vida provisional de los tres jefes nuevos era 52. En el caso más ajustado de las simulaciones se superaba la Casa el 68 % de las veces con el caniche y el 97 % con el robot. Con las cifras actuales, el 85 % con el caniche y entre el 88 y el 97 % con los demás.
- La 0.7.1 iba a traer también los jefes de las otras fases y enemigos comunes nuevos. Los de la Calle pasan a la 0.7.2 y los demás quedan para más adelante.

**Comprobado:** 152 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la dio por buena el 30/12/2026. En las simulaciones, ninguna partida del modo infinito llegó a la oleada 20, así que las variantes de los jefes no se han medido.

### 0.7.2: jefes de la Calle

[PR 31](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/31), 30/12/2026.

**Añadido.** Cuatro jefes para la Calle, en lugar del robot aspirador. En su última oleada sale uno, según la seed:

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Camión de la basura | 60 | 0,65 | Cada 10 casillas suelta una bolsa con 2 o 3 ratones |
| Repartidor | 42 | 1 | Cada 6 casillas deja junto al camino un paquete, que tapa la visión 8 segundos |
| Coche con música | 45 | 0,8 | Los gatos a 2 casillas o menos atacan un 40 % más lento |
| Peatón con paraguas | 56 | 0,85 | Abre 3 veces el paraguas: rebotan la mitad de los ataques y va un 30 % más lento |

![Los cuatro jefes de la Calle y sus variantes con más vida y con más velocidad](Design/Jefes/variantes-calle.png)

- **Gatos que responden mejor:** el Músico anula el coche en los gatos a los que ayuda, y el Puntero Láser atraviesa siempre el paraguas, igual que las habilidades activas.
- **Modo infinito:** los cuatro entran en el sorteo, con sus variantes.
- **Progreso guardado:** no cambia de formato. Las seeds empiezan por `8-`; las anteriores ya no sirven.

**Cambios durante el desarrollo**

- Con las primeras cifras, unos jefes eran mucho más difíciles que otros: con 6 gatos de nivel 3 bien colocados se superaba la Calle entre el 13 y el 70 % de las veces, según el jefe. Con las actuales, entre el 34 y el 47 %.
- Tras probarlo, Tomás pidió que el peatón fuera algo más rápido y que se notara más cuándo va lento. Su velocidad pasa de 0,8 a 0,85 y el freno del paraguas, del 15 al 30 %.

**Comprobado:** 165 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la probó en el editor y la dio por buena el 30/12/2026, antes del último ajuste del peatón. Ninguna partida simulada del modo infinito llegó a la oleada 20, así que las variantes de los jefes no se han medido.

### 0.7.3: jefes del Parque

[PR 32](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/32), 30/12/2026.

**Añadido.** Cuatro jefes para el Parque, en lugar del robot aspirador. En su última oleada sale uno, según la seed:

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Cuervo | 49 | 0,85 | Alza el vuelo 3 veces, 3 segundos cada una: solo le dan los gatos que alcanzan a los pájaros altos |
| Niño | 58 | 0,8 | Corre a saludar hasta a 3 gatos pegados al camino, y ellos se apartan una casilla |
| Bulldog | 64 | 0,65 a 1,1 | Cuanta menos vida le queda, más corre |
| Señor de la perrera | 55 | 0,8 | Se lleva en la red hasta a 3 gatos pegados al camino, de uno en uno, 8 segundos cada uno |

![Los cuatro jefes del Parque y sus variantes con más vida y con más velocidad](Design/Jefes/variantes-parque.png)

- **El niño es el único jefe contento:** corre a saludar y, al quedarse sin vida, bosteza y se va a casa.
- **Modo infinito:** los cuatro entran en el sorteo, con sus variantes.
- **Progreso guardado:** no cambia de formato. Las seeds empiezan por `9-`; las anteriores ya no sirven.

**Cambios durante el desarrollo**

- La vida del encargo era 46, 52, 60 y 52. Con ella, 6 gatos bien colocados debilitaban al jefe entre el 34 y el 62 % de las veces. Con la actual, el 32 % al cuervo, el 46 % al niño y el 27 % al bulldog y al señor de la perrera. En la Calle, la media es del 41 %.
- Con 9 gatos colocados sin fijarse, el Parque sale más fácil que la Calle: entre el 91 y el 94 %, frente al 81 %. Se dejó así para no castigar a quien juega con menos gatos.

**Comprobado:** 179 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la dio por buena el 30/12/2026. Ninguna partida simulada del modo infinito pasó de la oleada 16, así que las variantes de los jefes no se han medido.

### 0.7.4: jefes del Campo

[PR 33](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/33), 30/12/2026.

**Añadido.** Cuatro jefes para el Campo, en lugar del robot aspirador, que ya solo sale en la Casa. Con ellos están los 16. En la última oleada sale uno, según la seed:

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Lobo | 52 | 0,85 | Se para a aullar 3 veces, 2 segundos cada una: los demás enemigos corren un 30 % más durante 4 segundos |
| Espantapájaros | 41 | 0,8 | Los gatos a 2 casillas o menos no pueden usar su habilidad activa, y su recarga se para |
| Tractor | 69 | 0,65 | Levanta un polvo que dura 4 segundos y resta 1 casilla de alcance a los gatos cercanos |
| Oso goloso | 54 | 0,75; sin tarro, 0,86 | Se para a comer 3 veces y recupera un 5 % de su vida en cada una. Con bastante daño pierde el tarro |

![Los cuatro jefes del Campo y sus variantes con más vida y con más velocidad](Design/Jefes/variantes-campo.png)

- **Modo infinito:** los cuatro entran en el sorteo, con sus variantes.
- **Progreso guardado:** no cambia de formato. Las seeds empiezan por `10-`; las anteriores ya no sirven.

**Cambios durante el desarrollo**

- La vida del encargo era 48, 48, 60 y 50. Con ella, los gatos bien colocados debilitaban al jefe el 82, 66, 88 y 82 % de las veces: el espantapájaros era mucho más difícil que los demás, y el tractor, más fácil que el robot aspirador. Con la actual, el 76, 75, 82 y 78 %. En el Parque, entre el 91 y el 93 %.
- En partidas completas simuladas, las victorias pasan del 55 al 52 % colocando bien y del 25 al 23 % sin fijarse. La primera llega entre las partidas 47 y 60, igual que en la 0.7.3.

**Comprobado:** 193 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la dio por buena el 30/12/2026. Ninguna partida simulada del modo infinito pasó de la oleada 16, así que las variantes de los jefes no se han medido.

### 0.7.5: enemigos comunes nuevos

[PR 36](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/36), 30/12/2026.

**Añadido.** Seis enemigos comunes, con dibujos de Tomás. Se suman al ratón y al pájaro:

| Enemigo | Desde | Vida | Velocidad | Qué hace |
|---|---|---|---|---|
| Ratones con gabardina | Calle | 14 | 1,1 | Al debilitarlos salen 3 ratones con la mitad de vida que uno normal |
| Palomas | Calle | 5 | 1,4 | Van de 4 en 4, muy juntas |
| Hámster en su bola | Parque | 12 | De 1 a 2,2 | Rueda cada vez más rápido, y cualquier golpe lo frena |
| Pato | Parque | 14 | 1,2 | No se le puede ralentizar ni mojar |
| Topillo | Campo | 12 | 1,3 | Va 3 casillas bajo tierra, donde no se le puede atacar |
| Gallina | Campo | 16 | 1 | Pone un huevo en el camino, del que sale un pollito |

![Los enemigos nuevos, algunas de sus variantes y los avisos de la primera vez](Design/Historia/0.7.5-enemigos-nuevos.jpg)

- **Aparición por fases:** desde la Calle, el 70 % de los enemigos son los propios de la fase y el resto, de las anteriores. En el modo infinito salen los de las cuatro por igual. En las fases solo llevan variante los propios.
- **Aviso:** la primera vez que sale cada enemigo, también el ratón y el pájaro, un recuadro a la izquierda del mapa dice qué hace. No pausa la partida.
- **Estadísticas:** los enemigos nuevos tienen su registro, y el ratón de gabardina y el pollito, uno propio cada uno. Lo que falta por descubrir sale con silueta y candado, y dice «Por descubrir» en vez del nombre. Un enemigo se descubre al debilitarlo, un jefe al verlo y un gato al encontrarlo.
- **Progreso guardado:** pasa a la versión 7, que añade los enemigos ya vistos y convierte las anteriores. Las seeds empiezan por `11-`; las anteriores ya no sirven.

![Enemigos y jefes por descubrir en las estadísticas](Design/Historia/0.7.5-por-descubrir.jpg)

**Cambios durante el desarrollo**

- El aviso de la primera vez iba a ser solo para los enemigos nuevos. Tomás pidió que saliera también en la Casa, sobre todo para quien juega su primera partida.
- El candado de las estadísticas lo pidió Tomás tras probar la versión.
- Superar una oleada da menos Felipesos en la Calle, el Parque y el Campo, porque ahora se debilitan más enemigos. El dinero total de cada oleada queda como en la 0.7.4.
- Las oleadas 9 y 10 del Parque salen más juntas, para que la fase no quedara más fácil.
- En las simulaciones, las victorias pasan del 52 al 55 % colocando bien y se quedan en el 23 % sin fijarse. La primera llega entre las partidas 44 y 60; antes, entre la 47 y la 60. Con un nivel de mejora menos del que pide cada fase no se supera ninguna, igual que antes.

**Comprobado:** 213 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Tomás la probó y la dio por buena el 30/12/2026. En el modo infinito, la partida simulada más larga llegó a la oleada 20, y hubo hasta 220 enemigos a la vez.

### 0.8.0: música y sonido

[PR 37](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/37), 31/12/2026.

**Añadido**

- **Música:** cada fase y el modo infinito tienen la suya, en tres capas que suenan a la vez. Entre oleadas se oye la calma; con la oleada entran la percusión y el bajo, y con el jefe, los tambores, con todo un 6 % más rápido. En el menú suena la calma de la Calle, y en pausa la música baja a la mitad.
- **Efectos:** 23, para los ataques, los enemigos debilitados, las presas que escapan, los momentos de la partida y los botones. Los que se repiten cambian un poco de tono cada vez y tienen un límite, para que muchos gatos a la vez no cansen.
- **Ajustes:** un volumen para la música y otro para los efectos, de 0 a 100. Se oyen al moverlos, también en pausa, y se conservan al cerrar el juego.

- **Desarrollo:** la tecla C oculta y vuelve a mostrar los botones amarillos. No existe en la versión final.

Las pistas las eligió Tomás y las generó Claude: ver [Sonidos](#sonidos).

**Valores, provisionales**

| Qué | Valor |
|---|---|
| Volumen inicial | Música, 60; efectos, 70 |
| Fundidos | 0,5 segundos entre capas y 1 entre fases |
| Con jefe | La música va un 6 % más rápida y aguda |
| Partida parada | La música baja al 50 % |
| Tono de los efectos que se repiten | Al azar, entre 0,93 y 1,07 |
| Límite de efectos | 4 iguales y 16 en total; el mismo, cada 0,06 segundos como mínimo |

**Cambios durante el desarrollo**

- Los gatos y enemigos sin efecto propio usan el de otro parecido: el Surfista, el del flotador; el Cometa, el del básico; el OVNI, el del Puntero Láser, y los enemigos nuevos, el del ratón o el del pájaro. El Músico y los efectos de los jefes no suenan.
- La tecla C la pidió Tomás mientras probaba la versión.

**Comprobado:** 219 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Se ha calculado la mezcla de 15 gatos a velocidad rápida: los efectos quedan unos 5 dB por encima de la música y nada satura con los volúmenes iniciales. Tomás probó la versión y la dio por buena el 31/12/2026.

### 0.8.1: más sonidos

[PR 38](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/38), 31/12/2026.

**Añadido**

- **Ataques:** el Cometa, el Surfista y el OVNI tienen su sonido, y se oye cuando la piedra o la bola da en un enemigo.
- **Habilidades activas:** cada una de las 10 suena distinta.
- **Jefes:** cada uno suena al hacer lo suyo, y todos, al debilitarse.
- **Sonidos continuos:** el robot aspirador, el tractor, el coche con música y el hámster se oyen mientras están en el mapa. El coche va a compás con la música y el hámster suena más agudo cuanto más corre.
- **Enemigos comunes:** la gabardina, las palomas, el pato, el topillo y la gallina con su huevo.
- **Partida e interfaz:** cuenta atrás, aviso de peligro, victoria, récord, enemigo nuevo, mover un obstáculo, abrir y cerrar la tienda, y mejora lista para canjear.
- **Ambiente:** uno por fase y otro del modo infinito, por debajo de la música.

Los 55 los eligió Tomás y los generó Claude: ver [Sonidos](#sonidos).

**Valores, provisionales**

| Qué | Valor |
|---|---|
| Sonidos continuos | Entran y salen en 0,3 segundos, y se callan en pausa |
| Ambiente | Volumen de 0,3; cambia en 1 segundo y baja al 50 % en pausa. Lo controla el volumen «Efectos» |
| Fin de la fase o victoria con jefe | 1,2 segundos después de que se debilite |
| Récord | 1,5 segundos después de la derrota |
| Peligro | Con el 80 % de las presas que hacen perder, una vez por partida |
| Bulldog | Ladra al perder el 25, el 50 y el 75 % de la vida |
| Espantapájaros | Susurra al alcanzar al primer gato y cada 8 segundos |
| Repetición | Palomas, cada 1,5 segundos como mínimo; pato, cada 2 |

**Comprobado:** 231 pruebas de las reglas y compilación con las librerías de Unity 6000.7.1f1. Se ha calculado la mezcla de 4 oleadas de jefe, con 15 gatos a velocidad rápida y los volúmenes iniciales: los efectos quedan entre 1 dB por debajo y 3,4 dB por encima de la música, y nada satura. Tomás probó la versión y la dio por buena el 31/12/2026.

### 0.8.5: animaciones

[PR 39](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/39), 31/12/2026.

**Añadido**

- **Enemigos y jefes:** mueven las patas según el camino que recorren y se paran si se paran. Los que vuelan aletean, los vehículos traquetean y el espantapájaros va a saltos. Se encogen con los golpes, salvo el niño, y al debilitarse dan un saltito y caen sentados.
- **Gatos:** respiran, parpadean, mueven la cola y se lanzan hacia el enemigo al atacar. Rebotan al colocarlos, moverlos o mejorarlos.
- **Gato dormido:** cierra los ojos, agacha la cabeza y le suben zetas de una en una.
- **Gato distraído:** el coche teledirigido ya no duerme a los gatos, los distrae. Miran a una nube con el coche dentro. El evento al azar sigue durmiéndolos.
- **Candado:** tiembla, se parte en dos y aparece el gato nuevo.

Los dibujos no cambian: cada uno se dobla sobre una malla, y `movement.json` dice cómo. Tampoco cambian las reglas, el equilibrio ni las seeds.

![Los 10 gatos distraídos, con el coche teledirigido en una nube](Design/Historia/0.8.5-gatos-distraidos.jpg)

**Valores, provisionales**

| Qué | Valor |
|---|---|
| Malla de cada dibujo | 16 × 16 cuadros |
| Golpe que encoge a un enemigo | El que le quita al menos un 3 % de la vida |
| Aviso de gato distraído | 7 segundos, o hasta que no queda ninguno distraído |

**Cambios durante el desarrollo**

- El coche teledirigido dormía a los gatos. Tomás pidió que los jefes distraigan y que solo el evento al azar duerma. Las reglas son las mismas en los dos casos.
- El aviso del gato distraído pausaba la partida, como el del dormido. Tomás pidió quitar la pausa y titularlo «¡Aviso!».
- Las escenas y el inicio, que iban en esta versión, pasan a la 0.8.6.

**Comprobado:** 238 pruebas y compilación con las librerías de Unity 6000.7.1f1. El movimiento se revisó fuera de Unity, con las mallas que calcula el juego. Tomás dio la versión por buena el 31/12/2026.

### 0.8.6: escenas de la historia

[PR 40](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/40), 31/12/2026.

**Añadido**

- **Historia,** idea original de Tomás: el Gato básico sueña con el campo de una postal y se escapa de casa con los otros tres gatos iniciales y el comedero. Van por la calle y el parque, y llegan al campo.
- **Seis escenas en viñetas:** al empezar una partida, al pasar a la Calle, al Parque y al Campo, y tras ganar: una si se sigue en el modo infinito y otra si se vuelve al menú.
- **Omitir:** la primera vez, cada escena se ve al menos 5 segundos. Después se puede omitir desde el principio con un clic, la barra espaciadora o Escape.
- **Sonido:** 21 efectos, al compás de las viñetas. La música y el ambiente se apagan antes y vuelven después.
- **Progreso:** versión 8, que añade las escenas vistas.

No cambian las reglas, el equilibrio ni las seeds. Los diseños y los sonidos están en [Design/Cinematicas](Design/Cinematicas).

![Las seis escenas](Design/Historia/0.8.6-escenas.jpg)

**Valores**

| Qué | Valor |
|---|---|
| Tiempo entre viñetas | 1,8 segundos |
| Aparece «Continuar...» | A los 5 segundos |
| La escena se cierra sola | A los 15 segundos |

**Cambios durante el desarrollo**

- En la escena 6, la postal cae encima del felpudo. En el diseño quedaba debajo.
- Al saltar la fase, la pantalla se quedaba en azul mientras acababa el sonido. Tras probarlo Tomás, se ve el mapa parado y la escena llega antes.

**Comprobado:** 251 pruebas, compilación con las librerías de Unity 6000.7.1f1 y comparación de las escenas con el diseño, fuera de Unity. Tomás la probó en Unity y la dio por buena el 31/12/2026. La espera sin azul se cambió después, y falta verla en Unity.

### 0.9.0: tutorial

[PR 41](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/41), 31/12/2026.

En una prueba con otra persona, iba perdida al principio. El tutorial explica el juego jugando.

**Añadido**

- **Tutorial:** el Gato básico enseña el mapa, los enemigos, cómo colocar un gato, su alcance y el árbol de mejoras, con su primera mejora. Son tres oleadas de ratones en un mapa fijo de la Casa, sin jefe y sin posibilidad de perder.
- **Señales:** un marco y una flecha marcan de qué habla, y hasta comprar la primera mejora solo se puede hacer lo que pide cada paso.
- **Cuándo sale:** la primera vez que se pulsa «Jugar», después de la escena 1. Quien ya había jugado no lo ve. Se puede saltar siempre, y el botón «Tutorial» del menú lo repite.
- **Qué se conserva:** la experiencia y la mejora, solo la primera vez. No suma estadísticas ni victorias, ni desbloquea gatos.
- **Tienda:** al pasar el ratón por un gato, una frase dice qué hace.
- **Menú principal:** «Ajustes» y «Salir» comparten fila, para dejar sitio al botón nuevo.
- **Progreso:** versión 9, que añade si se ha visto el tutorial.

No cambian las partidas normales, ni su equilibrio ni sus seeds.

**Valores**

| Qué | Valor |
|---|---|
| Ratones de cada oleada | 10, 10 y 20, con 1 segundo entre ellos |
| Vida de los ratones | La mitad |
| Camino que tiene que alcanzar un gato para colocarlo | 1,5 casillas |
| Ratones debilitados antes de enseñar la mejora | 3 |

**Cambios durante el desarrollo**

- Tomás pidió que uno o dos gatos sin mejorar ganaran con facilidad. En las simulaciones, con la vida normal escapaban de media 9 ratones en la primera oleada y 11 en la tercera con un solo gato; con la mitad, ninguno.

**Comprobado:** 258 pruebas, que recorren el tutorial con el primer gato en los 62 sitios donde se puede colocar; simulaciones con uno y con dos gatos, y compilación con las librerías de Unity 6000.7.1f1. Tomás la dio por buena el 31/12/2026.

### 1.0: equilibrio, idiomas y publicación

PR [42](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/42), [43](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/43), [44](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/44), [45](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/45), [46](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/46), [47](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/47) y [48](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/48), 31/12/2026.

Es la primera versión pública. Reúne lo que pidió Tomás tras probar el juego, una revisión de todo el equilibrio y lo necesario para distribuirlo.

**Añadido**

- **Inicio de fase (PR 42):** las 4 fases empiezan en pausa. Con al menos un gato colocado, arrancan solas a velocidad lenta tras 5 segundos sin tocar nada, o al pulsar el botón de velocidad. El tutorial y el modo infinito solo empiezan con el botón.
- **Límite de la mejora 5 (PR 47):** solo un gato por rama de cada tipo puede tenerla. Venderlo o cambiar de fase deja libre su sitio.
- **Idiomas (PR 43):** chino simplificado y japonés, con tipografías propias. El juego empieza en inglés y recuerda el idioma que se elija.
- **Seeds (PR 48):** son un código de 8 números y letras mayúsculas, como `BHTKPM61`, que detecta los errores al copiarlo.
- **F11 (PR 44):** alterna entre pantalla completa y ventana.
- **Botones amarillos (PR 42 y 43):** empiezan ocultos, y Alt + D los muestra, también en la versión pública. «Reiniciar todo» pide confirmación.
- **Publicación (PR 42 y 46):** nombre y autor definitivos, «King of the Street», de «TSoler Developer»; icono, y créditos con el uso de IA y las licencias de las tipografías. El progreso de la carpeta anterior se copia una vez, sin borrarlo.
- **Compilación para Windows:** se hizo en el ordenador de Tomás y no está en el repositorio.
- **Página de itch.io:** la preparó Tomás y es pública desde el 31/12/2026: [King of the Street](https://tsolerdeveloper.itch.io/king-of-the-street). Sus imágenes, el tráiler y el texto en inglés están en [Banners](Design/Banners), [Capturas](Design/Capturas), [Trailer](Design/Trailer) e [Itch](Design/Itch), dentro de `Design`.

El formato del progreso guardado no cambia: sigue en la versión 9.

![Textos en chino simplificado y en japonés](Design/Historia/1.0-chino-y-japones.jpg)

**Valores que cambian**

| Qué | Antes | Ahora |
|---|---|---|
| Probabilidad de encontrar un gato al entrar en una zona | 1 entre 50, y seguro en la entrada 31 | 1 entre 20, y seguro en la 20 |
| Experiencia por ataque del lanza piedras, desde la primera mejora | De 2 a 14 | De 2,5 a 17: entre un 17 y un 47 % más |
| Velocidad del pato | 1,2 | 1 |
| Vida de los enemigos de la Calle, de la oleada 1 a la 9 | De 16,5 a 44,26 | De 21,45 a 45,74 |
| Vida de los pájaros que vuelan alto | La de un pájaro normal | Un 25 % menos |
| Pájaros altos en el modo infinito | 1 de cada 3 variantes de pájaro | 1 de cada 10 |
| Vida por oleada en el modo infinito | +13 % | +17 % |
| Daño inicial del Gato Bolos | 3,5 | 4,5. Sus mejoras de daño también suben 1 punto |
| Daño inicial del Surfista | 5 | 6. Sus mejoras de daño también suben, entre 1,5 y 3 puntos |
| Mejora 4C del flotador | Solo moja | También sube el daño a 9 |
| Experiencia que piden las mejoras del Gato Bolos | — | Un 20 % menos |
| Experiencia que piden las mejoras del OVNI | — | Un 30 % menos |
| Experiencia que pide la rama B del Puntero Láser | — | Un 15 % más |

**Resultados de las simulaciones**

| Partida normal, con los cuatro gatos iniciales | Antes de la revisión | Después |
|---|---|---|
| Victorias colocando bien | 74 % | 78 % |
| Victorias colocando sin fijarse | 37 % | 41 % |

- Son 400 partidas, con el mismo jugador simulado antes y después. Reparte los gatos entre las ramas, como obliga a hacer el límite, así que estas cifras no se comparan con las de versiones anteriores.
- **Modo infinito:** con los diez gatos al máximo siempre se acaba perdiendo, entre las oleadas 27 y 30 en 7 partidas; antes, algunas no terminaban. Con los cuatro iniciales, la mitad de quienes colocan bien pierde hacia la 14.

**Cambios durante el desarrollo**

- El primer cambio de la versión en las seeds las hizo empezar por `12-`, y la revisión del equilibrio, por `13-`. Con el código de 8 caracteres, la versión va dentro y no se ve. Las seeds anteriores ya no sirven.
- «Continuar...» se veía desde el principio de las escenas de la historia. Se corrigió en el PR 45: sale a los 5 segundos.
- Al poner Tomás el icono, Unity volvió a guardar el autor y el nombre antiguos. Se recuperaron en el PR 46, con el icono cuadrado de Tomás.

**Comprobado:** 274 pruebas y compilación del código con las librerías de Unity 6000.7.1f1. Tomás dio por buenos los cambios el 31/12/2026.

**Pendiente**

- Con los diez gatos en juego, la primera rama del básico y del flotador llega hacia las 60 partidas, por encima de las 50 que quiere Tomás. Falta decidir si se baja su coste en experiencia.
- Las traducciones al chino y al japonés son de Claude, y falta que las revise alguien nativo.

### 1.1: versión web para PC y móvil

[PR 50](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/50), 31/12/2026.

El juego se puede jugar en un navegador, en el PC y en el móvil. Las reglas, el equilibrio y las seeds no cambian.

**Añadido**

- **Guardado en el navegador:** no depende de la dirección del juego, que itch.io cambia con cada versión. Además de los momentos de siempre, guarda cada 10 segundos durante la partida.
- **Código de la partida:** se copia y se carga desde los ajustes del menú principal, también en Windows. Guarda todo, estadísticas incluidas, y pregunta antes de sustituir el progreso que haya.
- **Móvil:** un dedo arrastra y dos amplían el mapa. La tienda se esconde al sacar un gato, que se ve por encima del dedo, y los textos ya no hablan de clics. Solo se juega en horizontal: en vertical, un aviso pide girar el móvil.
- **Aviso en iPhone y iPad:** el navegador puede borrar la partida al cerrarse, así que el menú ofrece copiar el código. Fue idea de Tomás.
- **Navegador:** página de carga propia, sin botón de salir, y el sonido se calla al cambiar de pestaña.
- **Rendimiento:** con muchos personajes en el mapa, se turnan para cambiar de postura.
- **Compilación:** un menú de Unity prepara el archivo para itch.io, como explica [compilar la versión web](#compilar-la-versión-web). La compilación se hizo en el ordenador de Tomás y no está en el repositorio.

El formato del progreso guardado no cambia: sigue en la versión 9.

**Valores**

| Qué | Valor |
|---|---|
| Botones, indicadores y paneles de la partida en el móvil | Un 20 % más grandes |
| Diálogos en el móvil | Hasta un 25 % más grandes |
| Personajes en movimiento a partir de los que se turnan, solo en la web | 60 |

| Partidas jugadas | Código al principio | Código al cerrar |
|---|---|---|
| 1 | Unos 700 caracteres | Unos 40 |
| 5 | Unos 1200 | Unos 75 |
| 20 | Unos 1750 | Unos 130 |
| 60 | Unos 2100 | De 170 a 200 |

Las longitudes salen de partidas simuladas.

**Cambios durante el desarrollo**

- El botón de pantalla completa de itch.io dejaba el juego parado, porque le quitaba el foco. Ahora lo recupera.
- En el iPhone, la música no empezaba hasta entrar en una partida. Ahora empieza al primer toque.
- El código de la partida era demasiado largo. Tomás pidió entre 12 y 16 caracteres, pero todo el progreso no cabe en tan pocos. Se dejó unas 12 veces más corto, sin perder nada, y los largos se siguen pudiendo cargar.

**Comprobado:** 285 pruebas y compilación del código con las librerías de Unity 6000.7.1f1. Tomás probó la versión web en el PC, con Brave, y en un iPhone, con Chrome, y la dio por buena el 31/12/2026.

**Limitaciones**

- En el iPhone, Chrome borra la partida al cerrarse: hay que copiar el código antes. Es el motivo de la 1.2.
- El iPhone solo permite la pantalla completa para vídeos.
- Al cerrarla no se había probado en un móvil Android ni en Safari. El 01/01/2027 Tomás confirmó que va bien en los dos.
- Las pantallas de mejoras, colección y estadísticas no son más grandes en el móvil.

### 1.2: la partida en el servidor

[PR 51](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/51), 01/01/2027.

El jugador elige un nombre y su partida se guarda también en un servidor. Con ese nombre la carga en cualquier dispositivo, en la web o en Windows. Las reglas, el equilibrio y las seeds no cambian, y el progreso guardado sigue en la versión 9.

**Añadido**

- **Nombre con etiqueta:** el servidor añade 3 caracteres al nombre elegido, como `Tomasín#4YN`, y con las dos cosas se carga la partida. Fue idea de Tomás.
- **Recuadro en el menú principal:** arriba a la derecha, enseña el nombre. Al pulsarlo se elige uno, se usa otro jugador, se copia o se oculta la etiqueta.
- **Copiar a notas:** en el ordenador copia el nombre. En un móvil, en la versión web, intenta abrir la lista de aplicaciones, como Notas o WhatsApp, y si no puede, lo copia.
- **Paso de las partidas de antes:** quien ya jugaba en ese dispositivo solo elige un nombre, y se sube todo, estadísticas incluidas. También se puede escribir un código largo de la 1.1, que sigue en los ajustes.
- **Dos dispositivos:** si solo ha avanzado uno, se carga lo último. Si han avanzado los dos, el juego pregunta con cuál quedarse.
- **Sin conexión o sin nombre** se juega igual, con la partida del dispositivo.
- **Servidor:** propio y en el plan gratuito de Cloudflare, como explica [el servidor de las partidas](#el-servidor-de-las-partidas). Guarda el nombre, la etiqueta y el progreso. No pide contraseña ni correo.

**Valores**

| Qué | Valor |
|---|---|
| Largo del nombre | De 6 a 16 caracteres; desde 2 si lleva letras chinas o japonesas |
| Etiquetas para cada nombre | 32.768 |
| Etiquetas equivocadas que admite cada nombre | 30 al día |
| Envío del progreso durante la partida | Cada 60 segundos, y al acabar cada oleada o fase |

**Cambios durante el desarrollo**

- La primera propuesta era un código automático de 12 caracteres. A Tomás le pareció largo y propuso el nombre con etiqueta.
- Se pensó en enviar el nombre por correo. Tomás lo dejó fuera, de momento, y pidió el botón de copiar a notas.
- En la primera compilación, el recuadro no salía en el menú, porque en la escena colgaba también del tutorial. Se corrigió, y una prueba nueva detecta ese fallo.

**Comprobado:** 290 pruebas de las reglas y 10 del servidor. Las reglas se probaron también contra el servidor publicado, con dos dispositivos simulados. Tomás probó la versión en el PC, en la web y en Windows, y en un iPhone, y la dio por buena el 01/01/2027. Ese día confirmó también que va bien en Safari y en Android. En el iPhone, «Copiar a notas» abre la lista de aplicaciones, como WhatsApp o Notas.

**Publicación:** Tomás subió la web y la de Windows a la [página de itch.io](https://tsolerdeveloper.itch.io/king-of-the-street) el 01/01/2027. Es la primera vez que la versión web es pública: la 1.1 solo se probó en un proyecto aparte.

**Limitaciones**

- Si el jugador pierde su nombre o su etiqueta, no se pueden recuperar.
- El iPhone sigue borrando la partida al cerrar el navegador: al volver hay que escribir el nombre con su etiqueta.
- Una vez, al cambiar el tamaño de la ventana mientras cargaba la web, el menú quedó ampliado y cortado. No se repitió ni se encontró la causa.
- Los textos nuevos en chino y japonés son de Claude, y falta que los revise alguien nativo.

### 1.2.1: pestaña de Habilidades

[PR 52](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/52), 01/01/2027.

Las habilidades activas se usan desde una pestaña junto a la tienda. Las reglas, el equilibrio, las seeds y el progreso guardado no cambian.

**Añadido**

- **Pestaña «Habilidades»:** a la derecha de la tienda. Aparece cuando un gato llega a la mejora 5 de la rama con habilidad, y desaparece si no queda ninguno. Se abre y se cierra como la tienda.
- **Una tarjeta por habilidad:** con su icono, el gato, el nombre y el tiempo de recarga. Mientras se recarga, la tarjeta se va pintando de gris a su color, de abajo arriba, como pidió Tomás. El botón del panel del gato sigue ahí.
- **10 iconos nuevos,** uno por habilidad, dibujados por Claude.
- **Número de versión** en la esquina inferior derecha del menú principal. También lo pidió Tomás.

**Cambios durante el desarrollo**

- Al principio, la tarjeta se quedaba gris hasta acabar la recarga. Tomás pidió que se fuera pintando, para intuir cuánto falta sin mirar el número.

![Pestaña de Habilidades](Design/Historia/1.2.1-habilidades.jpg)

Es un montaje con las medidas de la escena y los dibujos del juego, no una captura de Unity.

**Comprobado:** 292 pruebas y compilación del código con las librerías de Unity 6000.7.1f1. En la versión web compilada, en el PC, se comprobaron la pestaña, la recarga, «Bombardeo», «Caza» y el número de versión, sin errores. Tomás la probó y la dio por buena el 01/01/2027.

**Publicación:** Tomás la subió a la [página de itch.io](https://tsolerdeveloper.itch.io/king-of-the-street) el 01/01/2027.

**Sin comprobar por separado:** las otras ocho habilidades desde su tarjeta, y las pestañas en el móvil.

### 1.3: ranking global

[PR 53](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/53), 02/01/2027. Las reglas están en «Ranking global», en [CLAUDE.md](CLAUDE.md).

**Añadido**

- **Ranking** en el menú principal, debajo del nombre del jugador: los 5 que han llegado más lejos y, si no está entre ellos, el puesto del jugador. Cada fila dice hasta qué oleada ha llegado y sus puntos.
- **Puntos al terminar la partida,** al ganar y al perder.
- **Permiso:** el nombre solo se ve si el jugador acepta, y lo puede cambiar cuando quiera. Si no, su partida sale como «Anónimo» y un número que es suyo para siempre.
- **Filtro de insultos** en los nombres, en los 4 idiomas.
- **Página `/admin`** en el servidor, para quitar a un jugador del ranking.
- **Bloqueo:** quien usa un botón amarillo no sale en el ranking hasta que pulsa «Reiniciar todo».

**Corregido**

- «Reiniciar todo» dejaba seguir la partida, que sumaba estadísticas y experiencia al progreso recién borrado. Ahora la termina.
- Si el juego se cerraba justo después de «Reiniciar todo», el progreso antiguo podía volver desde el servidor.

**Cambios durante el desarrollo**

- Los puntos iban a ser ocultos. Tras ver el ranking, Tomás pidió enseñarlos, también al terminar la partida.
- Quien no aceptaba enseñar su nombre no salía en el ranking. Con la 1.3 ya publicada, Tomás pidió que saliera como anónimo, sin cambiar el número de versión. Está en el [PR 54](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/54). Tomás lo probó, lo dio por bueno y autorizó publicarlo el 02/01/2027.

**La puntuación, medida**

En 720 partidas simuladas, lo que pesan los enemigos frente al dinero, con el dinero multiplicado por 25:

| Oleada en la que acaba | Enemigos ÷ dinero |
|---|---|
| 6 a 10 | 0,08 |
| 11 a 15 | 0,37 |
| 16 a 20 | 0,45 |
| 21 a 25 | 0,95 |
| 26 a 30 | 1,21 |
| 36 a 40 | 0,78 |
| 51 a 55 | 0,94 |
| 56 a 60 | 1,03 |

Al principio pesa más el dinero, porque hay pocos enemigos y se multiplican por pocas oleadas; desde la Calle y el Parque pesan casi igual. Sin ese 25, desde la oleada 21 los enemigos pesarían entre 20 y 30 veces más. La suma más alta fue de unos 2,6 millones, muy por debajo de los 100.000 millones que vale cada oleada.

Ejemplo de dos jugadores que pierden en la oleada 3 del modo infinito, la 43:

| | Puntos × 43 | Dinero × 25 | Puntos que se ven |
|---|---|---|---|
| A: 6.400 puntos y 10.000 Felipesos | 275.200 | 250.000 | 525.200 |
| B: 6.100 puntos y 11.000 Felipesos | 262.300 | 275.000 | **537.300**, va delante |

![Ranking global](Design/Historia/1.3-ranking.jpg)

Es un montaje con las medidas de la escena y los dibujos del juego, no una captura de Unity. Los nombres son inventados.

**Comprobado:** 300 pruebas de las reglas, 16 del servidor y compilación del código con las librerías de Unity 6000.7.1f1. En la versión web compilada, en el PC, se comprobaron el ranking, en los 4 idiomas, y los puntos al perder y al ganar. La de Windows arranca sin errores. Tomás probó la versión y la dio por buena el 02/01/2027.

**Publicación:** Tomás autorizó el 02/01/2027 publicarla en la [página de itch.io](https://tsolerdeveloper.itch.io/king-of-the-street). La web y la de Windows van a la vez, porque la 1.2.1 no puede abrir una partida guardada con la 1.3.

Del cambio de los anónimos: 300 pruebas de las reglas, 19 del servidor y compilación del código. Tomás lo probó y lo dio por bueno el 02/01/2027.

**Sin comprobar por separado:** el ranking en el móvil.

### 1.4: eventos con aspectos

[PR 56](https://github.com/tomassolerl/RoguelikeTowerDefense/pull/56). Las reglas están en «Eventos y aspectos», en [CLAUDE.md](CLAUDE.md).

**Añadido**

- **Pantalla «Evento»** en el menú principal: el premio, el tiempo que queda, los 5 primeros y el puesto del jugador.
- **Partida del evento:** la misma para todos, con los 4 gatos iniciales, Bolos, Puntero Láser y Cometa, y solo algunas mejoras.

| Lo que da el primer evento | Hasta la mejora |
|---|---|
| Gato básico y lanza piedras | 4A o 4B |
| Gato flotador | 4A |
| Gato enfermo | 4B |
| Gato Bolos | 5B |
| Gato Puntero Láser | 5A |
| Gato Cometa | 5C |

Son 100 partidas simuladas de cada forma de jugar, en una seed tan difícil como la del evento:

| Cómo se juega | Llega al Campo | Gana | La mitad pierde en |
|---|---|---|---|
| Coloca bien | 100 % | 55 % | Infinito, 6 |
| Coloca bien, pero tarda 15 segundos en mover a los gatos dormidos | 100 % | 31 % | 4-10 |
| Coloca sin fijarse | 78 % | 0 % | 4-8 |
| Coloca sin fijarse y nunca ahorra | 17 % | 0 % | 3-7 |

- **La seed importa más que los gatos.** En 50 seeds al azar, con 10 intentos en cada una, 17 no se ganaron nunca y 3, siempre. Por eso se elige una intermedia.
- Con el Gato básico hasta 5A se gana el 87 %. Con Bolos solo hasta 4B, el 25 %, y con la Cometa solo hasta 4C, nunca. Son 60 partidas de cada una, colocando bien.

- **Aspectos:** el primero es el Gato básico carey, con sus 11 mejoras, los ojos cerrados y la mirada de distraído.
- **Botón «Aspecto»** en la Colección, para quien tenga alguno, y un aviso al ganarlo.
- **Servidor:** se abren y se cierran solos, y `/admin` enseña también cada evento.
- **Idioma del dispositivo:** la primera vez, el juego sale en español, chino o japonés si el dispositivo está en ese idioma, y si no, en inglés. A quien ya jugaba no se le cambia.
- El progreso pasa a la versión 11. Una partida guardada con la 1.4 no se abre en la 1.3.

![Evento](Design/Historia/1.4-evento.jpg)

Es un montaje con las medidas de la escena y los dibujos del juego, no una captura de Unity. Los nombres son inventados.

**Comprobado:** 308 pruebas de las reglas, 24 del servidor, compilación del código con las librerías de Unity 6000.7.1f1 y un evento completo contra un servidor en el ordenador, sin el juego. También, que la 1.3 guarda, carga y ve el ranking con el servidor de la 1.4, que está publicado desde el 02/01/2027. Tomás probó el evento en la web de pruebas y lo dio por bueno el 02/01/2027.

**Publicación:** Tomás autorizó ese día publicarla en la [página de itch.io](https://tsolerdeveloper.itch.io/king-of-the-street). La web y la de Windows van a la vez, porque la 1.3 no puede abrir una partida guardada con la 1.4.

**Sin comprobar por separado:** el aviso del premio al terminar un evento, el aspecto carey en una partida y el idioma del primer arranque.

### Lo que viene

Después de la 1.4 no hay ninguna versión decidida.

**Sin versión asignada:** las apps nativas de móvil y la versión de Switch.

Los diseños de los seis gatos nuevos están en [Design/Gatos](Design/Gatos), y sus reglas, en «Gatos nuevos», en [CLAUDE.md](CLAUDE.md):

![Los seis gatos nuevos](Design/Gatos/los-seis.png)

Los puntos abiertos están en «Pendiente de decidir», en [CLAUDE.md](CLAUDE.md).

## Jugar en el editor

Abre `Assets/KingOfTheStreet/Scenes/Main.unity` y pulsa Play. La primera vez que se juega sale el tutorial; después se repite con su botón del menú.

| Entrada | Acción |
|---|---|
| Arrastrar con el clic izquierdo | Colocar un gato desde la tienda |
| Arrastrar un gato dormido o distraído | Moverlo a otra casilla, para que vuelva a atacar |
| Arrastrar un obstáculo | Moverlo a una casilla de al lado, en las oleadas 3 y 7 de cada fase. Late mientras se puede, y las casillas donde cabe se pintan de verde |
| Clic derecho | Cancelar el arrastre |
| Clic en un gato | Abrir su panel: valores, mejoras, venta y habilidad activa. También se ve su alcance. En rojo, el camino que le tapa la decoración |
| U o botón de mejoras | Árbol de mejoras del gato elegido |
| D o botón de vender | Vender el gato elegido |
| Rueda | Zoom |
| Espacio o botón de velocidad | Lento, rápido y parado |
| T o botón de tienda | Mostrar u ocultar la tienda |
| Escape o botón de pausa | Menú de pausa |
| F11 o el botón de Ajustes | Pasar de pantalla completa a ventana, y al revés. Solo funciona en el juego compilado, no en el editor |

### Dibujos de los gatos nuevos

Los de los seis gatos nuevos y las ramas B y C del flotador salen de `Design/Gatos/Fuentes`: `cats.js` tiene el aspecto inicial y `upgrades.js`, el de cada mejora. `node export.js` vuelve a crear los sprites en la carpeta del juego; necesita Playwright.

Los aspectos salen de `skins.js`, en la misma carpeta, que cambia los colores de los dibujos del gato y les añade manchas: `node skins.js`.

### Botones de desarrollo

A la izquierda hay doce botones para probar el juego: encontrar un gato nuevo, con su aviso, perder los que se hayan encontrado, dormir a un gato al azar, sin contar el límite de la fase, generar otro mapa, repetir un mapa, desbloquear las mejoras en esa partida, sin tocar la experiencia guardada, ir a la oleada 10, que en el modo infinito lleva al siguiente jefe, elegir qué jefe sale y verlo con su aviso, saltar de fase, sumar 10000 Felipesos, borrar el récord guardado y reiniciarlo todo. Usar cualquiera de ellos, menos el último, deja al jugador fuera del ranking. Los que encuentran y pierden gatos cambian el progreso guardado, también en una partida con seed.

«Reiniciar todo» deja el progreso guardado como el de alguien que nunca ha jugado: sin experiencia, mejoras canjeadas, gatos encontrados, cuentas de desbloqueo, victorias, récord, estadísticas ni puesto en el ranking. Antes pide confirmación, con «Cancelar» como botón principal. No cambia los ajustes. Termina la partida en curso y vuelve al menú, y es lo único que permite volver al ranking tras usar los demás botones.

Abajo a la izquierda se ve la dificultad del mapa, con el rango de la fase, la longitud del camino, cuánto tapan los obstáculos y cuánto se pliega.

Los dos botones de mapa empiezan de nuevo la fase actual y devuelven lo gastado en gatos. «Repetir mapa» muestra el número del mapa actual. Para repetir otro, escribe su número en `Map To Repeat`, en el componente `Dev Tools` del objeto `Development`, dentro de `Canvas`; con 0 repite el actual. También se puede cambiar con el juego en marcha. Cada número da un mapa distinto en cada fase, y la consola anota todos los que salen.

En la pantalla de mejoras hay otros tres, que solo afectan al tipo de gato que se está viendo: dos suman 1000 y 500.000 de experiencia, y el tercero la deja a 0 y vuelve a bloquear sus mejoras canjeadas. Los tres cambian el progreso guardado. Los gatos que ya están en el mapa conservan lo que han comprado.

**Alt + D** muestra todos estos botones y el recuadro con la dificultad, y los vuelve a ocultar. Funciona en cualquier pantalla, salvo mientras se escribe una seed. Al abrir el juego siempre están ocultos.

Todos estos botones, y el recuadro con la dificultad, son de amarillo chillón, para distinguirlos del resto. Están también en la versión pública, así que quien pulse Alt + D puede usarlos y cambiar su progreso.

## Estructura

Todo está en `Assets/KingOfTheStreet`:

- `Core`: reglas del juego en C# puro, sin Unity.
- `Scenes/Main.unity`: la única escena, con la cámara, el tablero y el Canvas con todas las pantallas.
- `Prefabs`: gatos, enemigos, casillas, proyectiles, tarjetas y botones.
- `Game`: los componentes de la escena y de los prefabs.
- `Resources/Data/balance.json`: tropas, enemigos, mapas, oleadas y economía.
- `Resources/Data/scenery.json`: cómo se decora el mapa de cada fase. No cambia las reglas.
- `Resources/Data/movement.json`: cómo se mueve el dibujo de cada gato y de cada enemigo. Tampoco cambia las reglas.
- `Resources/Data/story.json`: cuándo sale cada escena de la historia, sus tiempos, sus sonidos y sus movimientos. Tampoco cambia las reglas.
- `Resources/Story`: un prefab por escena de la historia, que se carga al verla.
- `Resources/Texts`: un archivo por idioma. El código pide cada texto con `Texts.Get("menu.jugar")`.
- `Resources/Sprites`: dibujos hechos para este proyecto. La escena y los prefabs los usan directamente. Los de los escenarios están en `Scenery` y los de la interfaz, en `Interface`; sus originales en SVG están en `Design/Graficos/Fuentes`. Los de las escenas de la historia están en `Story`, y salen de `Design/Cinematicas/Fuentes`.
- `Resources/Audio`: la música de cada fase, en tres capas, los ambientes y los efectos. Se generan con el código de `Design/Sonido`.
- `Fonts`: las tipografías, con su licencia. Son los únicos recursos de terceros.
- `Resources/Fonts`: las del chino y el japonés, que se cargan solo con su idioma.

## Editar la escena y los prefabs

Los tamaños, colores, posiciones y dibujos se cambian en el Inspector, con el juego parado.

- **Pantallas:** están dentro de `Canvas`. Casi todas se guardan desactivadas: marca la casilla que hay junto a su nombre para verlas y editarlas, y desmarca `Menu` si las tapa. No importa cómo las dejes, porque el juego siempre empieza por el logo y el menú.
- **Gatos y enemigos:** `Prefabs/Cats` y `Prefabs/Enemies`. Lo que cambies en `Cat` o en `Enemy` pasa a todos los suyos. Cada gato tiene su dibujo base en el Sprite Renderer y uno por mejora en `Upgrades`; cada enemigo, uno por variante en `Variants`. El tamaño es la escala del prefab. El ovillo y las tres zetas del gato dormido son `Yarn` y `Sleep`, dentro de `Cat`; los dos se guardan desactivados.
- **Tarjetas y botones:** `Prefabs/Interface`. El juego crea al empezar las tarjetas de la tienda y las de la colección, una por tropa de `balance.json`. Las que llevan candado y «Próximamente» completan los huecos de `Cat Places`, en el componente `Catalog` del objeto `Game`: son 10, los mismos en la tienda y en la colección. El aviso de gato nuevo es `New cat notice`, dentro de `Canvas`. Las tarjetas del árbol de mejoras sí están en la escena. Las de las estadísticas son `Statistics card`, y las líneas de su apartado general, `Statistics row`: el juego las crea dentro de `Statistics`, en `Canvas`.
  - `Text button` es el botón normal. `Red button` (acción principal), `Green button` (mejorar, canjear y comprar) y `Blue button` (copiar la seed) son variantes suyas: lo que cambies en `Text button` pasa a las tres, salvo el dibujo, la letra y la altura. `Yellow button`, también variante, es para lo que solo existe durante el desarrollo.
  - Los dibujos de `Sprites/Interface` van en modo **Sliced** con `Pixels Per Unit Multiplier` 1. La sombra está dentro del dibujo, así que el recuadro mide unas unidades más que lo que se ve.
  - El color de detrás de cada gato se elige en `Card Colors`, en `Catalog`.
  - El aviso para mover un obstáculo es `Prop notice`, dentro de `HUD`. Los puntos de las oleadas y sus colores están en `HUD`, y las líneas del árbol, en `Upgrades`.
- **Escenarios:** el suelo (`Ground`), la sombra de fuera de la cuadrícula (`Shade`, que `Grid mask` recorta) y la franja superior (`Top strip`) están dentro de `Board`, y la luz del atardecer (`Screen light`), dentro de la cámara. El agua, el camino, los puentes, los detalles y los adornos se crean en cada fase dentro de `Board/Map`, con los prefabs de `Prefabs/Board`. El `Order in Layer` de cada uno decide qué capa va encima.
- **Dibujos de cada fase:** el suelo, la franja, la luz y las seis piezas del camino se eligen en `Grounds`, en el componente `Catalog` del objeto `Game`. En `Drawings`, el mismo componente relaciona cada nombre de `scenery.json` con su dibujo.
- **Encuadre:** `Top Height` y `Shop Height`, en `HUD`, son el espacio que la cámara deja libre arriba y abajo.
- **Textos:** el componente `Localized Text` guarda el código del texto. Lo que se lee en el editor es solo una muestra: el juego lo cambia por el texto de `Resources/Texts`.
- **Botones:** su `On Click` llama a los métodos de `GameRoot`.

El componente `Catalog` relaciona cada `id` de `balance.json` con su prefab. Cada tropa necesita además su color en `Card Colors`. Una tropa, un enemigo, una decoración, un proyectil o una fase nuevos se añaden también ahí.

## Licencias

El juego lleva un archivo con los créditos, el uso de IA y las licencias: [Credits.txt](Assets/StreamingAssets/Credits.txt). Al compilar para Windows queda en `King of the Street_Data/StreamingAssets`.

El icono, de `Design/Icono`, es un dibujo original hecho por código, sin recursos de terceros.

### Tipografías

| Recurso | Autoría | Licencia |
|---|---|---|
| Lilita One (`LilitaOne-Regular.ttf`) | Juan Montoreano | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/LilitaOne-OFL.txt) |
| Nunito ExtraBold (`Nunito-ExtraBold.ttf`) | The Nunito Project Authors | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/Nunito-OFL.txt) |
| ZCOOL KuaiLe, en los títulos en chino (`KingTitleChinese.ttf`) | The ZCOOL KuaiLe Project Authors | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/ZCOOLKuaiLe-OFL.txt) |
| Noto Sans SC, en el resto del chino (`KingBodyChinese.ttf`) | Adobe | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/NotoSansSC-OFL.txt) |
| Mochiy Pop One, en los títulos en japonés (`KingTitleJapanese.ttf`) | The Mochiypop Project Authors | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/MochiyPopOne-OFL.txt) |
| M PLUS Rounded 1c, en el resto del japonés (`KingBodyJapanese.ttf`) | The Rounded M+ Project Authors | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/MPLUSRounded1c-OFL.txt) |

Vienen de [Google Fonts](https://github.com/google/fonts). Nunito se publica como fuente variable, que el texto de Unity no admite: este archivo es su peso 800. La licencia permite el uso comercial dentro del juego, pero no vender las fuentes por separado, y su texto debe acompañarlas.

Las cuatro del chino y el japonés son versiones modificadas, y por eso llevan otro nombre: las letras latinas y las cifras son las de Lilita One o Nunito, y también sus medidas verticales, para que los textos no cambien de altura. Tienen todos los caracteres de GB2312 en chino y de EUC-JP en japonés. Solo hay que volver a crearlas si un texto usa uno que no esté, y una prueba lo avisa:

```
pip install fonttools
python3 Tools/Fonts/build.py CARPETA_CON_LOS_ORIGINALES
```

### Sonidos

Las 15 pistas de música, los 73 efectos y los 5 ambientes de `Assets/KingOfTheStreet/Resources/Audio` son propios. **Ninguno usa grabaciones, muestras ni melodías de terceros, así que no dependen de ninguna licencia externa.**

- **Autoría:** los generó Claude, una IA, con el código de [audio.js](Design/Sonido/audio.js) y [extra.js](Design/Sonido/extra.js), y los eligió Tomás.
- **Uso comercial:** se pueden usar y distribuir con el juego, también en itch.io, sin pagar ni citar a nadie. Al publicarlo hay que declarar el uso de IA.
- **Uso por otras personas:** el repositorio no tiene una licencia que lo autorice, tampoco para los sonidos.

| Música (`Audio/Music`) | Nombre y fase | Licencia |
|---|---|---|
| `house_calm.wav`, `house_wave.wav` y `house_boss.wav` | Patio en casa: Casa | Propia, sin licencia de terceros |
| `street_calm.wav`, `street_wave.wav` y `street_boss.wav` | Patio de vecinos: Calle | Propia, sin licencia de terceros |
| `park_calm.wav`, `park_wave.wav` y `park_boss.wav` | Patio en el parque: Parque | Propia, sin licencia de terceros |
| `countryside_calm.wav`, `countryside_wave.wav` y `countryside_boss.wav` | Patio al atardecer: Campo | Propia, sin licencia de terceros |
| `night_calm.wav`, `night_wave.wav` y `night_boss.wav` | Patio de noche: Modo infinito | Propia, sin licencia de terceros |

| Efecto (`Audio/Effects`) | Cuándo suena | Licencia |
|---|---|---|
| `button.wav` | Pulsar un botón | Propia, sin licencia de terceros |
| `place_cat.wav` | Colocar un gato | Propia, sin licencia de terceros |
| `upgrade.wav` | Mejorar | Propia, sin licencia de terceros |
| `sell.wav` | Vender | Propia, sin licencia de terceros |
| `denied.wav` | No se puede | Propia, sin licencia de terceros |
| `meow.wav` | Maullido al colocarlo | Propia, sin licencia de terceros |
| `scratch.wav` | Zarpazo del básico | Propia, sin licencia de terceros |
| `throw.wav` | Piedra o corcho | Propia, sin licencia de terceros |
| `stain.wav` | Mancha del enfermo | Propia, sin licencia de terceros |
| `splash.wav` | Salpicadura del flotador | Propia, sin licencia de terceros |
| `bowling_ball.wav` | Bola del Bolos | Propia, sin licencia de terceros |
| `laser.wav` | Puntero Láser | Propia, sin licencia de terceros |
| `mouse_weakened.wav` | Ratón debilitado | Propia, sin licencia de terceros |
| `bird_weakened.wav` | Pájaro debilitado | Propia, sin licencia de terceros |
| `enemy_escaped.wav` | Una presa llega a la comida | Propia, sin licencia de terceros |
| `wave_start.wav` | Empieza la oleada | Propia, sin licencia de terceros |
| `wave_cleared.wav` | Oleada superada | Propia, sin licencia de terceros |
| `boss.wav` | Aparece el jefe | Propia, sin licencia de terceros |
| `ability.wav` | Habilidad activa | Propia, sin licencia de terceros |
| `cat_asleep.wav` | Un gato se duerme solo. Si lo distrae el coche teledirigido, no suena | Propia, sin licencia de terceros |
| `new_cat.wav` | Gato nuevo | Propia, sin licencia de terceros |
| `phase_cleared.wav` | Fase superada | Propia, sin licencia de terceros |
| `defeat.wav` | Derrota | Propia, sin licencia de terceros |
| `kite_attack.wav` | Ataque del Cometa | Propia, sin licencia de terceros |
| `surf_attack.wav` | Ataque del Surfista | Propia, sin licencia de terceros |
| `ufo_attack.wav` | Ataque del OVNI | Propia, sin licencia de terceros |
| `stone_hit.wav` | Golpe de la piedra o el corcho | Propia, sin licencia de terceros |
| `ball_hit.wav` | Choque de la bola de Bolos | Propia, sin licencia de terceros |
| `boss_weakened.wav` | Jefe debilitado | Propia, sin licencia de terceros |
| `wolf_howl.wav` | Aullido del lobo | Propia, sin licencia de terceros |
| `crow_fly.wav` | Vuelo del cuervo | Propia, sin licencia de terceros |
| `umbrella_open.wav` | Paraguas que se abre | Propia, sin licencia de terceros |
| `net_catch.wav` | Red de la perrera | Propia, sin licencia de terceros |
| `toy_car_horn.wav` | Claxon del coche teledirigido | Propia, sin licencia de terceros |
| `danger.wav` | Alarma de derrota cercana | Propia, sin licencia de terceros |
| `countdown.wav` | Cuenta atrás de la oleada | Propia, sin licencia de terceros |
| `victory.wav` | Victoria final | Propia, sin licencia de terceros |
| `ability_hunt.wav` | Caza | Propia, sin licencia de terceros |
| `ability_bombardment.wav` | Bombardeo | Propia, sin licencia de terceros |
| `ability_bile.wav` | Bilis | Propia, sin licencia de terceros |
| `ability_big_wave.wav` | Gran ola | Propia, sin licencia de terceros |
| `ability_strike.wav` | Pleno | Propia, sin licencia de terceros |
| `ability_red_dot.wav` | Punto rojo | Propia, sin licencia de terceros |
| `ability_concert.wav` | Concierto | Propia, sin licencia de terceros |
| `ability_whirl.wav` | Torbellino | Propia, sin licencia de terceros |
| `ability_party.wav` | Fiesta en la playa | Propia, sin licencia de terceros |
| `ability_mothership.wav` | Nave nodriza | Propia, sin licencia de terceros |
| `vacuum_hum.wav` | Zumbido del robot aspirador | Propia, sin licencia de terceros |
| `poodle_dash.wav` | Acelerón del caniche | Propia, sin licencia de terceros |
| `mop_push.wav` | Fregona que mueve a un gato | Propia, sin licencia de terceros |
| `truck_bag.wav` | Bolsa del camión de la basura | Propia, sin licencia de terceros |
| `parcel_drop.wav` | Paquete del repartidor | Propia, sin licencia de terceros |
| `loud_car_beat.wav` | Ritmo del coche con música | Propia, sin licencia de terceros |
| `kid_laugh.wav` | Risa del niño | Propia, sin licencia de terceros |
| `bulldog_bark.wav` | Ladrido del bulldog | Propia, sin licencia de terceros |
| `scarecrow_whisper.wav` | Susurro del espantapájaros | Propia, sin licencia de terceros |
| `tractor_engine.wav` | Motor del tractor | Propia, sin licencia de terceros |
| `bear_eat.wav` | Oso que come | Propia, sin licencia de terceros |
| `bear_drops_pot.wav` | Oso que pierde el tarro | Propia, sin licencia de terceros |
| `coat_open.wav` | Gabardina que se abre | Propia, sin licencia de terceros |
| `pigeon_coo.wav` | Arrullo de las palomas | Propia, sin licencia de terceros |
| `hamster_roll.wav` | Bola del hámster rodando | Propia, sin licencia de terceros |
| `duck_quack.wav` | Graznido del pato | Propia, sin licencia de terceros |
| `vole_dig.wav` | Topillo que se entierra | Propia, sin licencia de terceros |
| `vole_surface.wav` | Topillo que sale | Propia, sin licencia de terceros |
| `egg_laid.wav` | Huevo que se pone | Propia, sin licencia de terceros |
| `egg_hatch.wav` | Huevo que se abre | Propia, sin licencia de terceros |
| `enemy_new.wav` | Enemigo nuevo | Propia, sin licencia de terceros |
| `prop_move.wav` | Mover un obstáculo | Propia, sin licencia de terceros |
| `shop_open.wav` | Abrir la tienda | Propia, sin licencia de terceros |
| `shop_close.wav` | Cerrar la tienda | Propia, sin licencia de terceros |
| `upgrade_ready.wav` | Mejora lista para canjear | Propia, sin licencia de terceros |
| `record.wav` | Récord nuevo | Propia, sin licencia de terceros |

Los 50 últimos, desde `kite_attack.wav`, y los ambientes son de la 0.8.1.

| Ambiente (`Audio/Ambient`) | Fase y contenido | Licencia |
|---|---|---|
| `ambient_house.wav` | Casa: reloj y nevera | Propia, sin licencia de terceros |
| `ambient_street.wav` | Calle: tráfico lejano | Propia, sin licencia de terceros |
| `ambient_park.wav` | Parque: agua y hojas | Propia, sin licencia de terceros |
| `ambient_countryside.wav` | Campo: viento | Propia, sin licencia de terceros |
| `ambient_night.wav` | Campo de noche: búhos y grillos | Propia, sin licencia de terceros |

Si se añade un sonido de terceros, su autoría, su origen y su licencia se anotan aquí. Debe ser gratuito y permitir el uso comercial.

## Ajustar las tropas y los mapas

En `balance.json`:

- `troops`: además de daño, velocidad y alcance, `target` elige el objetivo (`first`, el más adelantado; `nearest`, el más cercano; `all`, todos), `onWater` la limita al agua y `reachesHigh` le permite alcanzar a los pájaros que vuelan alto. `slow` y `slowTime` ralentizan, y los campos `stain` definen la mancha.
- `minDifficulty` y `maxDifficulty` de cada fase: rango de dificultad. Un mapa que queda fuera se descarta y se genera otro.
- `minLength` y `maxLength` de cada fase: longitud mínima y máxima del camino.
- `scenery` de cada fase: qué obstáculos (`props`) y cuántos, cuántos lagos, la probabilidad de que haya un río (`riverChance`) y el mínimo de casillas útiles para el gato flotador (`minWaterSpots`). El `id` de cada obstáculo es el que tiene su prefab en `Catalog`.
- `run.propMoveWaves`: oleadas de cada fase en las que se puede mover un obstáculo.
- `run.autoStartDelay`: segundos sin tocar nada con los que una fase empieza sola, si hay algún gato.
- `distraction` de cada fase: en cuántas oleadas se distraen gatos (`minWaves` y `maxWaves`), desde cuál (`firstWave`), qué parte de la oleada ha salido ya (`minMoment` y `maxMoment`) y cuántos pueden estar distraídos a la vez (`maxCats`).
- `run.generation`: versión de los mapas, las oleadas y las distracciones, que cada seed lleva dentro de su código, sin que se vea (`RunSeed`, en `Core`). Como mucho, 127. Súbela al cambiar algo que dé otra partida con la misma seed. Una prueba avisa.
- Para una fase con un mapa siempre igual, usa `route`, una lista de esquinas, con `water` y `props`:
  - `water`: rectángulos de agua, desde su casilla inferior izquierda.
  - `props`: obstáculos, con su `id` y su casilla.

### Dificultad de un mapa

Es 50 con los valores habituales (`usualLength`, `usualHidden` y `usualFold`, en `run.difficulty`), y cambia así:

| Cambio en el mapa | Puntos |
|---|---|
| Una casilla menos de camino | +1,4 |
| Los obstáculos tapan un 10 % más del camino | +1,5 |
| Un gato bien colocado alcanza un 1 % menos del camino, porque da menos vueltas | +1,4 |

Los pesos salen de simular 240 mapas con los enemigos de la Calle y buscar cuánta vida pueden tener los enemigos antes de que escape uno de cada diez. En otros 200 mapas, la correlación entre la dificultad calculada y esa vida fue de 0,86. Un punto equivale a cerca de un 0,8 % de vida. Con los enemigos del Campo la fórmula acierta bastante menos, porque pesan más el jefe y los pocos gatos al máximo.

## Ajustar los escenarios

En `scenery.json`, dentro de cada fase. Las coordenadas son casillas, con el centro de la casilla en los números enteros:

- `tint` y `tintAlpha`: color y opacidad de la sombra de fuera de la cuadrícula.
- `waterEdge`, `waterShore`, `waterDeep`, `waterMid` y `waterHighlight`: colores de las capas del agua, de abajo arriba. Lo que crece cada una está en `Water Layers`, en el componente `Board View`.
- `details`: dibujos repartidos al azar por el suelo. `count` son los intentos, `margin` la distancia mínima al camino y al agua, y `turned` los gira. `fixedDetails` son los que van siempre en el mismo sitio.
- `roadsideSprite` y `roadsideChance`: lo que crece junto al camino. `crossings` pone pasos de cebra.
- `surroundings`: adornos de fuera de la cuadrícula. Los que pisan el camino o el agua no salen.
- `otherLooks`: otros dibujos para un obstáculo, con su probabilidad.

El azar de los escenarios sale del número del mapa, pero con una secuencia propia: cambiar este archivo no cambia los mapas ni obliga a subir `run.generation`.

## Ajustar las mejoras

En `balance.json`, dentro de cada tropa:

- `experiencePerAttack`: puntos por ataque de un gato sin mejoras. En cada mejora, `experience` son los puntos por ataque desde que se compra.
- `experienceWithTwo`, `experienceWithMore` y `experienceFloor`: parte de esos puntos que gana cada gato cuando hay dos en el mapa, lo que se multiplica por cada gato más y el mínimo.
- `experienceCosts`: puntos que cuesta canjear una mejora de cada tier, del 1 al 5.
- `branchCosts`: ramas que cuestan más o menos que eso. `share` multiplica el coste de sus mejoras: con 0,85 cuestan un 15 % menos.
- `upgrades`: cada mejora tiene su `tier`, su `branch` (`a`, `b`, `c` o vacío en los tiers 1 y 2), su precio (`cost`) y los valores que cambia (`changes`). `textKey` es el código de su descripción, que recibe esos valores en orden. Su dibujo se asigna en el prefab del gato, en `Upgrades`, con el tier y la rama como `id` (`3a`).

Una rama sin mejoras saldría en el juego como «Próximamente». Las habilidades activas están en `abilities`, y `run.sellShare` es la parte del gasto que devuelve una venta.

## Ajustar el movimiento

En `movement.json`, una entrada por dibujo. `id` es el nombre del sprite o su principio: `mouse` vale también para `mouse_fast`, y `bird_high` manda sobre `bird`. Las posiciones son píxeles del dibujo de 256 × 256, desde la esquina superior izquierda.

- `stride`: casillas que recorre en dos pasos. Con menos, mueve las patas más deprisa.
- `ground` y `legTop`: altura del suelo y de donde acaban las patas. Lo de arriba sube y baja.
- `bounce`, `hop`, `rattle`, `hover` y `breath`: píxeles que bota al andar, salta, traquetea, flota y respira. `rock`: grados que se balancea.
- `parts`: las partes que se mueven solas, cada una dentro de una elipse (`x`, `y`, `rx`, `ry`). `px` y `py` son el punto sobre el que gira, `turn`, los grados, y `dx` y `dy`, los píxeles que se desplaza. `kind` puede ser `leg`, `nod`, `sway`, `wing`, `eye`, `head`, `ear` o `arm`; `Motion.cs` explica cada uno.

Lo demás se ajusta en el Inspector: el salto al debilitarse y el golpe, en el prefab `Enemy`; el ataque, el rebote y las zetas, en `Cat`; el candado, en `Shop card`.

Para verlo sin abrir Unity, con Playwright y Chromium:

```
dotnet run -c Release --project Tools/CoreTests -- --motion /tmp/poses.json
node Design/Animaciones/Fuentes/preview.js /tmp/poses.json /tmp/fotogramas 3 256 mouse wolf basic_cat:asleep=basic_cat+basic_cat_lids
```

## Ajustar las escenas de la historia

**Los dibujos,** en el Inspector: abre el prefab de la escena, en `Resources/Story`. Se ven todas las viñetas con cada cosa en su sitio, antes de moverse. Lo que se mueve lleva el componente `Story Motion`: qué movimiento hace, los segundos que tarda y los que lleva ya de ventaja al empezar. La página mide 1600 × 900.

**Los tiempos, los sonidos y los movimientos,** en `story.json`:

- `continueAt` y `closeAt`: cuándo sale «Continuar...» y cuándo se cierra sola la escena, en segundos.
- `panelGap` y `panelTime`: segundos entre viñetas y los que tarda en entrar cada una.
- `scenes`: `moment` dice cuándo sale: `run`, al empezar una partida; `phase`, antes de la fase `phase`; `endless`, antes del modo infinito; `menu`, al volver al menú tras ganar. En `sounds`, el segundo (`at`), el archivo, el volumen y el tono de cada efecto, en orden.
- `motions`: el recorrido de cada movimiento, en posiciones (`keys`) de 0 a 1. `x` e `y` son unidades de la página, `turn`, grados, y `alpha`, la opacidad. `alternate` va y vuelve, `once` se queda al final y `hold` salta sin pasos intermedios. `ease` es el `cubic-bezier` de CSS.

Si aún se oye el final del jefe, de la fase o de la partida, el mapa sigue a la vista hasta que casi termina. Esos segundos son `Heard`, en cada efecto de `Game Sound`.

La caja de «Continuar...» y los fundidos están en `Story`, dentro de `Canvas`.

Para ver sin Unity cómo quedan en el segundo 6,5, con Playwright y Chromium:

```
node Design/Cinematicas/Fuentes/preview.js /tmp/fotogramas 6.5
```

## Ajustar el tutorial

- **Los textos y lo que señala cada paso:** en el Inspector, `Pages`, en el objeto `Tutorial` de `Canvas`. Cada paso tiene el código de su texto y, si señala algo de la interfaz, qué es. Lo del mapa y la tienda lo busca el juego. Ahí están también el marco, la flecha y el recuadro del gato.
- **El mapa y las oleadas:** `tutorial`, en `balance.json`. `line` es la fila de ratones de cada oleada, en orden: vacío es el normal, y `fast` y `tough`, sus variantes. `health` multiplica su vida. `watched` son los ratones que hay que debilitar antes de enseñar la mejora, y `leastRoad`, las casillas de camino que tiene que alcanzar un gato para poder colocarlo.
- **La frase de cada gato en la tienda:** es su `detailKey`, en `balance.json`, y su recuadro, `Shop tip`, dentro de `HUD`.

Para volver a verlo como la primera vez, borra el progreso, como explica «Progreso guardado», o usa el botón amarillo que lo reinicia.

## Ajustar el sonido

En el objeto `Sound` de la escena `Main`:

- **`Game Sound`:** en `Sounds`, el archivo y el volumen de cada efecto, si varía de tono, cada cuánto se puede repetir y si suena siempre. En las listas siguientes, qué efecto tiene cada gato, habilidad o enemigo, por su `id`: `Attacks` al atacar, `Hits` al dar en un enemigo, `Abilities` al usar la habilidad, `Weakened` al debilitarse, `Appeared` al salir, `Shrugged Off` cuando algo le resbala y `Shoves` cuando un jefe mueve a un gato. Debajo, las esperas y los límites para que no sature. El que no aparece no suena.
- **`Music Player`:** la música del menú, la duración de los fundidos, la velocidad con el jefe, cuánto baja en pausa y los pulsos por minuto de cada música. El nombre de cada archivo es el `id` de la fase, seguido de `_calm`, `_wave` o `_boss`.
- **`Loop Player`:** los sonidos que siguen mientras un enemigo está en el mapa, y cómo cambian.
- **`Ambient Player`:** el volumen del ambiente, sus fundidos y cuánto baja en pausa. Cada archivo se llama `ambient_` y el `id` de la fase.

Un botón nuevo suena si lleva el componente `Button Sound`. Los que salen de `Text button` ya lo tienen. Los dos volúmenes de Ajustes son `Volumes`, dentro del prefab `Dialog`.

## Compilar la versión web

Hace falta el módulo «Web Build Support» de Unity, que se añade desde Unity Hub.

- **En el editor:** menú «King of the Street > Build web version».
- **Sin abrirlo**, desde la carpeta del proyecto y con el editor cerrado: `Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KingOfTheStreet.Editor.WebBuild.Build -logFile web.log`

Deja el juego en `Builds/Web` y, al lado, `king-of-the-street-web.zip`, que es lo que se sube a itch.io. En su página hay que marcar ese archivo como jugable en el navegador, y activar «Mobile friendly», en horizontal, y el botón de pantalla completa. No funciona abriendo `index.html` con doble clic: necesita un servidor.

La primera vez tarda bastante, porque Unity convierte todos los dibujos y sonidos. Para volver a compilar la de Windows hay que cambiar de plataforma en «Build Profiles».

## El servidor de las partidas

Está en `Server` y guarda el progreso de quien elige un nombre, como explica «Partida en el servidor», en [CLAUDE.md](CLAUDE.md). Funciona en el plan gratuito de Cloudflare, con Workers y su base de datos D1. Cada día admite 100.000 preguntas y 100.000 filas escritas; si se pasan, el juego sigue con la partida del dispositivo y lo vuelve a intentar.

Hace falta Node.js 22 o posterior. Desde la carpeta `Server`:

| Orden | Qué hace |
|---|---|
| `npm install` | Descarga las herramientas, solo la primera vez |
| `npm test` | Prueba el servidor en el ordenador, con una base de datos que se borra al terminar |
| `npm run dev` | Lo pone en marcha en el ordenador, en `http://localhost:8787` |
| `npm run dev:event 30` | Lo mismo, con un evento abierto durante 30 minutos, para probarlo |
| `npx wrangler login` | Entra en la cuenta de Cloudflare, con el navegador |
| `npm run deploy` | Lo publica. La primera vez crea también la base de datos. Al terminar dice su dirección |

La dirección se escribe en `Assets/KingOfTheStreet/Resources/Data/server.json`, sin barra al final, y hay que volver a compilar el juego. No es secreta. Si está vacía, el juego funciona sin servidor. La de ahora es `https://king-of-the-street.tsolerdeveloper.workers.dev`, en la cuenta de Tomás. No se cambia, porque los juegos ya descargados dejarían de encontrar el servidor.

Para comprobar las reglas del juego contra un servidor en marcha: `dotnet run --project Tools/CoreTests -- --server http://localhost:8787`. Crea un jugador de prueba.

### Probar los eventos

No hace falta tocar el servidor publicado ni la partida propia:

1. En la carpeta `Server`, `npm install` y después `npm run dev:event 30`. El evento dura los minutos que se digan.
2. Abre el juego de Windows desde una consola, en su carpeta: `& ".\King of the Street.exe" -server http://localhost:8787`. Así usa ese servidor y una partida aparte, `progress-test.json`, que empieza de cero.
3. Elige un nombre, juega el evento y espera a que termine. Al volver a abrir el juego, o la pantalla «Evento», llega el premio.

Cada vez que se arranca `dev:event` empieza un evento nuevo. Los jugadores de prueba se guardan en `Server/.wrangler`, que se puede borrar. Sin `-server`, el juego usa siempre el servidor publicado. La versión web no tiene esta opción.

**En la web de pruebas de itch.io**, también desde el móvil, se usa el servidor publicado, pero en una zona aparte: sus direcciones empiezan por `/test` y sus tablas, por `test_`. Tiene sus propios jugadores, ranking y eventos, así que no toca los de verdad. Abre un evento cada 2 horas, a las horas pares de España en invierno, que dura 1 hora y 50 minutos. Da los mismos gatos que el primero de `EVENTS`, con una seed fija que no es la del evento de verdad.

Esa versión se compila en el editor con «King of the Street > Build web test version» o «Build Windows test version», o sin abrirlo con `-executeMethod KingOfTheStreet.Editor.TestBuild.Web` y `TestBuild.Windows`. Deja `Builds/WebTest`, `king-of-the-street-web-test.zip` y `Builds/WindowsTest`. Guarda la partida aparte, porque itch.io comparte lo guardado entre todos los juegos web, y enseña «pruebas» en amarillo junto al número de versión. Nada de eso entra en las compilaciones normales. Esa compilación no se sube nunca a la página oficial.

### Añadir un evento

1. Dibuja el aspecto: una entrada en `SKINS`, en `Design/Gatos/Fuentes/skins.js`, y su prefab en `Resources/Skins`, copiado del que hay.
2. Añádelo a `skins`, en `balance.json`, con su nombre en los 4 idiomas, y a una edición nueva de `ShortSave`.
3. Elige los gatos y las mejoras con el simulador. Cada gato va con la última mejora de cada rama, y las anteriores se dan por incluidas:
   - `dotnet run -c Release --project Tools/CoreTests -- --event "basic_cat 4a 4b,laser_cat 5a" --find 50` prueba 50 seeds al azar y dice cuántas veces se gana en cada una, de 10.
   - Con `--seed` y una de ellas, en vez de `--find 50`, dice hasta dónde llega cada forma de jugar.
4. Añade el evento a `EVENTS`, en `Server/src/events.js`, con el número siguiente, las horas de España, la `generation` de ese momento y los gatos. Cambiar la fecha del que aún no ha empezado es editar su línea.
5. Deja la seed elegida en la tabla `events` de la base de datos, con el número del evento, antes de que empiece. No se escribe en el repositorio, que es público. Si no hay ninguna, el servidor sortea una.
6. Publica el servidor y la versión nueva del juego antes de que empiece.

### Quitar a un jugador del ranking

Se hace en `https://king-of-the-street.tsolerdeveloper.workers.dev/admin`, sin programar. Antes hay que poner una contraseña, una sola vez:

1. En el panel de Cloudflare, abre «Workers & Pages» y después `king-of-the-street`.
2. En «Settings > Variables and Secrets», añade un secreto («Secret») llamado `ADMIN_PASSWORD`, con una contraseña de al menos 12 caracteres, y publícalo con «Deploy».
3. Abre la página. Pide un usuario, que puede ser cualquiera, y esa contraseña.

Cada jugador tiene un botón «Quitar». Los anónimos salen con su número, sin el nombre. Su partida no se borra, y el botón pasa a ser «Volver a admitir». Sin la contraseña puesta, la página no existe. La contraseña no se escribe nunca en el repositorio, que es público.

## Progreso guardado

En la versión web se guarda en el navegador, como explica «Versión web y móvil», en [CLAUDE.md](CLAUDE.md). En Windows:

La experiencia, las mejoras canjeadas, los gatos encontrados, las victorias, el récord del modo infinito, las estadísticas, los enemigos y jefes ya vistos, las escenas de la historia ya vistas, si se ha visto el tutorial, lo del ranking y los aspectos se guardan en `progress.json`, en la carpeta [persistentDataPath](https://docs.unity3d.com/ScriptReference/Application-persistentDataPath.html) de Unity. Para empezar de cero, borra ese archivo y `progress.json.bak`.

## Ajustar las oleadas

Cada oleada se genera al empezar, con la semilla de la partida. Todo se configura en `balance.json`:

- `enemies`: los enemigos y los jefes. `nameKey` es el código de su nombre, que sale en las estadísticas.
  - `detailKey`: el código de la frase del aviso de la primera vez. Sin él, un enemigo común no tiene aviso.
  - `points`: lo que gasta de los puntos de la oleada. Si falta, 1.
  - `flock` y `flockGap`: cuántos salen juntos, contando como una aparición, y los segundos entre ellos.
  - `neverVariant`: nunca lleva variante.
  - `insideEnemy`, `inside` e `insideGap`: qué enemigo sale de él al debilitarlo, cuántos y con cuántas casillas entre ellos.
  - `rollSpeed` y `rollTime`: la velocidad que alcanza rodando y los segundos que tarda. Un golpe lo devuelve a `speed`.
  - `slippery`: no se le puede ralentizar ni mojar.
  - `burrowLength` y `burrowFree`: las casillas que va bajo tierra y las últimas del camino en las que nunca está enterrado.
  - `eggEnemy`, `eggTime`, `eggFrom` y `eggTo`: qué enemigo sale de su huevo, a los cuántos segundos, y entre qué partes del camino lo pone (con 0,25, al 25 %).
  - `dashes`, `dashSpeed`, `dashTime` y `dashFree`: cuántos acelerones da un jefe, por cuánto multiplican su velocidad, sus segundos y las últimas casillas del camino en las que no da ninguno.
  - `shoveChance`: probabilidad de que mueva a cada gato pegado al camino.
  - `sleepShare` y `sleepCats`: parte de los gatos que distrae como mucho, y cuántos a la vez.
  - `bagEvery`, `bagEnemy`, `minBag`, `maxBag` y `bagGap`: cada cuántas casillas suelta una bolsa, qué enemigo sale de ella, cuántos y con qué segundos entre ellos.
  - `parcelEvery`, `parcelTime` y `maxParcels`: cada cuántas casillas deja un paquete, sus segundos y cuántos puede haber a la vez.
  - `noiseRange` y `noise`: a qué distancia frena a los gatos, en casillas, y cuánto: con 0,4 atacan un 40 % más lento.
  - `umbrellas`, `umbrellaTime`, `umbrellaFree`, `umbrellaSlow` y `umbrellaBounce`: cuántas veces abre el paraguas, sus segundos, las últimas casillas en las que no lo abre, cuánto frena al jefe y la probabilidad de que rebote un ataque.
  - `flights`, `flightTime` y `flightFree`: cuántas veces alza el vuelo, sus segundos y las últimas casillas en las que no vuela.
  - `greetings`, `greetFrom`, `greetFree` y `greetSkips`: a cuántos gatos saluda como mucho, a qué distancia empieza la carrerilla, las últimas casillas en las que no saluda y los gatos que no le interesan, además de los de agua. La velocidad de la carrerilla es `dashSpeed`.
  - `rageSpeed`: velocidad que alcanza cuando casi no le queda vida.
  - `catches` y `catchTime`: a cuántos gatos se lleva en la red y los segundos que pasa cada uno en ella.
  - `howls`, `howlTime`, `howlFree`, `howlHaste` y `howlHasteTime`: cuántas veces se para a aullar, sus segundos, las últimas casillas en las que no aúlla, cuánto corren más los demás (con 0,3, un 30 %) y durante cuántos segundos.
  - `silenceRange`: a qué distancia bloquea las habilidades de los gatos, en casillas.
  - `dustRadius`, `dustTime`, `dustLoss`, `dustLeast` y `dustFar`: hasta dónde llega el polvo a cada lado de por donde pasa, sus segundos, las casillas de alcance que resta, el alcance que deja como mínimo y el que les queda a los gatos que alcanzan todo el mapa.
  - `meals`, `mealTime`, `mealFree` y `mealHealth`: cuántas veces se para a comer, sus segundos, las últimas casillas en las que no come y la parte de su vida que recupera cada vez.
  - `potDamage` y `potHaste`: la parte de su vida que hay que quitarle en una comida para que pierda el tarro, y cuánto corre más sin él.
- `variants`: tipos especiales de enemigo, con su nombre (`nameKey`), que recibe el del enemigo, y multiplicadores de vida (`health`), velocidad (`speed`) y tamaño (`size`). Su dibujo se asigna en el prefab del enemigo, en `Variants`. Con `enemies`, solo la tienen esos enemigos; con `fliesHigh`, vuela alto.
- `patterns`: formas de salir de un grupo, con su tamaño, el tiempo entre enemigos (`gap`) y la pausa posterior (`pause`).
- `enemies` de cada fase: sus enemigos comunes y con qué frecuencia sale cada uno.
- `mix` de cada fase: de qué fases son los enemigos que salen en ella, y qué parte (`share`) es de cada una. Solo los de la propia fase llevan variante; en el modo infinito, todos.
- `highShare` de cada fase: qué parte de las variantes de los pájaros vuela alto.
- `waves` de cada fase: `points` limita cuántos enemigos salen, `health` multiplica su vida y `variantChance` es la probabilidad de que un enemigo sea especial y `variantPower` multiplica lo que gana la variante.
- `reward` de cada oleada: Felipesos que da superarla.
- `boostLevel` de cada fase y `boost` de cada oleada: los gatos con al menos `boostLevel` mejoras multiplican su daño por `boost`. Los demás hacen su daño normal, así que todo golpe quita vida.
- `bosses` de cada fase: jefes que pueden cerrar la última oleada. Si el jefe llega a la comida, se pierde la partida.

El modo infinito está en `endless`. Sus oleadas no se escriben una a una: salen de `firstWave`.

- `phase`: su mapa y sus enemigos, con los mismos campos que una fase.
- `morePoints`: puntos que se suman en cada oleada. No hay tope.
- `healthGrowth` e `intervalGrowth`: lo que se multiplican, de una oleada a la siguiente, la vida y el tiempo entre enemigos.
- `jumpEvery`: cada cuántas oleadas hay un salto, que se mantiene en las siguientes. En cada uno, `jumpPoints` multiplica los puntos y `jumpInterval`, el tiempo entre enemigos, para que salgan más juntos y no solo durante más rato.
- `escapeFactor`: por cuánto se multiplica lo que suma cada presa escapada.
- `bossEvery`, `lateBossFrom` y `lateBossEvery`: cada cuántas oleadas sale un jefe, hasta cuál, y cada cuántas desde ahí. Se elige entre los de todas las fases. `bossHealth` multiplica su vida.
- `bossVariantChance`, `moreBossVariants` y `maxBossVariants`: probabilidad de que el primer jefe salga con variante, lo que sube con cada jefe y su máximo.
- `naps`: cómo se duermen los gatos. `maxShare` es la parte que puede estar dormida a la vez; `minMoments` y `maxMoments`, cuántas veces seguidas se duerme alguno, con `minGap` a `maxGap` segundos entre ellas; `minRest` y `maxRest`, los segundos de descanso. Cada `wavesPerMoment` oleadas hay una vez más. `catRest` son los segundos que pasan desde que un gato se despierta hasta que puede volver a dormirse.

## Probar las reglas sin Unity

Hace falta el SDK de .NET 8 o posterior.

```
dotnet run --project Tools/CoreTests
dotnet run -c Release --project Tools/CoreTests -- --balance
dotnet run -c Release --project Tools/CoreTests -- --balance "All four"
dotnet run -c Release --project Tools/CoreTests -- --experience
dotnet run -c Release --project Tools/CoreTests -- --maps
dotnet run -c Release --project Tools/CoreTests -- --bosses
dotnet run -c Release --project Tools/CoreTests -- --bosses --phase 2 --runs 100
dotnet run -c Release --project Tools/CoreTests -- --bosses --phase 3 --no-limit --cats 7 --only "careless cells|good cells"
dotnet run -c Release --project Tools/CoreTests -- --only Crow
dotnet run -c Release --project Tools/CoreTests -- --career
dotnet run -c Release --project Tools/CoreTests -- --endless
dotnet run -c Release --project Tools/CoreTests -- --new-cats
dotnet run -c Release --project Tools/CoreTests -- --phases
dotnet run -c Release --project Tools/CoreTests -- --experience --with-new-cats
dotnet run -c Release --project Tools/CoreTests -- --tutorial
dotnet run -c Release --project Tools/CoreTests -- --ranking --runs 20
dotnet run -c Release --project Tools/CoreTests -- --limits
```

El primero pasa las pruebas. El segundo juega partidas completas con distintas formas de jugar para valorar el equilibrio. El tercero, solo las formas cuyo nombre contiene ese texto. El cuarto dice cuántas partidas hacen falta para completar la primera rama y todas las ramas de cada gato, mejorando y repitiendo gatos. El quinto resume 1.000 mapas de cada fase y dibuja los primeros. El sexto juega la Casa muchas veces con cada uno de sus jefes, para compararlos. El séptimo hace lo mismo con otra fase y otro número de partidas. El octavo, con otro número de gatos, solo con esas formas de jugar y sin perder por nada que no sea ese jefe. El noveno pasa solo las pruebas cuyo nombre contiene ese texto. El décimo juega 60 partidas seguidas desde cero, para ver hasta dónde se llega en cada una y cuándo se desbloquean las mejoras. El undécimo dice hasta qué oleada del modo infinito llegan las partidas que ganan, y cuánto duran. El duodécimo cuenta con que el jugador ya ha encontrado los gatos nuevos, y dice cuántas partidas se ganan al añadir cada uno. El decimotercero juega cada fase por separado con las mejoras que pide y con un nivel menos; dice cuántas veces se supera, y qué sale en cada oleada: enemigos, variantes, los que vuelan alto y dinero. Admite `--phase` y `--runs`. El decimocuarto dice cuántas partidas piden las ramas de los gatos nuevos. El decimoquinto juega el tutorial con uno y con dos gatos sin mejorar en cada sitio posible, y dice cuántos ratones escapan. El decimosexto compara lo que pesan en el ranking los enemigos y el dinero. El último escribe en `Server/src/limits.js` lo máximo que puede dar cada oleada, con lo que el servidor rechaza los resultados imposibles: hay que repetirlo al cambiar los enemigos, las oleadas o el dinero.
