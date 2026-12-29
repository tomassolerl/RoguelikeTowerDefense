# King of the Street

Tower defense con elementos roguelike: gatos que defienden su comida de ratones y pájaros. Proyecto de Unity 6.7 LTS en 2D.

## Jugar en el editor

Abre `Assets/KingOfTheStreet/Scenes/Main.unity` y pulsa Play.

| Entrada | Acción |
|---|---|
| Arrastrar con el clic izquierdo | Colocar un gato desde la tienda |
| Clic derecho | Cancelar el arrastre |
| Clic en un gato | Abrir su panel: valores, mejoras, venta y habilidad activa. También se ve su alcance. En rojo, el camino que le tapa la decoración |
| U o botón de mejoras | Árbol de mejoras del gato elegido |
| D o botón de vender | Vender el gato elegido |
| Rueda | Zoom |
| Espacio o botón de velocidad | Lento, rápido y parado |
| T o botón de tienda | Mostrar u ocultar la tienda |
| Escape o botón de pausa | Menú de pausa |

### Botones de desarrollo

A la derecha de la tienda hay seis botones para probar el juego: generar otro mapa, repetir un mapa, desbloquear las mejoras en esa partida, sin tocar la experiencia guardada, ir a la oleada 10, saltar de fase y sumar 10000 Felipesos.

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
- `Resources/Texts`: un archivo por idioma. El código pide cada texto con `Texts.Get("menu.jugar")`.
- `Resources/Sprites`: dibujos provisionales, hechos para este proyecto. La escena y los prefabs los usan directamente.

## Editar la escena y los prefabs

Los tamaños, colores, posiciones y dibujos se cambian en el Inspector, con el juego parado.

- **Pantallas:** están dentro de `Canvas`. Casi todas se guardan desactivadas: marca la casilla que hay junto a su nombre para verlas y editarlas, y desmarca `Menu` si las tapa. No importa cómo las dejes, porque el juego siempre empieza por el logo y el menú.
- **Gatos y enemigos:** `Prefabs/Cats` y `Prefabs/Enemies`. Lo que cambies en `Cat` o en `Enemy` pasa a todos los suyos. Cada gato tiene su dibujo base en el Sprite Renderer y uno por mejora en `Upgrades`; cada enemigo, uno por variante en `Variants`. El tamaño es la escala del prefab.
- **Tarjetas y botones:** `Prefabs/Interface`. El juego crea al empezar las tarjetas de la tienda y las pestañas de las mejoras, una por tropa de `balance.json`. Las tarjetas del árbol de mejoras sí están en la escena.
- **Casillas:** se crean en cada fase dentro de `Board/Map`. El suelo y el camino de cada fase se eligen en el componente `Catalog` del objeto `Game`.
- **Textos:** el componente `Localized Text` guarda el código del texto. Lo que se lee en el editor es solo una muestra: el juego lo cambia por el texto de `Resources/Texts`.
- **Botones:** su `On Click` llama a los métodos de `GameRoot`.

El componente `Catalog` relaciona cada `id` de `balance.json` con su prefab. Una tropa, un enemigo, una decoración, un proyectil o una fase nuevos se añaden también ahí.

## Ajustar las tropas y los mapas

En `balance.json`:

- `troops`: además de daño, velocidad y alcance, `target` elige el objetivo (`first`, el más adelantado; `nearest`, el más cercano; `all`, todos), `onWater` la limita al agua y `reachesHigh` le permite alcanzar a los pájaros que vuelan alto. `slow` y `slowTime` ralentizan, y los campos `stain` definen la mancha.
- `minLength` y `maxLength` de cada fase: longitud mínima y máxima del camino, que se genera al azar. Con `route`, una lista de esquinas, la fase usa siempre ese camino.
- `water` de cada fase: rectángulos de agua, desde su casilla inferior izquierda.
- `props` de cada fase: decoración que tapa la visión. La que cae sobre el camino no se coloca. `id` es el que tiene su prefab en `Catalog`.

## Ajustar las mejoras

En `balance.json`, dentro de cada tropa:

- `experiencePerAttack`: puntos por ataque de un gato sin mejoras. En cada mejora, `experience` son los puntos por ataque desde que se compra.
- `experienceWithTwo`, `experienceWithMore` y `experienceFloor`: parte de esos puntos que gana cada gato cuando hay dos en el mapa, lo que se multiplica por cada gato más y el mínimo.
- `experienceTotal`: puntos que cuesta canjear la última mejora de una rama. Si es x elevado a 5, la del tier n cuesta x elevado a n.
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

## Probar las reglas sin Unity

Hace falta el SDK de .NET 8 o posterior.

```
dotnet run --project Tools/CoreTests
dotnet run -c Release --project Tools/CoreTests -- --balance
dotnet run -c Release --project Tools/CoreTests -- --balance "All four"
dotnet run -c Release --project Tools/CoreTests -- --experience
```

El primero pasa las pruebas. El segundo juega partidas completas con distintas formas de jugar para valorar el equilibrio. El tercero, solo las formas cuyo nombre contiene ese texto. El cuarto dice cuántas partidas hacen falta para completar la primera rama y todas las ramas de cada gato, mejorando y repitiendo gatos.
