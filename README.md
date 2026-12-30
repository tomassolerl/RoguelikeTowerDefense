# King of the Street

Tower defense con elementos roguelike: gatos que defienden su comida de ratones y pájaros. Proyecto de Unity 6.7 LTS en 2D.

## Jugar en el editor

Abre `Assets/KingOfTheStreet/Scenes/Main.unity` y pulsa Play.

| Entrada | Acción |
|---|---|
| Arrastrar con el clic izquierdo | Colocar un gato desde la tienda |
| Arrastrar un gato dormido | Moverlo a otra casilla, para que se despierte y vuelva a atacar |
| Arrastrar un obstáculo | Moverlo a una casilla de al lado, en las oleadas 3 y 7 de cada fase. Late mientras se puede, y las casillas donde cabe se pintan de verde |
| Clic derecho | Cancelar el arrastre |
| Clic en un gato | Abrir su panel: valores, mejoras, venta y habilidad activa. También se ve su alcance. En rojo, el camino que le tapa la decoración |
| U o botón de mejoras | Árbol de mejoras del gato elegido |
| D o botón de vender | Vender el gato elegido |
| Rueda | Zoom |
| Espacio o botón de velocidad | Lento, rápido y parado |
| T o botón de tienda | Mostrar u ocultar la tienda |
| Escape o botón de pausa | Menú de pausa |

### Botones de desarrollo

Abajo a la derecha hay siete botones para probar el juego: dormir a un gato al azar, sin contar el límite de la fase, generar otro mapa, repetir un mapa, desbloquear las mejoras en esa partida, sin tocar la experiencia guardada, ir a la oleada 10, saltar de fase y sumar 10000 Felipesos.

Abajo a la izquierda se ve la dificultad del mapa, con el rango de la fase, la longitud del camino, cuánto tapan los obstáculos y cuánto se pliega.

Los dos botones de mapa empiezan de nuevo la fase actual y devuelven lo gastado en gatos. «Repetir mapa» muestra el número del mapa actual. Para repetir otro, escribe su número en `Map To Repeat`, en el componente `Dev Tools` del objeto `Development`, dentro de `Canvas`; con 0 repite el actual. También se puede cambiar con el juego en marcha. Cada número da un mapa distinto en cada fase, y la consola anota todos los que salen.

En la pantalla de mejoras hay otros tres, que solo afectan al tipo de gato que se está viendo: dos suman 1000 y 500.000 de experiencia, y el tercero la deja a 0 y vuelve a bloquear sus mejoras canjeadas. Los tres cambian el progreso guardado. Los gatos que ya están en el mapa conservan lo que han comprado.

Todos estos botones solo se ven en el editor y en las compilaciones con **Development Build** marcado.

## Estructura

Todo está en `Assets/KingOfTheStreet`:

- `Core`: reglas del juego en C# puro, sin Unity.
- `Scenes/Main.unity`: la única escena, con la cámara, el tablero y el Canvas con todas las pantallas.
- `Prefabs`: gatos, enemigos, casillas, proyectiles, tarjetas y botones.
- `Game`: los componentes de la escena y de los prefabs.
- `Resources/Data/balance.json`: tropas, enemigos, mapas, oleadas y economía.
- `Resources/Data/scenery.json`: cómo se decora el mapa de cada fase. No cambia las reglas.
- `Resources/Texts`: un archivo por idioma. El código pide cada texto con `Texts.Get("menu.jugar")`.
- `Resources/Sprites`: dibujos hechos para este proyecto. La escena y los prefabs los usan directamente. Los de los escenarios están en `Scenery` y los de la interfaz, en `Interface`. Sus originales en SVG están en `Design/Graficos/Fuentes`.
- `Fonts`: las tipografías, con su licencia. Son los únicos recursos de terceros.

## Editar la escena y los prefabs

Los tamaños, colores, posiciones y dibujos se cambian en el Inspector, con el juego parado.

- **Pantallas:** están dentro de `Canvas`. Casi todas se guardan desactivadas: marca la casilla que hay junto a su nombre para verlas y editarlas, y desmarca `Menu` si las tapa. No importa cómo las dejes, porque el juego siempre empieza por el logo y el menú.
- **Gatos y enemigos:** `Prefabs/Cats` y `Prefabs/Enemies`. Lo que cambies en `Cat` o en `Enemy` pasa a todos los suyos. Cada gato tiene su dibujo base en el Sprite Renderer y uno por mejora en `Upgrades`; cada enemigo, uno por variante en `Variants`. El tamaño es la escala del prefab. El ovillo y las tres zetas del gato dormido son `Yarn` y `Sleep`, dentro de `Cat`; los dos se guardan desactivados.
- **Tarjetas y botones:** `Prefabs/Interface`. El juego crea al empezar las tarjetas de la tienda y las pestañas de las mejoras, una por tropa de `balance.json`. Las tarjetas del árbol de mejoras sí están en la escena.
  - `Text button` es el botón normal. `Red button` (acción principal), `Green button` (mejorar, canjear y comprar) y `Blue button` (copiar la seed) son variantes suyas: lo que cambies en `Text button` pasa a las tres, salvo el dibujo, la letra y la altura.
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

| Recurso | Autoría | Licencia |
|---|---|---|
| Lilita One (`LilitaOne-Regular.ttf`) | Juan Montoreano | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/LilitaOne-OFL.txt) |
| Nunito ExtraBold (`Nunito-ExtraBold.ttf`) | The Nunito Project Authors | [SIL Open Font License 1.1](Assets/KingOfTheStreet/Fonts/Nunito-OFL.txt) |

Vienen de [Google Fonts](https://github.com/google/fonts). Nunito se publica como fuente variable, que el texto de Unity no admite: este archivo es su peso 800. La licencia permite el uso comercial dentro del juego, pero no vender las fuentes por separado, y su texto debe acompañarlas.

## Ajustar las tropas y los mapas

En `balance.json`:

- `troops`: además de daño, velocidad y alcance, `target` elige el objetivo (`first`, el más adelantado; `nearest`, el más cercano; `all`, todos), `onWater` la limita al agua y `reachesHigh` le permite alcanzar a los pájaros que vuelan alto. `slow` y `slowTime` ralentizan, y los campos `stain` definen la mancha.
- `minDifficulty` y `maxDifficulty` de cada fase: rango de dificultad. Un mapa que queda fuera se descarta y se genera otro.
- `minLength` y `maxLength` de cada fase: longitud mínima y máxima del camino.
- `scenery` de cada fase: qué obstáculos (`props`) y cuántos, cuántos lagos, la probabilidad de que haya un río (`riverChance`) y el mínimo de casillas útiles para el gato flotador (`minWaterSpots`). El `id` de cada obstáculo es el que tiene su prefab en `Catalog`.
- `run.propMoveWaves`: oleadas de cada fase en las que se puede mover un obstáculo.
- `distraction` de cada fase: en cuántas oleadas se distraen gatos (`minWaves` y `maxWaves`), desde cuál (`firstWave`), qué parte de la oleada ha salido ya (`minMoment` y `maxMoment`) y cuántos pueden estar distraídos a la vez (`maxCats`).
- `run.generation`: versión de los mapas, las oleadas y las distracciones, que cada seed lleva delante. Súbela al cambiar algo que dé otra partida con la misma seed. Una prueba avisa.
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
- `upgrades`: cada mejora tiene su `tier`, su `branch` (`a`, `b`, `c` o vacío en los tiers 1 y 2), su precio (`cost`) y los valores que cambia (`changes`). `textKey` es el código de su descripción, que recibe esos valores en orden. Su dibujo se asigna en el prefab del gato, en `Upgrades`, con el tier y la rama como `id` (`3a`).

Una rama sin mejoras sale en el juego como «Próximamente». Las habilidades activas están en `abilities`, y `run.sellShare` es la parte del gasto que devuelve una venta.

## Progreso guardado

La experiencia se guarda en `progress.json`, en la carpeta [persistentDataPath](https://docs.unity3d.com/ScriptReference/Application-persistentDataPath.html) de Unity. Para empezar de cero, borra ese archivo y `progress.json.bak`.

## Ajustar las oleadas

Cada oleada se genera al empezar, con la semilla de la partida. Todo se configura en `balance.json`:

- `variants`: tipos especiales de enemigo, con multiplicadores de vida (`health`), velocidad (`speed`) y tamaño (`size`). Su dibujo se asigna en el prefab del enemigo, en `Variants`. Con `enemy`, solo la tiene ese enemigo; con `fliesHigh`, vuela alto.
- `patterns`: formas de salir de un grupo, con su tamaño, el tiempo entre enemigos (`gap`) y la pausa posterior (`pause`).
- `enemies` de cada fase: qué enemigos comunes salen y con qué frecuencia.
- `waves` de cada fase: `points` limita cuántos enemigos salen, `health` multiplica su vida y `variantChance` es la probabilidad de que un enemigo sea especial y `variantPower` multiplica lo que gana la variante.
- `reward` de cada oleada: Felipesos que da superarla.
- `boostLevel` de cada fase y `boost` de cada oleada: los gatos con al menos `boostLevel` mejoras multiplican su daño por `boost`. Los demás hacen su daño normal, así que todo golpe quita vida.
- `bosses` de cada fase: jefes que pueden cerrar la última oleada. Si el jefe llega a la comida, se pierde la partida.

## Probar las reglas sin Unity

Hace falta el SDK de .NET 8 o posterior.

```
dotnet run --project Tools/CoreTests
dotnet run -c Release --project Tools/CoreTests -- --balance
dotnet run -c Release --project Tools/CoreTests -- --balance "All four"
dotnet run -c Release --project Tools/CoreTests -- --experience
dotnet run -c Release --project Tools/CoreTests -- --maps
dotnet run -c Release --project Tools/CoreTests -- --career
```

El primero pasa las pruebas. El segundo juega partidas completas con distintas formas de jugar para valorar el equilibrio. El tercero, solo las formas cuyo nombre contiene ese texto. El cuarto dice cuántas partidas hacen falta para completar la primera rama y todas las ramas de cada gato, mejorando y repitiendo gatos. El quinto resume 1.000 mapas de cada fase y dibuja los primeros. El sexto juega 60 partidas seguidas desde cero, para ver hasta dónde se llega en cada una y cuándo se desbloquean las mejoras.
