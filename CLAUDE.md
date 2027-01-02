# King of the Street

Tower defense con elementos roguelike: gatos que defienden su comida de ratones y pájaros. Estilo cartoon, para todos los públicos.

- **Fuente del diseño:** el GDD de Tomás (versión 0.0.3). Las referencias `§` de este archivo apuntan a sus secciones.
- **Quién decide:** Tomás. Si este archivo y el GDD no coinciden, pregúntale.
- **Estado:** la 0.1.0, la 0.2.0, la 0.3.0, la 0.4.0, la 0.4.1, la 0.5.0, la 0.6.0, la 0.6.5, la 0.7.0, la 0.7.1, la 0.7.2, la 0.7.3, la 0.7.4, la 0.7.5, la 0.8.0, la 0.8.1, la 0.8.5, la 0.8.6, la 0.9.0, la 1.0, la 1.1, la 1.2, la 1.2.1, la 1.3 y la 1.4 están terminadas. Tomás cerró la 1.0 y la publicó en itch.io el 31/12/2026, y ese mismo día cerró la 1.1, la versión web, que entró en `main` con el PR 50. El 01/01/2027 cerró la 1.2, el servidor de las partidas, que entró en `main` con el PR 51, y publicó en itch.io la web y la de Windows. Ese mismo día pidió, probó, cerró y publicó en itch.io la 1.2.1, la pestaña de habilidades, que entró en `main` con el PR 52. También ese día pidió la 1.3, el ranking global, y el 02/01/2027 la probó, la cerró y autorizó publicarla en itch.io; entró en `main` con el PR 53 y es pública desde ese día. Después pidió un cambio sin subir de versión, los jugadores anónimos del ranking, que entró en `main` con el PR 54: el 02/01/2027 lo probó, lo dio por bueno y autorizó publicarlo. Esa misma noche pidió la 1.4, los eventos con aspectos para los gatos, y aprobó su diseño y el primer aspecto. El 02/01/2027 la probó en la web de pruebas, la dio por buena y autorizó publicarla en itch.io. Está en el PR 56, y el servidor publicado es el suyo desde ese día. Los valores de equilibrio siguen siendo provisionales.

## Líneas rojas

No se cruzan sin permiso explícito de Tomás. Si una tarea obliga a cruzar una, para y pregunta.

Origen: **[GDD]** sale del documento; **[Tomás]** la definió él; **[Aceptada]** la sugirió Claude y Tomás la aceptó el 29/12/2026. Una línea roja nueva que sugiera Claude se marca **[Propuesta]** hasta que Tomás la acepte.

### Diseño

1. **Nada que supere PEGI 7.** Sin sangre, crueldad ni violencia realista. Los enemigos y los jefes no mueren: se debilitan, al estilo de Pokémon. Donde este archivo dice «eliminar», significa debilitar. [GDD §2.6; lo de debilitar, Tomás]
2. **La ambientación no cambia:** las tropas son gatos, los enemigos comunes son ratones y pájaros, y el estilo es cartoon. [GDD §2.4]
3. **Las reglas básicas de la partida no se tocan:** 4 fases de 10 oleadas, jefe en la última oleada de cada fase, derrota con 100 presas escapadas o si el jefe llega a la meta, y modo libre al terminar la fase 4. [GDD §2.1; lo del jefe, Tomás]
4. **La cámara no rota.** Ángulo fijo, mapa completo visible y solo zoom. [GDD §2.5]
5. **Todo se puede hacer solo con el ratón.** Las teclas son atajos, para no cerrar la puerta a la versión táctil. [GDD §2.2 y §5]
6. **No se inventa diseño.** Lo que figure en «Pendiente de decidir» se pregunta. Si hace falta un valor para avanzar, se marca como provisional y se avisa. [Aceptada]
7. **Bloons TD6 es solo una referencia de estilo.** No se copian sus gráficos, sonidos, nombres, textos ni mapas. [Aceptada]
8. **Sin anuncios, micropagos ni recogida de datos del jugador.** Excepción, decidida por Tomás el 01/01/2027: el servidor de la 1.2 guarda el progreso con el nombre que elige el jugador, y nada más. El ranking de la 1.3, que también decidió Tomás, enseña a los demás hasta dónde ha llegado y sus puntos, y su nombre solo si el jugador acepta; si no, sale como «Anónimo» y un número. Los eventos de la 1.4 enseñan lo mismo, del mismo modo. [Aceptada]

### Técnica y forma de trabajar

9. **No se adelantan versiones de la hoja de ruta.** Cada tarea se ciñe a la versión en curso. [Aceptada]
10. **Nada se sube directamente a `main`.** Todo entra por pull request, y solo Tomás lo fusiona. Excepción, decidida por Tomás el 31/12/2026: los recursos de diseño, como dibujos y sonidos, se pueden subir directamente a `main`, en `Design`. El código y las reglas siguen entrando por pull request. [Aceptada]
11. **No se da por probado lo que no se ha ejecutado.** El entorno en la nube no tiene el editor de Unity: cada pull request dice qué se probó y qué debe comprobar Tomás en el editor. [Aceptada]
12. **No se cambia la versión de Unity ni se añaden paquetes o assets de terceros sin preguntar.** Todo recurso externo necesita una licencia que permita uso comercial, anotada en el repositorio. [Aceptada]
13. **No se pierde el progreso del jugador.** Un cambio en el formato de guardado incluye la migración de las partidas anteriores. [Aceptada]
14. **Los valores de equilibrio no van escritos en el código.** Daño, vida, precios y oleadas viven en archivos de datos. [Aceptada]
15. **El juego está en inglés, español de España, chino simplificado y japonés, y ningún texto visible va escrito en el código.** Se guardan en un archivo por idioma y se cargan por su código, como explica «Textos» en la sección Técnica. [Idiomas: GDD §2.7; el método, Tomás]
16. **Sin contraseñas, claves ni datos personales en el repositorio.** Es público. [Aceptada]

## El juego

### Partida (§2.1, §3.2)

| Fase | Zona | Novedad del mapa | Jefes (se elige uno al azar) |
|---|---|---|---|
| 1 | Casa | Plano, pocos obstáculos | Robot aspirador, caniche, fregona, coche teledirigido |
| 2 | Calle | Decoración que tapa la visión | Camión de la basura, repartidor, coche con música, peatón con paraguas |
| 3 | Parque | Elementos naturales, como agua, y algunos obstáculos | Cuervo, niño, bulldog, señor de la perrera |
| 4 | Campo | Decoración y elementos naturales | Lobo, espantapájaros, tractor, oso goloso |
| Libre | Campo de noche | Mapa nuevo, oleadas infinitas | Sin definir |

- Todos los enemigos siguen la misma ruta. Cada uno que llega al final suma una presa escapada. Si llega el jefe de la fase, se pierde la partida al momento; lo decidió Tomás el 30/12/2026.
- La dificultad de una fase arranca donde terminó la anterior.
- Hay una escena al empezar cada partida, otra en cada cambio de fase y otra al terminar. Cuentan la historia, como explica «Historia».
- Al empezar cada fase, y el modo infinito, se señala por dónde van a salir los enemigos. Pedido por Tomás el 30/12/2026. Provisional: es una flecha roja que se mueve en la primera casilla del camino, apunta hacia donde van y desaparece al empezar la primera oleada.
- Los mapas son procedurales, con restricciones por fase, como explica «Mapas al azar». Los desniveles de §2.1 quedan fuera, de momento. Decidido por Tomás el 29/12/2026.

### Historia (idea original de Tomás, 30/12/2026)

- El jugador es un gato que se escapa de una casa, va por la calle y el parque, y llega al campo.
- El cambio de fase tiene que contar ese viaje, no ser solo un cambio de escena.
- El Gato básico sueña con el campo de una postal. Se escapa de casa con los otros tres gatos iniciales, que viven con él, y se lleva su comedero: por eso los ratones y los pájaros los siguen. Pasan por la calle y el parque, y llegan al campo de la postal. En casa reciben una postal con su huella. Decidido por Tomás el 31/12/2026.

**Escenas (0.8.6, decididas por Tomás el 31/12/2026).** Los diseños están en `Design/Cinematicas`; `historia.html` es la referencia de cómo tienen que quedar.

| Escena | Viñetas | Cuándo |
|---|---|---|
| 1. La postal | 3 | Siempre que se pulsa jugar una partida nueva, antes de que empiece |
| 2. La escapada | 3 | Al pasar a la Calle |
| 3. Un sitio verde | 3 | Al pasar al Parque |
| 4. El último tramo | 2 | Al pasar al Campo |
| 5. La llegada | 3 | Tras ganar, si se elige el modo infinito, antes de cargarlo |
| 6. Una huella | 2 | Tras ganar, si se elige el menú principal, antes de cargarlo |

- Volver al menú en cualquier otro momento, como desde la pausa, al perder o desde el modo infinito, no muestra ninguna.
- Ocupan toda la pantalla y su único texto es «Continuar...». Las viñetas aparecen cada 1,8 segundos, y los movimientos se repiten hasta el cierre, salvo la postal de la escena 6, que cae una vez y se queda en el felpudo.
- «Continuar...» sale a los 5 segundos. Desde entonces, un clic, la barra espaciadora o Escape cierran la escena. A los 15 se cierra sola.
- La primera vez no se puede cerrar antes de los 5 segundos. Las demás se puede omitir desde el principio. La cuenta es de cada escena, se guarda entre partidas y solo suma cuando la escena se cierra.
- Mientras se ve una escena solo suenan sus efectos, con el volumen «Efectos», sin variar de tono. La música y el ambiente se apagan antes y vuelven al terminar, ya con los del sitio al que se llega. `phase_cleared`, `victory` y `boss_weakened` terminan antes.
- Provisional, propuesto por Claude: la partida está parada durante la escena; el aviso de gato nuevo sale después; las escenas salen también con una seed introducida y cuentan como vistas; si la ventana pierde el foco, la escena, sus sonidos y su cuenta se paran juntos; si la pantalla no es 16:9, se ve entera, con azul oscuro alrededor.
- Provisional, propuesto por Claude al montarlas: si aún suena el final de la fase, se ve el mapa parado hasta que se deja de oír, 4 segundos como mucho, y entonces la pantalla se funde a azul oscuro en 0,3 segundos; los demás efectos se apagan en 0,3 segundos; la postal de la escena 6 cae encima del felpudo, y en el visor quedaba debajo; los gatos que no están asustados parpadean.
- El botón amarillo de saltar la fase también muestra la escena.
- **Técnica:** `story.json` dice cuándo sale cada escena, sus tiempos, sus sonidos y el recorrido de cada movimiento. Cada escena es un prefab de `Resources/Story`, con sus dibujos en `Sprites/Story`, y se carga solo al verla. `Story.cs`, en `Core`, decide qué escena toca y lleva la cuenta; `StoryScreen`, en `Canvas`, la enseña. El dibujo y el sonido siguen el mismo reloj.

### Dificultad (decidida por Tomás el 29/12/2026)

- **Fase 1:** pide al menos mejoras de nivel 2. **Fase 2:** una formación amplia de nivel 3. **Fase 3:** lo mismo con nivel 4. **Fase 4:** al menos 3 o 4 gatos al nivel máximo, y aun así debe ser difícil.
- Llenar el mapa de gatos de nivel 2 o 3 no puede bastar para superar la fase 4.
- **Todo ataque impacta y quita vida.** No hay escudos que absorban golpes ni probabilidad de fallo, salvo que un jefe final la aplique durante un rato, mientras esté en pantalla. Decidido por Tomás el 30/12/2026.
- Para premiar las mejoras sin escudo, los enemigos tienen más vida y los gatos con el nivel que pide la fase (2, 3, 4 y 5, en ese orden) hacen más daño. El daño de los demás no se reduce. Es una propuesta de Claude, y el juego no se lo explica al jugador. Con más vida y sin ese daño extra, en las simulaciones ganaban los mapas llenos de gatos de nivel 4 y perdía siempre quien ahorra para el 5.
- Las mejoras de los niveles altos cuestan más Felipesos, y el precio crece con cada nivel. Los niveles bajos se quedan como están.
- El coste en experiencia de los niveles 3 y 4 sube y el del 5 baja, a medio camino entre la 0.3.0 y lo que propuso Claude. El 5 baja más que el punto medio exacto, para que la primera victoria no se retrase; Tomás lo aceptó el 29/12/2026.
- Valores provisionales de ese daño, en veces el normal, de la primera oleada a la última: Casa de 2,25 a 6; Calle de 3 a 5; Parque de 4 a 7; Campo, el normal hasta la oleada 5 y de 1,5 a 15 entre la 6 y la 10.
- El jefe tiene de base 65 de vida; antes, 240. Al perder si se escapa, con más vida no se podía ganar. Provisional.
- **Economía de la fase 4:** hasta la oleada 5, tener un gato al máximo debe ser muy raro. Quien planifica bien llega a unos 4 en las últimas oleadas; con una mala gestión del dinero no se gana o es muy difícil. Decidido por Tomás el 29/12/2026.
- Para lograrlo, con valores provisionales: la mejora 5 cuesta entre 2700 y 3960, superar las oleadas 5 a 9 del Campo da entre 1800 y 2400 Felipesos, y en las últimas salen muchos más enemigos, hasta 96 puntos en la 10.
- En las simulaciones, quien planifica bien tiene 3 gatos al máximo en la oleada 8 y entre 4 y 5 al final, y gana el 29 % de las veces si coloca sin fijarse y el 74 % si coloca bien. Quien nunca ahorra gana el 13 % y el 30 %, y quien compra el primer gato al máximo nada más entrar en el Campo, el 3 % y el 9 %. Sin gatos al máximo no se gana. La primera victoria llega entre las partidas 39 y 49, con una media de 44.
- **Objetivo:** una curva en la que se note la progresión pero que pida tiempo de juego, que siga fresca tras muchas horas y que motive a superar todas las fases.

### Mapas al azar

- Cada fase tiene un rango de dificultad, con mínimo y máximo: unas partidas salen más fáciles que otras, pero siempre se nota el salto de una fase a la siguiente. Decidido por Tomás el 29/12/2026.
- La dificultad de un mapa se mide con la longitud del camino y los tramos tapados: cuanto más corto y más tapado, más difícil. Decidido por Tomás el 29/12/2026.
- También cuentan las vueltas: cuanto más se pliega el camino sobre sí mismo, más tramo alcanza cada gato y más fácil es. Lo propuso Claude y Tomás lo aceptó el 29/12/2026. Los pesos salen de simulaciones, que el README explica, y están en `balance.json`, en `run.difficulty`.
- Rango provisional de dificultad: Casa de 28 a 36, Calle de 37 a 45, Parque de 46 a 54 y Campo de 55 a 63.
- El agua y los obstáculos también cambian en cada mapa. Obstáculos: Casa de 2 a 4, Calle y Campo de 8 a 14, Parque de 4 a 7. Cantidades provisionales.
- El Parque lleva menos obstáculos que la Calle y el Campo, porque ya tiene agua. Decidido por Tomás el 29/12/2026. Son árboles, como los del Campo.
- La Casa lleva algún obstáculo, sin que resulte frustrante. Decidido por Tomás el 29/12/2026. Son un sillón y una planta, dibujados por Claude.
- Longitud del camino en casillas, provisional: Casa de 44 a 56, Calle de 38 a 52, Parque de 32 a 46 y Campo de 26 a 42. Lo que separa las fases es el rango de dificultad.
- El camino no se cruza ni se toca consigo mismo, y puede entrar y salir por cualquier lado. Es una propuesta de Claude.
- Cada mapa sale de un número. La misma fase con el mismo número da el mismo mapa.

### Gatos que se distraen (0.4.1, decidido por Tomás el 29 y el 30/12/2026)

- De vez en cuando, al azar, un gato se distrae y deja de atacar hasta que el jugador lo arrastra a otra casilla libre donde quepa, la que sea. También se puede mover en mitad de una oleada. Los demás gatos no se pueden mover.
- El juego lo cuenta como un gato que se duerme. Decidido por Tomás el 30/12/2026. Desde la 0.8.5 cierra los ojos, agacha la cabeza y respira despacio, con el ovillo al lado y zetas que suben de una en una.
- **Dormido o distraído:** el evento al azar siempre duerme al gato, también en el modo infinito. Los jefes no duermen a nadie: el coche teledirigido, el único que lo hacía, distrae. Las reglas y los límites son los mismos; solo cambia lo que se ve, se lee y se oye. Decidido por Tomás el 31/12/2026.
- Provisional: el gato distraído mira hacia arriba, sigue con la cabeza una nube con el dibujo del jefe y mueve más la cola y las orejas. No lleva ovillo ni zetas, y no suena `cat_asleep`, porque ya suena la bocina del coche.
- El primer gato distraído de cada partida también tiene su aviso, pero no pausa la partida. Decidido por Tomás el 31/12/2026. Provisional: sale en el recuadro de los enemigos nuevos, a la izquierda del mapa, con el título «¡Aviso!», que pidió Tomás; no tapa los clics y se va a los 7 segundos o en cuanto no queda ningún gato distraído.
- El primer gato dormido de cada partida la pone en pausa y muestra un aviso que explica qué le pasa y cómo despertarlo. Al recolocarlo, la partida sigue sola a la velocidad que tenía antes. Los siguientes no avisan ni pausan. Decidido por Tomás el 30/12/2026.
- Pasa en 1 a 6 oleadas por fase, y más en cada fase. A la vez pueden estar distraídos 1 gato en la Casa y la Calle, 2 en el Parque y 3 en el Campo. En el modo libre, cada vez más según el tiempo o la puntuación.
- Provisional: Casa de 1 a 2 oleadas, Calle de 2 a 3, Parque de 3 a 5 y Campo de 4 a 6. Nunca en la primera oleada de la fase, y siempre cuando ha salido entre el 10 y el 70 % de los enemigos.
- Provisional: moverlo es gratis y no reinicia su habilidad activa, que mientras tanto no se puede usar. Al terminar la oleada sigue distraído. Un gato sin otra casilla donde quepa no se distrae.
- La seed decide las oleadas, el momento y cuántos gatos. Cuáles son depende también de los que haya en el mapa.
- En las simulaciones, quien coloca bien y mueve al gato en unos 3 segundos gana el 69 % de las veces, frente al 79 % sin distracciones; si tarda 15 segundos, el 48 %, y si no lo mueve nunca, el 2 %. Colocando sin fijarse, el 30 % con y sin distracciones. La primera victoria llega entre las partidas 42 y 47.

### Obstáculos que se mueven (0.4.1, decidido por Tomás el 29/12/2026)

- El jugador puede mover un obstáculo en la oleada 3 de cada fase y otro en la 7, a una casilla de al lado: las 8 de alrededor, diagonales incluidas. El camino no cambia bajo ningún concepto, de momento.
- Al empezar la cuenta atrás de esas oleadas, la partida se pone en pausa y un aviso, sobre la zona de la tienda, ofrece moverlo o pulsar «Omitir». Sale en las dos oleadas de todas las fases, salvo si ningún obstáculo tiene sitio. Al moverlo u omitirlo, la partida sigue sola a la velocidad que tenía antes. Decidido por Tomás el 30/12/2026.
- Provisional: es gratis y solo va a tierra libre, no al agua ni al camino. Mientras espera, el botón de velocidad no reanuda la partida.
- En las simulaciones apenas cambia las victorias.

### Seed de la partida (decidida por Tomás el 29/12/2026)

- Cada partida nueva tiene una seed, que se ve en el menú de pausa y al terminar. Al introducirla desde el menú principal, la ruta, el agua, los obstáculos y los enemigos de las 4 fases son idénticos, haga lo que haga el jugador.
- Jugar con una seed es practicar: los gatos no ganan experiencia. Las mejoras ya canjeadas se pueden usar.
- El jefe de cada fase y los momentos de su efecto también dependen de la seed, con su propia secuencia. A qué gatos afecta depende también de los que haya en el mapa.
- El jugador la ve y la escribe como un código de 8 números y letras mayúsculas, como `BHTKPM61`. Pedido por Tomás el 31/12/2026; sustituye al formato `13-482913057`.
- Provisional, propuesto por Claude: no usa las letras I, L, O ni U, que se confunden con 1, 0 y V. Al escribirla valen las minúsculas, y la I, la L y la O cuentan como el número al que se parecen. El último carácter detecta los errores al copiarla.
- El código lleva dentro la versión, que no se ve. Si no coincide con la del juego, se avisa y no se juega. La versión es `run.generation`, en `balance.json`: se sube al cambiar los mapas, las oleadas o las distracciones, y una prueba falla si se olvida.

### Economía y progresión (§3.1.1, §4.1)

- **Dinero («Felipesos», nombre definitivo, decidido por Tomás el 31/12/2026):** dura una partida. Se gana al eliminar enemigos (10 cada uno) y al superar oleadas y fases. Paga tropas y mejoras.
- **Experiencia:** es de cada tipo de tropa y se conserva entre partidas. Se ahorra y se gasta en canjear mejoras, que luego se compran con dinero en cada partida.
  - Cada canje abre una sola mejora de una rama. Para abrir otra rama hay que volver a reunir su coste, o se puede ahorrar para la siguiente mejora de la misma. Decidido por Tomás el 29/12/2026.
  - Lo canjeado se conserva para siempre. Las mejoras 1 y 2, comunes, se canjean una sola vez, y siempre hace falta la anterior.
  - Cada ataque suma 1 punto a su tipo. Decidido por Tomás el 29/12/2026. Una ráfaga cuenta como un ataque y las habilidades activas no suman.
  - Los puntos de cada ataque crecen con las mejoras del gato que ataca, y cada gato en el mapa, del tipo que sea, reduce lo que ganan todos. Así compensa más mejorar que repetir gatos. Decidido por Tomás el 29/12/2026.
  - Esa reducción no se muestra ni se explica al jugador. Decidido por Tomás el 29/12/2026.
  - La curva es provisional: en `balance.json`, el campo `experience` de cada mejora son los puntos por ataque, que suben con el tier y suben más en las ramas que atacan menos. Con 2 gatos cada uno gana el 60 %; con 3, el 58 %; con 10, el 46 %; con 50, el 12 %; nunca menos del 2 %.
  - Cada rama pide entre 30 y 50 partidas, la primera y las siguientes por igual. Decidido por Tomás el 29/12/2026; sustituye a los totales del GDD (11⁵ a 14⁵). Los totales se ajustan con `dotnet run -c Release --project Tools/CoreTests -- --experience`.
  - El coste de cada tier está en `experienceCosts`, en `balance.json`, y es provisional.
  - Las ramas más fuertes cuestan más y las más flojas, menos: `branchCosts` multiplica los tiers 3, 4 y 5 de una rama. Básico: B −15 %, C +10 %. Lanza piedras: B +15 %, C −20 %. Enfermo: A +15 %, C −15 %. Puntero Láser: B +15 %, desde la 1.0. Las demás, igual. Salen de 200 partidas simuladas por rama; Tomás los aceptó el 30/12/2026, para depurarlos jugando.
  - Además, el tier 3 del lanza piedras cuesta un 15 % menos y el del enfermo, un 15 % más, en todas sus ramas. Decidido por Tomás el 30/12/2026, también para probarlo.
- **Mejoras:** hasta 5 por tropa colocada. Los tiers 1 y 2 son comunes; en el 3 se elige una rama (A, B o C) y las otras dos se cierran para esa tropa. Sus precios son provisionales.
- **Límite de la mejora 5:** se pueden colocar tantos gatos de un tipo como se quiera, pero solo 1 por rama puede tener la mejora 5. Como mucho hay 3 gatos de cada tipo al máximo, cada uno en una rama. Decidido por Tomás el 31/12/2026. Lo explica «Mejoras de la 1.0».
- En la tarjeta de cada mejora, el coste lleva el icono de experiencia si se canjea para siempre y el de Felipesos si se compra para la partida. Pedido por Tomás el 30/12/2026, tras una prueba con otras personas.
- **Venta:** devuelve el 70 % de lo gastado en la tropa, mejoras incluidas (provisional). Al cambiar de fase se devuelve todo.

### Modo libre (0.5.0, decidido por Tomás el 30/12/2026)

- Al ganar la fase 4 la victoria queda guardada y el jugador elige entre terminar o seguir, en el Campo de noche. Si sigue, recupera lo gastado en gatos, y empieza en pausa para que se prepare a su ritmo.
- Las presas escapadas no vuelven a 0. Cada enemigo que llega a la comida suma 5, en vez de 1, y el límite sigue en 100.
- No hay tope de enemigos: cada oleada trae más, y poco a poco con más vida.
- Cada 5 oleadas, la cantidad de enemigos da un salto claro, que se mantiene en las siguientes. Con 10 u 11 gatos al máximo se debe notar la presión antes de la oleada 16 y hacer falta colocar más. Decidido por Tomás el 30/12/2026.
- Jefe cada 10 oleadas hasta la 50 y, desde ahí, cada 5. Sale al azar entre todos los de todas las fases, con la vida adaptada a la oleada.
- Pueden llegar a estar dormidos a la vez el 75 % de los gatos, pero no se duermen de golpe: a ratos caen 2 juntos, unos segundos después 1, y luego pasan un minuto o dos sin que caiga ninguno.
- El récord es la oleada en la que se pierde.
- No se gana experiencia, igual que al jugar con una seed.
- En el juego se llama «Modo infinito». Su mapa es el Campo de noche: las reglas del mapa del Campo, con dibujos propios.
- El récord se ve en el menú principal, cuando hay uno, y al perder. También se guarda cuántas partidas se han ganado, que todavía no se muestra.
- Provisional: las partidas con seed no cuentan para el récord ni como victorias, y salir al menú sin perder tampoco cuenta para el récord.
- Valores provisionales, en `endless`, en `balance.json`: 40 enemigos en la oleada 1 y 5 más en cada una; cada 5 oleadas, el total se multiplica por 1,5 y el tiempo entre enemigos, por 0,6; la vida sube un 17 % por oleada (un 13 % antes de la 1.0), y empieza en algo más de un tercio de la última del Campo; los jefes tienen el doble de vida que les daría la oleada, y cada una paga 2000 Felipesos, para poder colocar más gatos.
- Provisional: los gatos se duermen en rachas de 2 o 3 momentos, con 3 a 8 segundos entre ellos y 1 o 2 gatos en cada uno. Después descansan de 60 a 120 segundos. Cada 10 oleadas, las rachas tienen un momento más. Solo cuenta el tiempo de oleada.
- Provisional: los obstáculos se mueven solo en las oleadas 3 y 7, como en una fase.
- En las simulaciones, la mitad de quienes llegan colocando bien pierden antes de la oleada 19, a los 15 minutos a velocidad lenta, y uno de cada diez pasa de la 23. Si tardan 15 segundos en mover a los gatos dormidos, la mitad pierde antes de la 16; colocando sin fijarse, antes de la 10. Con el equipo con el que lo probó Tomás, 11 gatos al máximo comprados con el botón de dinero y ninguno más, los primeros escapan hacia la 16 y se pierde hacia la 17. Ninguna partida pasó de la 28, así que no se llega a los jefes cada 5 oleadas; Tomás lo dejó así de momento el 30/12/2026, para revisarlo más adelante. Son cifras de la 0.5.0; las de ahora están en «Mejoras de la 1.0».

### Colección (0.5.0, decidida por Tomás el 29 y el 30/12/2026)

- Sustituye al botón «Mejoras» del menú principal y del de pausa. Muestra una tarjeta por gato, y cada una abre sus ramas. En una partida también se abren desde el propio gato.
- Seis huecos con una silueta y un candado anuncian los gatos que faltan, aunque alguno todavía no exista. Los huecos son `Cat Places`, en `Catalog`, y son los mismos que los de la tienda.

### Gatos nuevos (0.6.0 y 0.6.5, decididos por Tomás el 30/12/2026)

Los seis están en `balance.json`, con las cifras y mejoras que propuso Claude y Tomás aprobó el 30/12/2026. Lo marcado como «Provisional» lo propuso Claude. Lo que falta por decidir está en «Pendiente de decidir». «Zona» es lo mismo que fase.

| Gato | Versión | Zona | Se coloca en | Qué hace | Aspecto |
|---|---|---|---|---|---|
| Bolos | 0.6.0 | 2 | Suelo, pegado al camino | Lanza una bola que rueda por el camino, en contra de los enemigos, y golpea a todos hasta frenarse | Negro y blanco, camisa de bolera, cinta amarilla y bola roja |
| Músico | 0.6.0 | 3 | Suelo | No ataca: los gatos dentro de su alcance atacan más rápido | Tricolor, con cascos morados y guitarra |
| Puntero Láser | 0.6.0 | 3 | Suelo | Ataca a un solo enemigo y su daño sube mientras no cambie de objetivo. Es el especialista en jefes | Amarillo, con bata blanca, gafas rojas y puntero |
| Surfista | 0.6.5 | 3 | Agua | Recorre el agua sobre su tabla y golpea a quien pasa por la orilla | Marrón, con gafas de sol y collar de flores. Base: balsa con sombrilla |
| Cometa | 0.6.5 | 2 | Casilla libre; es volador | El volador sencillo: circuito pequeño y rápido, y araña a los enemigos al pasar | Siamés con bufanda roja, colgado de una cometa. Base: carrete de madera, unido a él por un hilo |
| OVNI | 0.6.5 | 4 | Casilla libre; es volador | El volador caro y potente: levanta con su rayo a varios enemigos, les hace daño y los suelta más atrás | Lila, con antenas, dentro de un platillo. Base: plataforma con antena parabólica |

- **Diseños:** están en `Design/Gatos`. `los-seis.png` los muestra juntos y hay una imagen de cada uno en su zona. `Fuentes/cats.js` tiene los dibujos en SVG, para exportar los sprites; no es código del juego. `Fuentes/upgrades.js` tiene el aspecto de cada mejora de los seis y de las ramas B y C del flotador, dibujado por Claude; `mejoras-0.6.0.png` y `mejoras-0.6.5.png` los muestran.
- Los dibujos de los gatos y los enemigos actuales no cambian.
- **Bolos** solo se puede colocar en una casilla pegada al camino. Provisional: pegada por un lado, no en diagonal. En su imagen está más lejos, pero manda esta regla.
- **Pájaros altos:** de los gatos actuales, solo los alcanza el lanza piedras; de los nuevos, el Puntero Láser, el Cometa y el OVNI. También el flotador con su 3B. Bolos y Surfista, no. Por eso, desde la 0.6.0 el enfermo, su mancha y «Bilis» ya no les afectan.
- El efecto de varios Músicos sobre un mismo gato no se suma.
- Al empezar cada versión, Claude prepara cifras y mejoras, las comprueba con simulaciones y se las enseña a Tomás antes de darlas por buenas.

**Bolos, Puntero Láser y Músico (aprobados por Tomás el 30/12/2026).** Todas las mejoras y sus precios están en `balance.json`.

| | Bolos | Puntero Láser | Músico |
|---|---|---|---|
| Precio | 130 | 140 | 120 |
| Al colocarlo | 4,5 de daño a cada enemigo que toca la bola, cada 2,5 s; rueda 5 casillas | 2,5 de daño cada 0,5 s; sube un 25 % por segundo, hasta 2,5 veces; alcance medio | Los demás atacan un 15 % más rápido; alcance corto |
| 1 | Velocidad 2 s | Daño 4 | 20 % |
| 2 | Daño 5,5 | Alcance largo | Alcance medio |
| 3A | Ralentiza un 30 %, 1 s | 50 % por segundo, hasta 4 veces | 25 % |
| 4A | Daño 6,5 | Daño 7 | 35 % |
| 5A | Ralentiza un 50 %, 2 s; daño 8 | 100 % por segundo, hasta 9 veces | 60 % |
| 3B | 2 bolas | 2 enemigos a la vez | Los demás ganan 0,5 casillas de alcance |
| 4B | Velocidad 1,8 s | Daño 6 | Alcance largo |
| 5B | 3 bolas | 3 enemigos a la vez | Los demás ganan 1,5 casillas y un 35 % de ritmo |
| 3C | Rueda 6 casillas | Hasta 4 veces | Los gatos a su alcance no se duermen ni se distraen |
| 4C | Daño 7 | Daño 8 | 25 % |
| 5C | Activa «Pleno»: una bola recorre todo el camino, con 60 de daño, cada 35 s | Daño 14 y activa «Punto rojo»: el más adelantado retrocede 10 casillas, o 5 si es jefe, cada 25 s | Activa «Concierto»: despierta a todos, que atacan un 60 % más rápido 10 s, cada 45 s |

- Pendiente de revisar jugando: con más tipos de gato en una partida, los actuales tardan más en ganar experiencia. En las simulaciones, al añadir Bolos, el básico pasa de unas 43 partidas por rama a unas 72. De momento los costes se quedan como están.

**Cometa, Surfista y OVNI (aprobados por Tomás el 30/12/2026).** Todas las mejoras y sus precios están en `balance.json`.

| | Cometa | Surfista | OVNI |
|---|---|---|---|
| Precio | 200 | 110 | 320 |
| Al colocarlo | 5 de daño a todos a su alcance (0,75), cada 0,5 s | 6 de daño a todos a su alcance (muy corto), cada 0,6 s | Levanta a los 3 más adelantados a su alcance (1,5), cada 2 s: 18 de daño y 2 casillas atrás |
| Circuito | 4 × 2,8 casillas, a 3,5 por segundo; centro a un alcance medio de la base | Hasta 3 casillas a cada lado de la base, a 2,5 por segundo | 6 × 4,2 casillas, a 2 por segundo; centro a un alcance muy largo de la base |
| 1 | Daño 7 | Velocidad 0,45 s | Velocidad 1,6 s |
| 2 | Velocidad 0,4 s | Daño 8,5 | 4 enemigos |
| 3A | Velocidad 0,3 s; vuela más rápido | Alcance 1,5 | Daño 28 |
| 4A | Daño 9 | Daño 11 | Velocidad 1,2 s |
| 5A | Velocidad 0,2 s; vuela más rápido | Alcance corto; daño 15 | Daño 50 |
| 3B | Alcance 1 | Ralentiza un 30 %, 1,5 s | 6 enemigos; daño 25 |
| 4B | Daño 9 | Daño 14 | 3 casillas atrás; daño 28 |
| 5B | Alcance 1,5; daño 11 | Ralentiza un 50 %, 3 s; daño 27 | 12 enemigos; alcance corto; daño 35 |
| 3C | Daño 10 | Velocidad 0,35 s | Alcance corto |
| 4C | Daño 13 | Daño 15 | Daño 28 |
| 5C | Daño 16 y activa «Torbellino»: vuela y ataca el triple de rápido 8 s, cada 30 s | Daño 29 y activa «Fiesta en la playa»: todos se paran a bailar 4 s, cada 40 s; el jefe va a la mitad | Daño 30 y activa «Nave nodriza»: levanta a todos, con 150 de daño y 5 casillas atrás, cada 45 s |

- En las simulaciones, los tres juntos y bien colocados ganan el 96 % de las veces. Tomás lo dejó así de momento el 30/12/2026, porque desbloquearlos es un premio al esfuerzo.

**Gatos que se mueven (Cometa, Surfista y OVNI)**

- En la casilla donde se colocan queda una base fija. Para mejorar o vender se pulsa la base, nunca el gato en movimiento.
- El gato recorre un circuito cerrado y ataca a los enemigos que entran en su alcance, que se mueve con él.
- Los voladores solo se colocan en una casilla libre: un obstáculo lo impide. Vuelan por encima de cualquier obstáculo, y los obstáculos no les tapan la visión.
- Los voladores son bastante más caros que los gatos actuales.
- El Surfista se coloca en el agua, así que en las zonas 1 y 2 no se usa. Usa solo el agua unida a su base: en un lago pequeño da vueltas más cortas, y en un río va y vuelve.
- En los voladores, el jugador elige el centro de la ruta dentro del alcance de la base, y el gato se mueve alrededor de ese punto. Lo puede cambiar siempre que quiera, gratis.
- Provisional: si la ruta se sale del mapa, se desplaza hacia dentro.
- También se duermen. El gato vuelve a su base, duerme allí con el ovillo y las zetas, y se despierta al arrastrar la base a otra casilla.
- El OVNI solo hace daño a los jefes, sin levantarlos.
- Provisional: el circuito de los voladores es una elipse, de altura 0,7 veces su anchura (`circuitHeight`). El Surfista va pegado a la orilla.
- Provisional: al arrastrar la base a otra casilla, el centro de la ruta se mueve con ella.
- Provisional: al seleccionar un volador se ven su circuito, con trazos blancos, y su centro, con un tirador redondo. El centro se cambia arrastrando el tirador; si se pulsa sin arrastrar, se selecciona lo que haya debajo.
- Las bases, el hilo, el rayo, el chorro y las marcas del circuito son prefabs de `Prefabs/Board`.
- Provisional: entre oleadas siguen dando vueltas. Un Músico les ayuda si alcanza su base.
- Provisional: el OVNI no vuelve a levantar al mismo enemigo hasta pasados unos segundos, ni lo echa atrás más de la mitad de lo que avanza entre dos veces, para que ninguno se quede para siempre en el camino.

**Desbloqueo**

- Cada vez que el jugador entra en la zona 2, 3 o 4 hay una sola tirada, con 1 posibilidad entre 20. Si sale, se desbloquea al azar uno de los gatos que falten en esa zona.
- Si no ha salido en las 19 primeras entradas, en la 20 sale seguro. La cuenta es de cada zona y vuelve a empezar tras cada desbloqueo. Conseguir los tres de la zona 3 puede pedir hasta 60 entradas. Decidido por Tomás el 31/12/2026, para que enganche más; antes era 1 entre 50, y seguro en la 31.
- Mientras un gato no exista en el juego, no entra en la tirada. Entrar en una zona sin gatos por desbloquear no suma para la 20. Con todos desbloqueados no hay tirada ni aviso.
- La tirada usa su propio azar: no puede cambiar los mapas ni las oleadas de una seed.
- Los desbloqueos y las cuentas se guardan entre partidas, con la migración del progreso anterior.
- Las reglas ya están en `Core`, con `unlockChance` y `unlockEntries` en `balance.json`. La zona de cada gato es `unlockPhase`, en su tropa.
- En una partida con una seed introducida por el jugador no se puede desbloquear ningún gato. Las partidas normales, aunque también tengan su seed, sí cuentan.
- Provisional: con una seed introducida no se hace la tirada, y entrar en una zona tampoco suma para llegar a la 20.
- Provisional: con una seed introducida se pueden usar los gatos ya desbloqueados, igual que las mejoras ya canjeadas. Los que falten siguen con su candado.
- Una prueba comprueba que, con una seed introducida, no cambian ni los desbloqueos ni las cuentas guardadas.

**Aviso de gato nuevo**

- Cuando la tirada desbloquea un gato, un aviso lo anuncia. Se cierra haciendo clic en cualquier sitio.
- Al cerrarlo, el candado de ese gato en la tienda se rompe y aparece su tarjeta. El gato queda en la tienda para siempre y se puede comprar ya en esa partida. En la Colección también aparece desbloqueado.
- El candado tiembla, se parte en dos mitades que caen y aparece el gato (0.8.5). Provisional: si la tienda está cerrada, se abre para que se vea.
- Provisional: sale al entrar en la zona, después de la animación de cambio de fase y antes de la primera oleada.
- Provisional: la partida se pausa mientras está abierto y después sigue a la velocidad que tenía, como con el aviso del primer gato dormido.
- Provisional: contiene el título «¡Nuevo gato!», el dibujo del gato, su nombre, una frase sobre lo que hace y, en pequeño, «Haz clic para continuar». Usa las piezas de interfaz que ya existen.
- Provisional: el clic solo cierra el aviso, sin pulsar lo que haya debajo, y no cuenta durante el primer medio segundo.
- Provisional: el desbloqueo se guarda en el momento de la tirada, no al cerrar el aviso.

**Tienda (0.6.0)**

- Ocupa todo el ancho de la pantalla, con las tarjetas más pequeñas, para que quepan los 10 gatos.
- Desde el principio se ven 6 candados, para que el jugador sepa que le faltan gatos. Los que aún no existan en el juego llevan «Próximamente».
- Provisional: cada candado corresponde siempre al mismo gato.
- Al pasar el ratón por la tarjeta de un gato, una frase dice qué hace (0.9.0). Aprobado por Tomás el 31/12/2026.
- Los huecos con candado de la Colección van de acuerdo con los de la tienda: los dos salen de `Cat Places`, en `Catalog`, que son 10. Un gato que ya está en `balance.json` pero no se ha encontrado dice «Por desbloquear»; uno que aún no está, «Próximamente».

**Experiencia del Músico**

- Como no ataca, gana una parte de los puntos que ganan los gatos a los que afecta, ya con sus mejoras y con la reducción por número de gatos.
- El reparto no tiene saltos al cambiar el número de gatos afectados, y es acorde con lo que ganan los demás tipos. Sustituye a los porcentajes de 80, 50 y 15 %, con los que 5 gatos iguales daban 2,5 veces lo que gana uno, y 6, solo 0,9.
- Provisional: gana la media de los puntos de los gatos afectados. Con 1 gato, el 100 % de lo suyo; con 2, el 50 % de cada uno; con 5, el 20 %; con 10, el 10 %.
- Es un extra: los demás gatos no pierden experiencia.

**Ramas B y C del flotador (0.6.5).** Aprobadas por Tomás el 30/12/2026. Los precios son los de la rama A: 140, 320 y 2700.

- **B, Pistola de agua:** el 3B da alcance medio y alcanza a los pájaros altos; el 4B, daño 10; el 5B, un chorro a presión, de 1 casilla de ancho y 12 de daño, que atraviesa a todos los que estén en línea.
- **C, Remojón:** el 3C moja al enemigo, que recibe un 20 % más de daño de todos los gatos durante 3 segundos; el 4C moja durante 5 segundos, con un 30 % más de daño, y sube su daño a 9; el 5C activa «Gran ola», que recorre el camino hacia atrás, hace 60 de daño, moja a todos y los empuja 4 casillas, o 1 al jefe, cada 40 s. No alcanza a los pájaros altos.

### Jefes (de la 0.7.1 a la 0.7.4, decididos por Tomás el 30/12/2026)

- Cada fase tiene 4 jefes, 16 en total, con un efecto propio cada uno. El robot aspirador solo sale en la Casa.
- El cazador que el GDD pone como ejemplo queda fuera, por PEGI 7. Decidido por Tomás el 30/12/2026.
- Los diseños están en `Design/Jefes`. `Fuentes/bosses.js` tiene los dibujos en SVG, y `Fuentes/variants.js`, la sartén y la cinta de sus variantes, que dibujó Claude y Tomás aceptó el 30/12/2026; `variantes.png` las muestra. No son código del juego. El dibujo normal del robot aspirador no cambia.

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Robot aspirador | 65 | 0,65 | Ninguno más: es el más lento y el que tiene más vida |
| Caniche | 46 | 0,8 | 2 acelerones de 0,5 segundos, a 6 veces su velocidad: unas 2,4 casillas cada uno |
| Fregona | 49 | 0,8 | A cada gato pegado al camino por el que pasa, un 25 % de probabilidad de moverlo a otra casilla pegada al camino |
| Coche teledirigido | 48 | 0,8 | Distrae hasta a la mitad de los gatos en juego mientras recorre el camino |

- **Vida:** Tomás propuso 52 para los tres nuevos, como valor provisional. Con esa vida, en las simulaciones más ajustadas (5 gatos de nivel 2, colocados sin fijarse) se superaba la fase el 97 % de las veces con el robot, el 68 % con el caniche, el 88 % con la fregona y el 82 % con el coche. Claude la bajó a 46, 49 y 48, y pasa a ser el 97, 85, 93 y 88 %. Tomás aceptó esas cifras el 30/12/2026.
- Quien juega con más gatos supera la fase entre el 98 y el 100 % de las veces con cualquiera de los cuatro. Si nunca mueve a los gatos dormidos, el coche es claramente el más difícil: 60 %, frente al 79 a 83 % de los demás.
- **Caniche:** un acelerón en cada mitad del camino y ninguno en las 5 últimas casillas. Los momentos salen de la seed. Lo que lo ralentiza frena también el acelerón. Deja copias suyas que se desvanecen.
- **Fregona:** hace una sola tirada por gato, la primera vez que pasa a su lado. «Pegado» es por un lado, no en diagonal. El gato va a la casilla libre más cercana donde quepa; si no hay ninguna, se queda. Los de agua solo se mueven por el agua, y los que tienen base se mueven con ella, con su circuito. No reinicia la habilidad activa, y un gato dormido sigue dormido.
- **Coche:** los distrae de 1 en 1 o de 2 en 2, repartidos por el camino. La mitad se redondea hacia abajo. En todo su recorrido no distrae a más de la mitad, aunque el jugador los vaya moviendo, y los que ya estaban dormidos cuentan para esa mitad. Este límite sustituye al máximo de gatos dormidos de la fase.
- **Cuántas veces se duerme un gato:** en las 4 fases, una vez por oleada como mucho, se duerma solo o lo distraiga el coche. En el modo infinito, puede volver a dormirse 60 segundos después de despertarse, en tiempo de partida. El jugador no lo ve ni se le explica.
- **Modo infinito:** los jefes nuevos entran en el sorteo. Solo aquí pueden salir con variante, la de más vida o la de más velocidad, con la misma probabilidad. Es del 20 % en el primer jefe y sube 10 puntos con cada uno, hasta el 60 %. Ninguno vuela alto. En las estadísticas, las variantes de un jefe cuentan juntas.
- **Aviso:** la primera vez que el jugador ve a cada jefe, un aviso con su dibujo, su nombre y lo que hace pausa la partida. Se cierra con un clic y no vuelve a salir. Usa el mismo panel que el de gato nuevo. También sale en las partidas con una seed introducida.
- Las cifras están en `enemies` y `endless`, en `balance.json`. `BossPlan` calcula dónde actúa cada uno.
- En las simulaciones, el modo infinito dura lo mismo que antes de estos cambios colocando bien, y algo menos colocando sin fijarse, con muy pocas partidas. Ninguna llegó a la oleada 20, así que los jefes con variante no se han podido medir.

**Jefes de la Calle (0.7.2, decididos por Tomás el 30/12/2026).** Sale uno de los cuatro, según la seed; el robot aspirador ya no sale en la Calle.

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Camión de la basura | 60 | 0,65 | Cada 10 casillas suelta una bolsa, de la que salen 2 o 3 ratones |
| Repartidor | 42 | 1 | Cada 6 casillas deja un paquete junto al camino, que tapa la visión 8 segundos |
| Coche con música | 45 | 0,8 | Los gatos a 2 casillas o menos atacan un 40 % más lento |
| Peatón con paraguas | 56 | 0,85 | Abre el paraguas 3 veces, 3 segundos cada una: rebotan la mitad de los ataques |

- **Cifras:** en el encargo de Tomás, el camión iba a 0,7, el coche tenía 52 de vida y el peatón, 48. Con ellas, colocando 6 gatos de nivel 3 en buenas casillas, se superaba la Calle el 13 % de las veces con el camión, el 40 % con el repartidor, el 20 % con el coche y el 70 % con el peatón. Con las de la tabla, el 34, 39, 47 y 40 %. Con 9 gatos colocados sin fijarse, el 84, 82, 79 y 81 %, y sin límite de gatos, alrededor del 95 % con los cuatro. Tomás las aceptó el 30/12/2026, tras probarlas, y pidió que el peatón fuera algo más rápido y que se notara más cuánto lo frena el paraguas: pasa de 0,8 a 0,85 de velocidad y del 15 al 30 % de freno.
- El robot aspirador, en esos mismos casos, se superaba el 92, 99 y 100 % de las veces, así que los cuatro son más difíciles que los de la Casa. Las simulaciones de cada jefe usan solo los cuatro gatos iniciales, sin Puntero Láser ni Músico, que son los que mejor responden al peatón y al coche.
- **Camión:** los ratones tienen la vida normal de la oleada, dan Felipesos y cuentan como presas escapadas normales. Nunca llevan variante. La oleada no termina mientras quede una bolsa por abrirse.
- **Repartidor:** hay 3 paquetes como mucho. Cada uno cae en una casilla de tierra libre pegada al camino por un lado; si no la hay, no lo deja. Mientras está, no se puede colocar ni arrastrar allí un gato, tampoco uno dormido, y el camino que tapa se pinta de rojo. A los voladores no les tapa la visión. Al debilitar al jefe, sus paquetes desaparecen al momento.
- **Coche:** el alcance se mide desde la casilla del gato. En los que se mueven cuenta su base, no por dónde vayan. El Músico anula el efecto en los gatos a los que ayuda, y su ayuda se mantiene; «Concierto» lo anula en todos.
- **Peatón:** abre el paraguas una vez en cada tercio del camino, nunca en las 5 últimas casillas, y mientras tanto va un 30 % más lento. Un ataque que rebota no hace daño, ni quema, ralentiza, moja o empuja, pero sí da experiencia. Las habilidades activas impactan siempre. El Puntero Láser también: es el gato pensado contra el paraguas.
- **Modo infinito:** los cuatro entran en el sorteo, con las reglas de variantes de los de la Casa. En las simulaciones dura lo mismo que antes, y ninguna partida llegó a la oleada 20, así que sus variantes no se han podido medir.
- En partidas completas simuladas, hechas antes del último ajuste del peatón, las victorias quedan igual: del 66 al 65 % colocando bien, y el 29 % sin fijarse. Colocando sin fijarse, llega al Campo el 85 %; antes, el 93 %.
- Los diseños son de Tomás. La sartén y la cinta de sus variantes, y el paraguas cerrado con ellas, los dibujó Claude en `Fuentes/street-variants.js`; `variantes-calle.png` las muestra. Tomás los aceptó el 30/12/2026.

**Jefes del Parque (0.7.3, decididos por Tomás el 30/12/2026).** Sale uno de los cuatro, según la seed; el robot aspirador ya no sale en el Parque.

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Cuervo | 49 | 0,85 | Alza el vuelo 3 veces, 3 segundos cada una: solo le dan los gatos que alcanzan a los pájaros altos |
| Niño | 58 | 0,8 | Corre a saludar hasta a 3 gatos pegados al camino, y ellos se apartan |
| Bulldog | 64 | 0,65 a 1,1 | Cuanta menos vida le queda, más corre |
| Señor de la perrera | 55 | 0,8 | Se lleva en la red hasta a 3 gatos pegados al camino, de uno en uno, 8 segundos cada uno |

- **Cifras, aceptadas por Tomás el 30/12/2026:** en su encargo tenían 46, 52, 60 y 52 de vida. Claude la subió para igualarlos y para que se note que son más difíciles que los de la Calle. En las simulaciones solo cuenta el jefe: no se pierde por presas escapadas ni por los jefes anteriores. Van en este orden: cuervo, niño, bulldog y perrera.

  | Gatos | Calle, media | Parque, encargo | Parque, ahora |
  |---|---|---|---|
  | Bien colocados, sin límite | 100 % | 93, 96, 94 y 94 % | 91, 93, 93 y 93 % |
  | Sin fijarse, sin límite | 95 % | 83, 86, 91 y 87 % | 81, 82, 85 y 83 % |
  | 6 bien colocados | 41 % | 39, 62, 38 y 34 % | 32, 46, 27 y 27 % |
  | 9 sin fijarse | 81 % | 92, 94, 96 y 93 % | 91, 92, 94 y 91 % |
  | 9 sin fijarse, ninguno alcanza a los pájaros altos | — | 69, 75, 65 y 68 % | 61, 66, 64 y 65 % |
  | 9 pegados al camino: solo lanza piedras y enfermo | 81 % | 96, 89, 97 y 87 % | 96, 86, 96 y 86 % |

- Son más difíciles que los de la Calle, salvo el niño con 6 gatos bien colocados, que queda algo más fácil que la media, y los cuatro con 9 gatos: con los que pide cada fase, 9 de nivel 4 rinden más en el Parque que 9 de nivel 3 en la Calle. El robot aspirador se superaba entre el 98 y el 100 % de las veces en las cuatro primeras filas.
- **Cuervo:** alza el vuelo una vez en cada tercio del camino, nunca en las 5 últimas casillas. Lo que ya tenía encima, como una quemadura, sigue. Las habilidades activas le dan solo si su gato alcanza a los pájaros altos. Lo que ya iba por el aire cuando despega tampoco le da, salvo que venga de uno de esos gatos. Su sombra se queda en el camino.
- **Niño:** la carrerilla empieza a 2 casillas del gato, a 2,5 veces su velocidad. No afecta al Gato básico, al Gato Bolos ni a los de agua; a los voladores les mueve la base, con su circuito. El gato va a una casilla de al lado que no esté pegada al camino, y en diagonal solo si no hay otra. Sin casilla libre no hay carrerilla. Nunca aparta dos veces al mismo ni corre hacia un gato de las 5 últimas casillas. El gato se queda en su sitio nuevo, no se reinicia su habilidad activa y, si dormía, sigue dormido.
- **Tono del niño, por PEGI 7:** es el único jefe contento. Corre a saludar, no a hacer daño, y él tampoco se hace daño: al quedarse sin vida bosteza y se va a casa. No se le dibujan llamas, marcas, estrellas ni ondas de golpe.
- **Bulldog:** acelera poco a poco, en proporción a la vida perdida. Crece un poco y deja líneas de velocidad.
- **Perrera:** una captura en cada tercio del camino, al azar entre los gatos que tiene al lado en ese momento. Si no hay ninguno, espera al siguiente. No atrapa a los de agua, a los voladores ni a los dormidos, y nunca dos veces al mismo. El gato no ataca, no ayuda, no se duerme y no se puede mejorar ni vender hasta que vuelve. Su casilla queda reservada. Si se debilita al jefe, vuelve al momento.
- Lo que ralentiza frena también la carrerilla del niño y la aceleración del bulldog.
- **Modo infinito:** los cuatro entran en el sorteo, con las reglas de variantes de los de la Casa. En las simulaciones dura lo mismo que antes: la mitad de quienes colocan bien pierde hacia la oleada 10. Ninguna partida pasó de la 16, así que sus variantes no se han podido medir.
- En partidas completas simuladas, llega al Campo el 91 % colocando bien y el 71 % sin fijarse; con el robot aspirador, el 98 y el 83 %. Las victorias pasan del 65 al 60 % y del 28 al 27 %.
- Los diseños son de Tomás. La sartén y la cinta de las variantes y el bostezo del niño los dibujó Claude en `Fuentes/park-variants.js`; `variantes-parque.png` los muestra. Tomás los aceptó el 30/12/2026.

**Jefes del Campo (0.7.4, decididos por Tomás el 30/12/2026).** Sale uno de los cuatro, según la seed; el robot aspirador ya no sale en el Campo.

| Jefe | Vida de base | Velocidad | Efecto |
|---|---|---|---|
| Lobo | 52 | 0,85 | Se para a aullar 3 veces, 2 segundos cada una: los demás enemigos corren un 30 % más durante 4 segundos |
| Espantapájaros | 41 | 0,8 | Los gatos a 2 casillas o menos no pueden usar su habilidad activa, y su recarga se para |
| Tractor | 69 | 0,65 | Levanta polvo a 1,5 casillas alrededor de por donde pasa, que dura 4 segundos y resta 1 casilla de alcance |
| Oso goloso | 54 | 0,75; sin tarro, 0,86 | Se para a comer 3 veces, 3 segundos cada una, y recupera un 5 % de su vida. Puede perder el tarro |

- **Cifras, aceptadas por Tomás el 30/12/2026:** en su encargo tenían 48, 48, 60 y 50 de vida. Con ellas, el espantapájaros era mucho más difícil que los demás, y el tractor, más fácil que el robot aspirador. Claude cambió solo la vida. En las simulaciones solo cuenta el jefe: no se pierde por presas escapadas ni por los jefes anteriores. Van en este orden: lobo, espantapájaros, tractor y oso.

  | Gatos | Robot aspirador | Parque, ahora | Campo, encargo | Campo, ahora |
  |---|---|---|---|---|
  | Bien colocados | 83 % | 91 a 93 % | 82, 66, 88 y 82 % | 76, 75, 82 y 78 % |
  | Sin fijarse | 76 % | 81 a 85 % | 79, 64, 83 y 77 % | 76, 72, 74 y 72 % |
  | Bien colocados, todos en la rama C | 96 % | — | 95, 82, 97 y 95 % | 94, 86, 94 y 93 % |
  | 9 sin fijarse | 94 % | 91 a 94 % | 96, 93, 95 y 95 % | 94, 95, 89 y 94 % |

- Son los más difíciles de la partida, salvo con 9 gatos como mucho: quien compra pocos llega con más gatos al máximo, y entonces salen como los del Parque. Contra quien depende de las habilidades, el espantapájaros sigue siendo el más difícil, con unos 8 puntos de diferencia.
- En 400 partidas completas simuladas, las victorias pasan del 55 al 52 % colocando bien y del 25 al 23 % sin fijarse. Llega al Campo la misma gente: el 91 y el 73 %.
- La primera victoria llega entre las partidas 47 y 60, igual que en la 0.7.3. La subida respecto a las 42 a 47 de la 0.4.1 viene de cambios anteriores, no de estos jefes.
- **Lobo:** aúlla una vez en cada tercio del camino, nunca en las 5 últimas casillas. A él no le acelera. Los enemigos que salen durante esos 4 segundos también corren más, por el tiempo que quede. Si además algo los ralentiza, se aplican las dos cosas.
- **Espantapájaros:** los gatos siguen atacando. La distancia se mide desde la casilla del gato, y en los que se mueven cuenta su base. Al alejarse, la recarga sigue por donde iba. Una habilidad que ya está en marcha termina. El Músico no protege de él, y tampoco puede usar «Concierto» si lo tiene cerca. Tiene cabeza de calabaza para no confundirse con el de la decoración, que no cambia.
- **Tractor:** el polvo no se acumula ni deja a nadie con menos de 1 casilla, y los gatos que alcanzan todo el mapa se quedan en alcance largo. En los gatos de agua cuenta su casilla. A los voladores no les afecta; al Músico sí, y su ayuda llega menos lejos. Al Gato Bolos le acorta el recorrido de la bola. Provisional: el polvo que ya está levantado se queda hasta que se acaba, aunque se debilite al jefe.
- **Oso:** come una vez en cada tercio del camino, nunca en las 5 últimas casillas, y nunca pasa de su vida máxima. Si en una de esas paradas le quitan un 8 % de su vida total, contando quemaduras y manchas, se le cae el tarro para siempre: deja de comer, no vuelve a pararse ni a curarse y va un 15 % más rápido.
- Empujar o hacer retroceder al lobo o al oso mientras están parados los mueve, pero siguen aullando o comiendo.
- **En pantalla:** el lobo y el oso cambian de dibujo, y los enemigos que corren más dejan líneas de velocidad. La habilidad bloqueada se ve en su botón y con una marca sobre el gato. Al elegir un gato dentro del polvo, su círculo de alcance sale en rojo y reducido.
- **Modo infinito:** los cuatro entran en el sorteo, con las reglas de variantes de los de la Casa. En las simulaciones dura lo mismo que antes: la mitad de quienes colocan bien pierde hacia la oleada 10. Ninguna partida pasó de la 16, así que sus variantes no se han podido medir.
- Los diseños son de Tomás. La sartén y la cinta de las variantes los dibujó Claude en `Fuentes/field-variants.js`; `variantes-campo.png` las muestra. Tomás los aceptó el 30/12/2026.

### Estadísticas (0.7.0, decididas por Tomás el 30/12/2026)

- Un botón del menú principal, debajo de «Colección», abre una pantalla con cuatro apartados. Los datos los pidió Tomás; el diseño y las reglas de cuenta los propuso Claude, y Tomás los aceptó.
  - **General:** partidas jugadas, veces que se ha superado cada fase y ronda más alta.
  - **Gatos:** veces que se ha colocado cada uno. Al pulsarlo, veces que se ha comprado cada mejora con Felipesos. Los que faltan salen con silueta y candado.
  - **Enemigos:** total de debilitados y cuántos de cada subtipo, sin contar los jefes.
  - **Jefes:** veces que se ha debilitado a cada uno.
- Una partida cuenta como jugada al empezar su primera oleada. Un gato vendido sigue contando como colocado, y sus mejoras, como compradas.
- La ronda más alta es la última que se ha empezado a jugar, y las del modo infinito van por delante de las de las fases. Cuenta aunque se salga al menú, así que puede ser mayor que el récord, que solo cuenta al perder. Lo propuso Claude y Tomás lo aceptó el 30/12/2026.
- El modo infinito suma en todo. Una partida con una seed introducida no suma nada.
- De lo jugado antes de la 0.7.0 solo se conoce lo guardado: cada victoria cuenta como una partida y como las 4 fases superadas, y el récord, como ronda más alta. Lo demás empieza en 0.
- El ratón de gabardina y el pollito tienen cada uno su propio registro, aparte de los ratones con gabardina y de la gallina. Decidido por Tomás el 30/12/2026.
- **Por descubrir (0.7.5, decidido por Tomás el 30/12/2026):** lo que lleva candado enseña solo su silueta y, en vez del nombre, «Por descubrir».
  - Un enemigo común se descubre al debilitarlo por primera vez; un jefe, al verlo en una partida, aunque no se le debilite. Un gato, al encontrarlo, como hasta ahora.
  - Cada subtipo va por separado: debilitar un ratón no descubre el ratón con sartén. Lo propuso Claude y Tomás lo aceptó el 30/12/2026.
  - Los gatos sin encontrar dicen «Por descubrir» solo aquí; en la tienda y en la Colección, «Por desbloquear».
  - Cuenta lo que ya estaba guardado. Lo que se debilita con una seed introducida no se descubre, porque esas partidas no suman; ver a un jefe sí, igual que en su aviso.
- Los enemigos, los jefes y las variantes nuevos aparecen solos, a partir de `balance.json`. Necesitan su nombre, en `nameKey`.

### Mapa y medidas (§9)

- Cuadrícula de 20 × 12.
- Alcance en casillas: muy corto 1, corto 2, medio 3, largo 4, muy largo 5.
- Velocidad base de los enemigos: 1,3 casillas por segundo.
- La decoración ocupa su casilla y tapa la visión: una tropa no ataca a un enemigo si hay decoración en la línea recta entre los dos. Al elegir o arrastrar una tropa, el camino tapado se pinta de rojo.
- Sobre el agua solo se colocan tropas de agua, y las de agua no se colocan en tierra. Si el camino cruza el agua, hace de puente.

### Tropas (§4.3.2)

La velocidad de ataque son **segundos entre ataques**, así que menos es más rápido.

| Tropa | Daño | Velocidad | Alcance | Objetivo | Experiencia de la última mejora |
|---|---|---|---|---|---|
| Gato básico | 3 | 0,5 s | Muy corto | El más adelantado; el golpe alcanza también a los que tiene muy cerca, hasta 3 en total | 260.000 (primera rama en 38 a 49 partidas) |
| Gato lanza piedras | 2 | 1 s | Largo | El más adelantado | 279.000 (35 a 40) |
| Gato enfermo | 0; ralentiza un 50 % durante 3 s | 2 s | Medio | El más adelantado; deja una mancha que afecta a los 4 siguientes | 48.000 (29 a 46) |
| Gato flotador (solo agua) | 5 | 0,5 s | Muy corto | El más cercano | 130.000 (37 a 45) |

El objetivo del gato básico lo cambió Tomás el 29/12/2026: en el GDD golpeaba a todos los que estuvieran en rango. El radio del golpe, 1 casilla, y el máximo de 3 enemigos son provisionales.

Del gato enfermo, el GDD no dice estos valores, que son provisionales: la mancha mide 0,5 casillas de radio y se seca a los 6 segundos, y las ralentizaciones no se suman, sino que se renueva el tiempo.

| Tier | Básico | Lanza piedras | Enfermo | Flotador |
|---|---|---|---|---|
| 1 | Velocidad 0,35 s | Daño 4 | Velocidad 1,5 s | Velocidad 0,35 s |
| 2 | Daño 5 | Velocidad 0,65 s | Alcance largo | Daño 7 |
| 3A | Quemadura: 0,2 × daño por segundo, 3 s | Rifle: ráfagas de 2 | Ralentización de 5 s | Empuja 0,3 casillas hacia atrás, como mucho una vez por segundo a cada enemigo; velocidad 0,30 s |
| 4A | Velocidad 0,20 s | Velocidad 0,5 s | Ralentiza un 75 %; velocidad 1 s | Daño 9 |
| 5A | Alcance corto; quemadura de 15 por segundo, 5 s | Ráfagas de 4 | 1 de daño por segundo mientras ralentiza | Golpea a todos en su alcance; el choque entre enemigos hace 1 de daño |
| 3B | Golpea a 4 enemigos | Escopeta: alcance medio, daño en área muy corta | Velocidad 1 s | Alcance medio; alcanza a los pájaros altos |
| 4B | Daño 10 | Daño 8 | Ralentización de 7 s | Daño 10 |
| 5B | Golpea a 5 enemigos | Alcance corto; golpea a todos en su alcance | Ataca a todos en su alcance | Chorro que atraviesa a todos los que estén en línea |
| 3C | Alcance corto | Francotirador: alcance en todo el mapa | Alcance muy largo | Moja 3 s: un 20 % más de daño de todos los gatos |
| 4C | Daño 8 | Daño 5 | Ralentiza un 80 % | Daño 9; moja 5 s, con un 30 % más de daño |
| 5C | Activa «Caza» | Activa «Bombardeo» | Activa «Bilis» | Activa «Gran ola» |

Tomás cambió el 29/12/2026 tres mejoras del GDD: 3B del básico (decía 2 enemigos, y ya golpea a 3), 3C del enfermo (decía largo, que ya tiene) y 3A del flotador («1 por segundo» se aplica solo al empujón, y además ataca algo más rápido). La distancia del empujón y los 0,30 s son provisionales; el empujón nunca quita más de la mitad de lo que avanza el enemigo.

También son provisionales estas lecturas:

- El rifle, la escopeta y el francotirador son de juguete y disparan corchos, para no pasar de PEGI 7.
- Las quemaduras no se suman; se renueva el tiempo. Un ataque a varios enemigos deja una sola mancha.
- La marca de la bomba dura hasta que el enemigo se debilita o escapa.

| Habilidad activa (§4.3.3) | Efecto | Recarga |
|---|---|---|
| Caza | Salta sobre el enemigo más cercano: 100 de daño en área muy corta (provisional) | 15 s |
| Bombardeo | Bomba en un área elegida de 1,5 casillas de radio: 150 de daño (provisional). Los supervivientes reciben un 50 % más de daño de los gatos lanza piedras | 45 s |
| Bilis | Lanza el ataque a todos los enemigos del mapa | 30 s |

### Enemigos (§3.3.2, §4.3.4)

- **Ratón:** enemigo base. Sus variantes tienen más velocidad, más vida o ambas.
- **Pájaro:** sus variantes pueden ser más rápidas o volar alto, fuera del alcance de las tropas cuerpo a cuerpo (gato básico y flotador). El lanza piedras sí los alcanza. Hasta la 0.5.0, también el enfermo y su mancha.
- **Enemigos comunes nuevos:** 6, uno por fase y tipo desde la Calle. Los explica «Enemigos comunes nuevos».
- **Jefes:** los explica «Jefes».
- Los modificadores salen al azar. Su probabilidad y su fuerza crecen con la oleada y la fase. Por decisión de Tomás del 29/12/2026, los de más vida son más lentos y los más rápidos tienen menos vida; crece solo lo que ganan.
- El sprite de un enemigo cambia cada 5 puntos de vida. El de una tropa, con cada mejora.

### Enemigos comunes nuevos (0.7.5, decididos por Tomás el 30/12/2026)

Lo marcado como «Provisional», y todas las cifras, lo propuso Claude. Tomás probó la versión y la dio por buena el 30/12/2026.

**Regla de aparición**

| Zona | Casa | Calle | Parque | Campo |
|---|---|---|---|---|
| Casa | 100 % | | | |
| Calle | 30 % | 70 % | | |
| Parque | 15 % | 15 % | 70 % | |
| Campo | 10 % | 10 % | 10 % | 70 % |
| Modo infinito | 25 % | 25 % | 25 % | 25 % |

- Cada fila dice de qué fase son los enemigos de esa zona. Los porcentajes se notan en cada oleada, no solo de media. Están en `mix`, en cada fase de `balance.json`.
- En las 4 fases, solo llevan variante los enemigos de la propia fase. En el modo infinito, todos.
- El pájaro sale también en la Casa, pero ahí nunca vuela alto: su variante alta solo se ve en el modo infinito. En la Calle, muy pocas bandadas de palomas vuelan alto: 1 de cada 10 variantes; en las demás zonas, 1 de cada 3 variantes de pájaro (`highShare`). En el modo infinito, desde la 1.0, 1 de cada 10, y con un 25 % menos de vida en todas partes.
- Provisional: dentro de cada fase, la mitad roedores y la mitad pájaros. Una bandada o una gabardina cuentan como una aparición. En los puntos de la oleada, la gabardina vale 3, las palomas y la gallina, 2, y los demás, 1; la sartén suma 1.
- El dinero total de cada oleada es el de antes de la 0.7.5. Para lograrlo se bajó un poco lo que da superar las oleadas de la Calle y del Parque y las del Campo, porque con menos sartenes se debilitan más enemigos.

| Enemigo | Fase | Vida | Velocidad | Qué hace |
|---|---|---|---|---|
| Ratones con gabardina | Calle | 14 | 1,1 | Al debilitarlos salen 3 ratones de gabardina, con la mitad de vida que un ratón. Si llegan enteros, cuentan 3 presas |
| Palomas | Calle | 5 | 1,4 | Van de 4 en 4, muy juntas y con la misma variante. Cada una cuenta 1 presa |
| Hámster en su bola | Parque | 12 | De 1 a 2,2 en 4 segundos | Cualquier golpe lo devuelve a la velocidad inicial |
| Pato | Parque | 14 | 1; antes de la 1.0, 1,2 | No se le puede ralentizar ni mojar |
| Topillo | Campo | 12 | 1,3 | Una vez va 3 casillas bajo tierra, sin que se le pueda atacar. Nunca sale a menos de 5 casillas de la comida |
| Gallina | Campo | 16 | 1 | Pone un huevo entre el 25 y el 60 % del camino. A los 3 segundos sale un pollito, con 5 de vida y 1,8 de velocidad, que cuenta 1 presa más |

- Todos tienen las variantes de más vida y de más velocidad, y los pájaros, también la de vuelo alto. Los ratones de gabardina y el pollito nunca llevan variante.
- **Hámster:** el daño continuo, como una quemadura, no lo frena; solo los golpes. Decidido por Tomás. También vuelve a empezar si algo lo para, como el rayo del OVNI.
- **Pato:** el daño por segundo del enfermo 5A sí le afecta, y no gasta la mancha si no le hace nada. «Fiesta en la playa» sí lo para.
- **Topillo:** al enterrarse corta el láser, que vuelve a empezar. Las habilidades activas no le dan, salvo las que ya estaban en marcha. Decidido por Tomás. Lo que ya tenía encima, como una quemadura o un aullido, sigue.
- **Gallina:** si se debilita antes de poner el huevo, no lo pone. Al huevo no se le puede atacar y nunca se rompe por un golpe. La que vuela alto cuelga de tres globos, y su huevo cae al camino.
- La oleada no termina mientras queden ratones por salir de una gabardina, un topillo bajo tierra o un huevo por abrirse.
- **Aviso:** la primera vez que sale cada uno, también el ratón y el pájaro de la Casa, un recuadro a la izquierda del mapa enseña su dibujo, su nombre y qué hace. No pausa la partida ni tapa los clics, dura 7 segundos (provisional), y si coinciden dos, salen uno detrás de otro. Decidido por Tomás, sobre todo para la primera partida. Los ratones de gabardina y el pollito no tienen aviso propio. Quien ya jugaba no ve el de los enemigos que ya ha debilitado.
- **Dificultad:** en las simulaciones queda como en la 0.7.4. Con las mejoras que pide cada fase, colocando bien y sin fijarse, se superan el 100 y el 98 % de las veces la Casa (antes, igual), el 100 y el 99 % la Calle (100 y 98), el 96 y el 90 % el Parque (93 y 85) y el 75 y el 53 % el Campo (72 y 53). Con un nivel menos de lo que pide cada fase, nunca, igual que antes.
- En 400 partidas completas se gana el 55 % colocando bien y el 23 % sin fijarse; antes, el 52 y el 23 %. Llega al Campo el 97 y el 81 %; antes, el 91 y el 73 %. La primera victoria llega entre las partidas 44 y 60; antes, entre la 47 y la 60.
- Para que el Parque no quedara más fácil, sus oleadas 9 y 10 salen más juntas.
- **Modo infinito:** la mitad de quienes colocan bien pierde hacia la oleada 11; antes, hacia la 10. La partida más larga llegó a la 20, y hubo hasta 220 enemigos a la vez; antes, 203.
- Los dibujos son de Tomás y están en `Design/Enemigos`. La raja del huevo a punto de abrirse la separó Claude de su lámina.

### Mejoras de la 1.0

Pedidas por Tomás el 31/12/2026, tras probar el juego. Las cifras las propuso Claude, y Tomás dio los cambios por buenos ese día.

**Inicio de cada fase**

- Cada una de las 4 fases empieza con la velocidad en pausa.
- Con al menos un gato colocado, si el jugador pasa 5 segundos sin tocar nada, la partida pasa sola a velocidad lenta. Cada clic o tecla vuelve a empezar la cuenta. Al pulsar el botón de velocidad, la fase se da por iniciada.
- Provisional: también reinician la cuenta la rueda, mantener el botón pulsado, tener abierta otra pantalla o un aviso, y salir de la ventana. Mover el ratón sin pulsar no la reinicia. Sin gatos no avanza.
- Provisional: con un gato en el mapa, un mensaje dice cuántos segundos quedan.
- En el tutorial y en el modo infinito no hay cuenta: siguen empezando solo con el botón, como ya había decidido Tomás.
- Las escenas de la historia y el aviso de gato nuevo salen antes, y la cuenta empieza al cerrarlos. La flecha de los enemigos se ve durante la espera.
- **Técnica:** `PhaseStart`, en `Core`, lleva la cuenta. Los segundos son `run.autoStartDelay`, en `balance.json`.

**Experiencia del lanza piedras**

- Gana entre un 17 y un 47 % más por ataque desde la primera mejora. Sus costes no cambian, y sin mejoras sigue en 1 punto. La rama C es la que más sube, porque era la más lenta.

| Mejora | 1 | 2 | 3A | 4A | 5A | 3B | 4B | 5B | 3C | 4C | 5C |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Antes | 2 | 3 | 4 | 6 | 13 | 5 | 10 | 14 | 3,5 | 4 | 7,5 |
| Ahora | 2,5 | 3,5 | 5 | 7 | 15,5 | 6 | 12 | 17 | 4,5 | 5,5 | 11 |

- En 12 jugadores simulados, la mitad completa la primera rama antes de la partida 31; antes, de la 38. La cuarta mejora, de la 10; antes, de la 12. Los otros tres gatos se quedan casi igual, entre la 41 y la 49. Más experiencia lo sacaría del mínimo de 30 partidas por rama.

**Pato**

- Su velocidad baja de 1,2 a 1. Decidido por Tomás el 31/12/2026, a la espera de lo que opinen los jugadores. En el Parque escapaba el 11 % de los patos colocando bien, frente al 4 % de los ratones y los pájaros; ahora, el 7 %. En el Campo, del 11 al 4 %.
- Con las mejoras que pide cada fase, el Parque y el Campo se superan igual que antes, y con un nivel menos, nunca. En 200 partidas completas, las victorias pasan del 61 al 71 % colocando bien y del 24 al 31 % sin fijarse, cerca del 74 y el 29 % de la 0.4.0.
- Las seeds pasan a la versión 12.

**Revisión del equilibrio**

Los cambios los propuso Claude tras simular el juego entero, y Tomás los aprobó el 31/12/2026. El límite de la mejora 5 y la probabilidad de los gatos nuevos los decidió Tomás, que ese día dio la versión por buena.

| Qué | Antes | Ahora |
|---|---|---|
| Vida de los enemigos de la Calle, de la oleada 1 a la 9 | De 16,5 a 44,26 | De 21,45 a 45,74; la 10 no cambia |
| Vida de los pájaros que vuelan alto | La de un pájaro normal | Un 25 % menos |
| Pájaros altos en el modo infinito | 1 de cada 3 variantes de pájaro | 1 de cada 10 |
| Vida por oleada en el modo infinito | +13 % | +17 % |
| Daño del Surfista y del Gato Bolos | | Sube, en las tablas de «Gatos nuevos» |
| Flotador 4C | Solo moja | También sube el daño a 9 |
| Experiencia que piden sus mejoras | | Bolos, un 20 % menos; OVNI, un 30 % menos; Puntero Láser, rama B, un 15 % más |

- **Límite de la mejora 5:** cuentan los gatos que hay en el mapa en ese momento, así que vender al que la tiene deja su sitio a otro, y al cambiar de fase se empieza de cero. Confirmado por Tomás. En la tarjeta de esa mejora se lee «La tiene otro gato», también antes de elegir la rama. Es `run.maxedPerBranch`, en `balance.json`.
- **Modo infinito:** con los diez gatos al máximo siempre se acaba perdiendo, entre las oleadas 27 y 30 en 7 partidas simuladas; antes de estos cambios había partidas que no terminaban. Con los cuatro iniciales, la mitad de quienes colocan bien pierde hacia la 14. El equipo de Tomás, 11 gatos y ninguno más, pierde hacia la 14, y los primeros enemigos se le escapan hacia la 12.
- **Partida normal:** apenas cambia. Con los cuatro gatos iniciales y las ramas abiertas, en 400 partidas y con el mismo jugador simulado, se gana el 74 % antes y el 78 % ahora colocando bien, y el 37 y el 41 % sin fijarse. Ese jugador reparte los gatos entre las ramas, como obliga a hacer el límite. El de antes las repetía y ganaba menos: del 63 al 67 % y del 30 al 28 %, con los mismos cambios y sin el límite. Por eso no se pueden comparar las cifras de uno con las del otro.
- **Primera victoria:** con los cuatro iniciales, entre las partidas 32 y 47 colocando bien y entre la 45 y la 59 sin fijarse. La primera rama, entre 24 y 45 partidas y entre 25 y 56.
- **Gatos que se encuentran jugando:** quien coloca bien y usa todos en cuanto los encuentra gana por primera vez entre las partidas 35 y 77. Quien coloca sin fijarse, casi nunca antes de la 100: 3 de 12 jugadores simulados. Repartir la partida entre diez tipos reparte también la experiencia. Queda por decidir si se hace algo.
- Las seeds pasan a la versión 13.

**Publicación (decidido por Tomás el 31/12/2026)**

- El juego se llama «King of the Street». Su autor es Tomás Soler Linares, que firma como «TSoler Developer».
- El icono es el de `Design/Icono`. En Unity está en `Assets/KingOfTheStreet/Resources/Icon`: la versión cuadrada, que puso Tomás, se usa de 48 a 1024 píxeles, y la pequeña, a 16 y 32.
- La compilación para Windows se hace en el ordenador de Tomás, en `Builds`, y no se sube al repositorio. La página del juego es https://tsolerdeveloper.itch.io/king-of-the-street, pública desde el 31/12/2026, y la lleva Tomás.
- La moneda se llama Felipesos, y los valores provisionales se quedan como están.
- Hay que declarar el uso de IA. Tomás aporta el GDD, la dirección y la idea original; la IA, el desarrollo, las ilustraciones y los sonidos, además de las traducciones, parte de los textos y las cifras de equilibrio.
- Los créditos y la licencia de las tipografías están en `Assets/StreamingAssets/Credits.txt`, que Unity incluye al compilar. Una tipografía nueva se añade ahí, y una prueba lo avisa.
- **Técnica:** el autor y el nombre, en `ProjectSettings`, deciden la carpeta del guardado, así que no se cambian tras publicar. `OldSave`, en `Core`, copia una sola vez el progreso de la carpeta anterior, sin borrarlo.

### Versión web y móvil (1.1)

Las decisiones las aprobó Tomás el 31/12/2026, a propuesta de Claude; el aviso de iPhone fue idea suya. Tomás la probó en el PC, con Brave, y en un iPhone, con Chrome, y la dio por buena ese día. Lo marcado como provisional se queda así. El 01/01/2027 confirmó que también va bien en Safari y en Android.

- **Móvil:** solo en horizontal. En vertical, un aviso pide girarlo y todo se para, también las escenas.
- **Tienda:** se esconde al sacar un gato, y el mapa ocupa su sitio. En PC no cambia nada.
- **Tamaños:** los botones, los indicadores y los paneles de la partida son un 20 % más grandes, y los diálogos, hasta un 25 %. Provisional: las pantallas de mejoras, colección y estadísticas se quedan como están.
- **Dedos:** uno arrastra lo mismo que el ratón y, con el mapa ampliado, lo mueve. Dos lo amplían.
- Provisional: lo que se arrastra se ve por encima del dedo. La tienda también se esconde mientras hay un gato elegido. Al tocar una tarjeta sin arrastrar, sale 4 segundos la frase de ese gato. Una habilidad cae donde se levanta el dedo, y su botón la cancela.
- Los textos que hablan de clics tienen otro para pantalla táctil: el mismo código, terminado en `_tactil`.
- **Pasar la partida:** en los ajustes del menú principal, también en Windows, se copia todo el progreso como un código de texto o se carga uno. Antes de sustituir el que hay, se pregunta. Guarda siempre todo, también las estadísticas. Decidido por Tomás el 31/12/2026.
- **Código de la partida:** solo tiene letras y números, y crece con lo jugado: 15 caracteres sin haber jugado, unos 40 tras una partida, 75 tras cinco, 130 tras veinte y entre 170 y 200 tras sesenta. En los 12 a 16 que pidió Tomás no cabe sin perder datos o usar un servidor. Los largos del principio, que empiezan por `KING1-`, siguen valiendo.
- **Técnica del código:** `SaveCode` lo escribe y `ShortSave` lo acorta. Al añadir un gato, un enemigo, una mejora, una fase o una escena, o al subir `Progress.CurrentVersion`, se añade otra edición en `ShortSave`, sin tocar las anteriores, o se dejarían de leer los códigos ya copiados. Una prueba lo avisa. Lo que no cabe en el corto sale con el largo, sin perderse.
- **Aviso de iPhone y iPad:** Safari acepta lo que guarda un juego que va dentro de otra página, como en itch.io, y lo puede borrar al cerrarse, sin que el juego lo note. Todos los navegadores de iPhone usan su motor. Tomás lo comprobó el 31/12/2026 con Chrome: la partida se borra al cerrarlo. El aviso no recomienda ningún navegador. Por eso el aviso sale siempre, en el menú principal, una vez por visita y solo si hay progreso, y ofrece copiar el código.
- **Guardado:** en el navegador, con `localStorage`, bajo `king-of-the-street/`. Ese nombre no se cambia nunca, porque se perderían las partidas. No se usan `PlayerPrefs` ni `persistentDataPath` en la web, porque dependen de la dirección del juego, que itch.io cambia con cada versión. Además de los momentos de siempre, guarda cada 10 segundos durante la partida.
- **En el navegador** no hay botón de salir, y en un móvil tampoco el de pantalla completa. El iPhone solo la permite para vídeos. En un móvil la música empieza al primer toque, porque el navegador no la deja sonar antes. El sonido se calla al salir de la pestaña.
- **Rendimiento:** con más de 60 dibujos en movimiento, se turnan para cambiar de postura. Solo en la web.
- **Página:** la misma de itch.io, con el juego en el navegador y la descarga de Windows juntos.
- **Técnica:** `Browser`, en `Game`, llama a `Plugins/WebGL/Browser.jslib`. `TouchMode` dice si se juega con el dedo; `TouchLayout`, en el objeto `Game` de la escena, qué crece. La página que carga el juego es `Assets/WebGLTemplates/KingOfTheStreet`. Se compila con «King of the Street > Build web version», como explica el README.

### Partida en el servidor (1.2)

El método lo decidió Tomás el 01/01/2027. Ese día la probó en el PC, en la web y en Windows, y en un iPhone, y la dio por buena. Lo marcado como provisional lo propuso Claude y se queda así.

- **Jugador:** el jugador elige un nombre y el servidor le añade una etiqueta de 3 caracteres, como `Tomasín#4YN`. Con las dos cosas carga su partida en cualquier dispositivo, en la web o en Windows. Cada nombre tiene 32.768 etiquetas.
- **Nombre:** mínimo de 6 caracteres, o de 2 si lleva letras chinas o japonesas. Provisional: máximo de 16, con letras de cualquier idioma, cifras, espacios, puntos y guiones. Dos nombres que solo cambian en mayúsculas o tildes cuentan como el mismo, y comparten etiquetas. La etiqueta no usa I, L, O ni U, como las seeds.
- Se ve en un recuadro del menú principal, a la derecha. Decidido por Tomás. Provisional: arriba, porque abajo está el gato flotador; al pulsarlo se copia, se oculta la etiqueta o se usa otro jugador.
- **Copiar a notas:** de momento no se envía ningún correo. Un botón copia el nombre con su etiqueta; en la versión web, en un móvil, abre la lista de aplicaciones, como Notas o WhatsApp, y si el navegador no lo permite, lo copia. Decidido por Tomás el 01/01/2027. Tomás comprobó ese día que en el iPhone se abre. Provisional: lo que se envía lleva el nombre del juego en la primera línea, y esa nota entera también vale al pegarla en «Ya tengo uno».
- **Se puede jugar sin nombre y sin conexión.** El progreso está siempre en el dispositivo, como antes, y el servidor tiene una copia completa, también de las estadísticas.
- Provisional: el juego ofrece elegir nombre una sola vez, al volver al menú con algo jugado. En un iPhone o un iPad, en cada visita, con el aviso que ya había.
- Provisional: el progreso va al servidor al volver al menú, al acabar una oleada o una fase, al salir y cada 60 segundos.
- **Dos dispositivos:** si otro ha avanzado y este no, se carga solo lo del servidor, al abrir el juego o volver a él en el menú. Si han avanzado los dos, el juego pregunta con cuál quedarse. Nunca sustituye nada en mitad de una partida.
- **Paso de las partidas de antes:** quien ya jugaba en ese dispositivo solo tiene que elegir un nombre. El código largo de la 1.1 se puede escribir en «Ya tengo uno», y sigue en los ajustes.
- **Etiquetas al azar:** cada nombre admite 30 etiquetas equivocadas al día, y cada conexión, unos 5 intentos por minuto. Los dispositivos que ya han entrado usan una clave larga que el jugador no ve, así que ese límite no les afecta. El nombre con su etiqueta no se puede recuperar si se pierde.
- **Técnica:** el servidor está en `Server`, en JavaScript, para Cloudflare Workers con su base de datos D1, que son gratuitos y no se paran aunque nadie juegue. `CloudSync`, en `Core`, decide qué se envía y qué se carga, sin Unity, y tiene pruebas; `Cloud`, en `Game`, hace las preguntas. La dirección está en `Resources/Data/server.json`: vacía, el juego funciona sin servidor y no enseña el recuadro.
- El servidor no mira qué hay dentro de un progreso, salvo su versión: una versión anterior del juego no puede sustituir lo que guardó una posterior.

### Habilidades y número de versión (1.2.1)

Pedido por Tomás el 01/01/2027. Ese día la probó y la dio por buena. Lo marcado como provisional se queda así.

- **Pestaña «Habilidades»:** a la derecha de la de la tienda, para usar las habilidades activas sin pulsar antes el gato. Solo existe mientras haya en el mapa un gato con la mejora 5 de la rama de la habilidad.
- Funciona como la tienda: una pestaña ocupa el sitio de la otra, y al pulsar la que está abierta se cierra. Al empezar está abierta la tienda.
- Cada habilidad tiene una tarjeta con su icono. Al pulsarla se usa igual que desde el gato: sola o eligiendo un sitio del mapa. El botón del panel del gato se mantiene.
- Provisional, propuesto por Claude: la tarjeta enseña también el gato, el nombre y el estado («Lista», los segundos que faltan, «Bloqueada» o «No disponible»). El marco amarillo señala la que espera un sitio en el mapa.
- **Recarga:** el fondo de la tarjeta entera pasa de gris a su color de abajo arriba, para que se vea de un vistazo cuánto falta, y se mantiene la cuenta atrás. Pedido por Tomás el 01/01/2027. Provisional: el icono sigue apagado hasta que se puede usar, también entre oleadas.
- Provisional: si se va el último gato con habilidad estando abierta su pestaña, se abre la tienda. La pestaña que no está abierta se oscurece. En el móvil se esconde en los mismos casos que la tienda. Suena como la tienda y no tiene tecla.
- **Número de versión:** en pequeño, en la esquina inferior derecha del menú principal. Sale de `bundleVersion`, en `ProjectSettings`, que se sube con cada versión.
- **Técnica:** `BottomTabs`, en `Core`, decide qué pestaña está abierta. `AbilityCard` es cada tarjeta. Una habilidad nueva necesita su icono en `Ability Icons`, en `Catalog`, y una prueba lo avisa. Los iconos los dibuja `Design/Graficos/Fuentes/Interface/Abilities/abilities.js`.

### Ranking global (1.3)

Pedido y decidido por Tomás el 01/01/2027. El 02/01/2027 la probó y la dio por buena. Lo marcado como provisional lo propuso Claude y se queda así.

- **Qué enseña:** los 5 jugadores que han llegado más lejos, contando juntas las fases y el modo infinito. Quien no está entre ellos ve además su propio puesto, en una sexta fila. La del jugador va resaltada. De cada uno se ven el nombre, o «Anónimo» y su número, hasta qué oleada ha llegado y sus puntos, nunca la etiqueta.
- **Orden:** primero, quien ha llegado más lejos; si dos pierden en la misma oleada, decide la puntuación, lo más exacta posible. Si también empatan, va delante quien llegó antes. Todo es un solo número, para ordenar sin condiciones: `oleadas × 100.000.000.000 + puntos × oleadas + dinero × 25`. Son números enteros y no se redondea nada. Las oleadas son todas las jugadas: la 4-3 es la 33, y la 1 del modo infinito, la 41.
- **Puntos por cada enemigo debilitado:** normal 5, rápido 7, resistente 9, los que llevan a otros dentro 15, los que vuelan alto 20, jefe 50 y jefe con variante 75. Si es de varios tipos, cuenta el más alto. El dinero es el que queda al final más lo que daría vender todos los gatos.
- **Puntos a la vista:** `puntos × oleadas + dinero × 25`, en cada fila del ranking y al terminar la partida, tanto al ganar como al perder, también en el modo infinito. Decidido por Tomás el 01/01/2027, para que los jugadores se hagan una idea; antes iban ocultos. El número completo, con las oleadas, no se enseña.
- Provisional: se ve la oleada al lado, porque quien llega más lejos va delante aunque tenga menos puntos, y una línea lo explica. El juego no dice cómo se calculan. Al terminar también se ven en las partidas que no cuentan para el ranking. Al superar una fase o salir al menú, no.
- Provisional: el 25 iguala el peso de los enemigos y el del dinero. Está en `ranking`, en `balance.json`; el servidor repite la cuenta en `ranking.js`, y una prueba avisa si no coinciden. Las mediciones están en el README.
- **Qué partidas cuentan:** la mejor de cada jugador. El tutorial y las partidas con una seed introducida, no. Provisional: el ranking empieza vacío, porque de las partidas anteriores no se sabe cuántos puntos dieron; y salir al menú cuenta como terminar la partida.
- **Botones amarillos:** al usar cualquiera, el progreso queda marcado y el jugador sale del ranking y pierde su mejor partida. La marca va con el progreso, también al servidor y en el código largo. Solo la quita «Reiniciar todo», y vuelve si se usa otro después. Lo usado antes de la 1.3 no se puede saber.
- **«Reiniciar todo»** borra también la colección y las estadísticas, termina la partida en curso y vuelve al menú. Lo que tenía el servidor se sustituye por el progreso vacío, también si el juego se cierra antes de avisarle. Solo se conserva cómo quería salir el jugador en el ranking.
- **Insultos:** el servidor no acepta nombres nuevos con insultos en español, inglés, chino o japonés. Provisional: los que ya existían salen como anónimos, con su número. La lista está en `Server/src/rude.js`.
- **Quitar a un jugador:** Tomás entra con su contraseña en la página `/admin` del servidor, y pulsa «Quitar». No se borra su partida, no vuelve a entrar solo y se puede volver a admitir.
- **Anónimos:** si el jugador no quiere enseñar su nombre, o todavía no ha respondido, su partida sale igual, como «Anónimo(1)», «Anónimo(2)», etc. Decidido por Tomás el 02/01/2027. El número es suyo para siempre: no se da a otro aunque pase a salir con su nombre, y lo recupera si vuelve a ocultarlo. Los números van por orden de llegada, no por puesto.
- Provisional: el número tampoco se pierde al salir del ranking por los botones amarillos o por «Reiniciar todo». «Anónimo» se traduce a los 4 idiomas, y en `/admin` tampoco se ve el nombre.
- Quien dijo que no en la primera 1.3 pasa a ser anónimo, sin volver a preguntarle. Decidido por Tomás el 02/01/2027.
- Provisional: el juego pregunta si prefiere salir con su nombre una vez en cada visita, hasta que responde, y solo si tiene nombre y alguna partida en el ranking; se cambia en la pantalla del ranking. Al volver de una partida del evento no pregunta, porque esa no cuenta para el ranking.
- Quien no ha elegido un nombre de jugador no sale en el ranking, porque su partida no está en el servidor.
- **Trampas:** el servidor rechaza los resultados que el juego no puede dar (`limits.js`), pero no puede saber si una partida posible es inventada.
- **Técnica:** el juego no envía la puntuación: el servidor la saca del progreso que ya recibía, así que no hay nada más que enviar. `RankingData`, en `Core`, hace la cuenta; `RankingScreen`, en `Canvas`, la enseña. Al cambiar los enemigos, las oleadas o el dinero, `limits.js` se vuelve a crear con `--limits`, como explica el README.

### Eventos y aspectos (1.4)

Pedidos por Tomás el 01/01/2027. El 02/01/2027 aprobó las reglas que propuso Claude y el primer aspecto. Ese día la probó en la web de pruebas y dio el evento por bueno. Lo marcado como provisional lo propuso Claude y se queda así.

- **Cuándo:** cada evento dura 7 días, del sábado a las 20:00 al siguiente a las 19:00, hora de España, y después hay una semana sin evento. Se abre y se cierra solo. Decidido por Tomás el 02/01/2027; antes, dos semanas.
- El primero va del sábado 02/01/2027 al sábado 09/01/2027. El segundo sería del 16/01 al 23/01, y todavía no tiene aspecto.
- **Qué se juega:** la misma seed para todos, las 4 fases y el modo infinito. Se puede intentar las veces que se quiera y cuenta el mejor intento, con el orden y los puntos del ranking global.
- **Iguales para todos:** se juega con los 4 gatos iniciales, algunos de los que se desbloquean y solo algunas mejoras, aunque el jugador no los tenga. Tiene que ser complicado, pero no imposible. Decidido por Tomás el 02/01/2027; antes, con todo. La selección es de cada evento.
- Provisional, la del primero: Básico y Lanza piedras hasta 4A o 4B, Flotador hasta 4A, Enfermo hasta 4B, Bolos hasta 5B, Puntero Láser hasta 5A y Cometa hasta 5C. En las simulaciones, en una seed como la del evento, todos pasan de la Calle; quien coloca bien gana alrededor de la mitad de las veces, y quien coloca sin fijarse, nunca, aunque 8 de cada 10 llegan al Campo.
- **La seed se elige:** con los mismos gatos, unas se ganan siempre y otras nunca. Claude prueba varias al azar y deja una intermedia en la base de datos del servidor, no en el repositorio. Provisional.
- No da experiencia, no suma estadísticas ni encuentra gatos, y no cuenta para el ranking global ni para el récord.
- **Premio:** los 5 primeros ganan para siempre el aspecto de ese evento, también los anónimos. Nadie más recibe nada, de momento.
- **Aspectos:** solo cambian el dibujo del gato. Se ponen y se quitan desde la Colección, con el botón «Aspecto» de la tarjeta, que solo sale si se tiene alguno.
- **Primer evento:** el Gato básico carey, con una gran mancha blanca en la barriga. Lo dibujó Claude a partir de una foto de Tomás, que lo aprobó. La foto no está en el repositorio, que es público.
- Con un solo aspecto hay un solo evento; para el siguiente hacen falta un aspecto nuevo y una versión nueva del juego.
- Provisional: en la partida del evento, los gatos y las mejoras que no da dicen «No disponible».
- Provisional: el botón «Evento» está debajo de «Ranking». La pantalla enseña el premio, el tiempo que queda, los 5 primeros y el puesto del jugador. Cuando no hay evento, enseña cómo terminó el último.
- Provisional: hace falta un nombre de jugador y conexión para empezar. Si se corta a mitad, el resultado espera en el dispositivo y se envía después, mientras siga abierto el evento.
- Provisional: la partida del evento no enseña su seed ni tiene botones amarillos. Haberlos usado antes no impide participar, porque todos juegan con lo mismo.
- Provisional: un aviso, con el panel de gato nuevo, anuncia el aspecto ganado en el menú principal. No se pone solo.
- Provisional: quitar a un jugador en `/admin` lo saca del ranking y de los eventos.
- **Técnica:** el calendario está en `Server/src/events.js`. También dice los gatos y las mejoras de cada uno, así que cambiarlos no pide compilar el juego. Si no hay una seed elegida, el servidor la sortea al abrirse el evento. No se sube `run.generation` en mitad de un evento: quien tenga otra versión ve que tiene que actualizar.
- `EventRuns`, en `Core`, guarda y envía el mejor intento; `EventScreen`, en `Canvas`, enseña el evento. Los aspectos están en `skins`, en `balance.json`, y cada uno es un prefab de `Resources/Skins`, con sus dibujos en `Sprites/Skins`. Añadir uno pide también otra edición en `ShortSave`. El README explica cómo añadir un evento y cómo probarlo sin tocar a los jugadores.
- **Versión de pruebas:** se compila con `TestBuild`, en `Editor`, y solo se sube a la página de pruebas de itch.io. Usa el servidor publicado, como decidió Tomás el 02/01/2027, en una zona aparte (`/test`), con una partida, un ranking y unos eventos propios.

### Controles en PC (§5)

| Entrada | Acción |
|---|---|
| Clic izquierdo | Tienda, habilidades, pausa, seleccionar, mejorar y vender tropa |
| Mantener clic izquierdo y arrastrar | Colocar una tropa; al soltar en un lugar no válido se cancela la compra. También mueve un gato distraído y, en las oleadas 3 y 7, un obstáculo |
| Clic derecho | Cancelar el arrastre |
| Rueda | Zoom |
| T / D / U | Tienda / vender tropa / mejoras de la tropa |
| Espacio | Alternar rápido, lento y pausa |
| Escape | Menú de pausa |
| F11 | Alternar entre pantalla completa y ventana, en cualquier pantalla del juego. Pedido por Tomás el 31/12/2026. Provisional: la ventana ocupa tres cuartos del monitor |
| Alt + D | Mostrar u ocultar los botones amarillos |

### Pantallas (§7, §8)

- **Hecho en la 0.3.0:** inicio, carga, menú principal, ajustes (idioma y pantalla completa), mejoras y panel de la tropa. Abrir las mejoras o los ajustes pausa la partida.
- **Flujo:** inicio (logo) → carga → menú principal → juego → modo libre. Ajustes y colección se abren desde el menú, el juego y el modo libre, y al cerrarse devuelven a la pantalla anterior.
- **HUD:** pausa arriba a la izquierda; fase, oleada, vida y dinero arriba a la derecha.

### Tutorial (0.9.0, §9.1)

Es necesario: en una prueba con otra persona, iba perdida al principio. Decidido por Tomás el 30/12/2026. El diseño lo propuso Claude y Tomás lo aprobó el 31/12/2026. Ese día dio la versión por buena.

- **Qué enseña:** el concepto del juego, cómo funciona el mapa, los enemigos, colocar un gato, su alcance y el árbol de mejoras, con la primera mejora del Gato básico. Pedido por Tomás.
- Lo explica el Gato básico, con su dibujo de siempre.
- **Mapa y oleadas:** un mapa fijo de la Casa, sin jefe, y tres oleadas de ratones, con 1 segundo entre ellos: 10 normales; 10, algunos con cinta; y 20, con cinta o con sartén. No se puede perder.
- **Dificultad:** 1 o 2 gatos sin mejorar tienen que ganar con facilidad. Pedido por Tomás. Por eso sus ratones tienen la mitad de vida. El equilibrio de las partidas normales no cambia.
- **Cuándo sale:** la primera vez que se pulsa «Jugar», después de la escena 1, que no se repite al empezar la partida. A quien ya había jugado no le sale. El botón «Tutorial» del menú principal lo repite cuando se quiera.
- Se puede saltar en cualquier momento.
- Empieza parado. La primera oleada sale cuando el jugador pulsa el botón de velocidad.
- Al terminar se elige «Jugar» o «Menú principal», y se avisa de los jefes y de que no deben llegar a la comida.
- **Qué se conserva:** la experiencia y la mejora, solo la primera vez. No suma estadísticas ni victorias, ni desbloquea gatos.
- **Provisional, propuesto por Claude al programarlo:**
  - El primer gato tiene que alcanzar al menos 1,5 casillas de camino. Si no, no se coloca y lo explica.
  - La lección de la mejora llega con 3 ratones debilitados y experiencia suficiente. Si la primera oleada acaba antes, se da la que falte.
  - Hasta aprender la mejora solo se puede hacer lo que pide cada paso. Después se puede colocar, mejorar y vender con libertad.
  - Si se sale a mitad de la primera vez con «Menú principal», cuenta como saltado. Si se cierra el juego, vuelve a salir.
  - Al saltarlo desde el botón del menú se vuelve al menú; la primera vez, empieza la partida.
  - Los enemigos vistos en él no repiten su aviso en la primera partida.
- **Técnica:** `Tutorial.cs`, en `Core`, decide los pasos y qué se puede hacer en cada uno. `TutorialGuide`, en `Tutorial`, dentro de `Canvas`, lo enseña: `Pages` tiene el texto de cada paso y lo que señala. El mapa y las oleadas están en `tutorial`, en `balance.json`.

### Animaciones (0.8.5)

Hecho a partir de la hoja de ruta, con propuestas de Claude; Tomás dio la versión por buena el 31/12/2026. Los valores son provisionales.

- **Los dibujos no cambian.** Cada uno se dibuja sobre una malla de 16 × 16 cuadros que se dobla: patas, cola, cabeza, alas, orejas y brazo se mueven por separado. Sirve también para las variantes y las mejoras, sin dibujar fotogramas.
- **Solo cambia cómo se ve:** ni las reglas, ni el equilibrio, ni las seeds. No se sube `run.generation`.
- **Enemigos y jefes:** las patas siguen el camino que recorren, así que van más rápido o más lento con ellos y se paran si se paran. Los que vuelan aletean, los vehículos traquetean y el espantapájaros va a saltos.
- **Al recibir un golpe** que les quita al menos un 3 % de la vida se encogen un momento; el niño, no, por su tono.
- **Al debilitarse** dan un saltito, caen sentados con las estrellas y se desvanecen. El niño bosteza y se va, como antes.
- **Gatos:** respiran, parpadean, mueven la cola y se lanzan hacia el enemigo más cercano al atacar. Rebotan al colocarlos, moverlos o mejorarlos, y se estiran al despertar. El Puntero Láser no parpadea, porque lleva gafas.
- **En pausa** los enemigos se paran, pero todos siguen respirando.
- **Técnica:** `Motion.cs`, en `Core`, calcula la malla sin usar Unity y tiene pruebas. `movement.json` dice, para cada dibujo, dónde está cada parte y cuánto se mueve. `PuppetView` lo dibuja: copia el sprite, el color y el orden de `body`, que queda oculto. Un gato o un enemigo nuevo necesita su entrada en `movement.json`, y una prueba lo avisa; un gato, además, sus ojos cerrados, en `lids`, y los que miran arriba, en `gazes`.
- `Design/Animaciones/Fuentes` tiene lo que dibuja los ojos cerrados y los distraídos, la nube y las mitades del candado, y una vista previa sin Unity.

### Sonido (§2.8)

Música ambiental relajada. Programada en la 0.8.0, que empezó Tomás el 30/12/2026. El encargo es `Design/Sonido/PROMPT.md`. La 0.8.1 añade 55 sonidos, con el encargo `Design/Sonido/PROMPT-0.8.1.md`.

- Una música por fase, 5 en total con la del modo infinito, todas de la familia de «Patio de vecinos». Decidido por Tomás el 30/12/2026.
- Cada música tiene tres capas que suenan a la vez: calma, oleada y jefe.
- Los 23 primeros efectos los eligió Tomás el 30/12/2026, entre los que propuso Claude. Los 55 de la 0.8.1, también: 46 efectos, 4 sonidos continuos y 5 ambientes. Descartado: un sonido para el gato que se despierta.
- Las pistas están en `Resources/Audio`. `Design/Sonido` tiene la lista, el código que las genera y el encargo.
- **Música:** calma entre oleadas; calma y oleada durante la oleada; las tres con un jefe en el mapa, un 6 % más rápidas y agudas. La velocidad de la partida no la cambia. Las capas entran y salen en 0,5 segundos, y una fase da paso a la siguiente en 1.
- **Provisional:** en pausa, también con la velocidad en «parado», la música suena al 50 %.
- **Provisional, propuesto por Claude y avisado a Tomás el 30/12/2026:**
  - En el menú principal suena la calma de la Calle.
  - El Músico no suena al atacar, porque no ataca.
  - Hámster, topillo y ratón de gabardina suenan como el ratón al debilitarse; palomas, pato, gallina y pollito, como el pájaro. La gabardina tiene su propio sonido desde la 0.8.1.
  - Soltar un gato sobre la tienda o el resto de la interfaz cancela sin sonar; sobre el mapa, donde no se puede, suena `denied`.
- **Jefes (0.8.1):** cada uno suena al hacer lo suyo, y todos comparten el sonido de debilitarse.
- **Sonidos continuos (0.8.1):** robot aspirador, coche con música, tractor y hámster suenan mientras haya uno en el mapa, una sola vez aunque haya varios. Entran y salen en 0,3 segundos y se callan en pausa. La velocidad de la partida no los cambia. El coche va a compás con la música.
- **Ambiente (0.8.1):** uno por fase y otro del modo infinito, debajo de la música, a un volumen de 0,3. Cambia en 1 segundo, baja al 50 % en pausa y no suena en el menú.
- **Provisional, de la 0.8.1, propuesto por Claude en el encargo:**
  - Si el jefe se debilita al acabar la fase, `phase_cleared` o `victory` suenan 1,2 segundos después de `boss_weakened`. En el modo infinito, el fin de esa oleada no suena.
  - El bulldog ladra al perder el 25, el 50 y el 75 % de la vida. El espantapájaros susurra cuando alcanza al primer gato y, mientras quede alguno, cada 8 segundos.
  - El coche sube del 50 al 100 % de su volumen según avanza, y el tono del hámster sube hasta 1,5 veces con su velocidad.
  - `danger` suena una vez por partida, al llegar al 80 % de las presas. `record`, 1,5 segundos después de `defeat`.
  - `pigeon_coo` no se repite antes de 1,5 segundos, ni `duck_quack` antes de 2.
  - El ambiente lo controla el volumen «Efectos».
- **Para que no canse:** los efectos que se repiten varían de tono al azar, entre 0,93 y 1,07. El mismo no se repite antes de 0,06 segundos, y suenan como mucho 4 iguales y 16 en total; los de los momentos de la partida y las habilidades suenan siempre. Valores provisionales. Ese azar no es el de la partida.
- **Ajustes:** dos volúmenes, «Música» y «Efectos», de 0 a 100. Empiezan en 60 y 70 y se guardan con el idioma, no en `progress.json`.
- **Técnica:** `GameSound`, `MusicPlayer`, `LoopPlayer` (los continuos) y `AmbientPlayer`, en el objeto `Sound` de la escena, reproducen todo; ahí se elige qué suena, a qué volumen y con qué gato o enemigo. `SoundRules.cs` no usa Unity y tiene pruebas: `SoundWatch` compara la partida con el fotograma anterior, para lo que no tiene evento, y `SoundQueue` guarda los sonidos que esperan. `Effect` conserva sus números: los nuevos van al final. `Core` no sabe nada del sonido. Todo botón nuevo lleva `ButtonSound`; los que salen de `Text button` ya lo tienen. Un gato o un enemigo nuevo sin sonido no suena, y una prueba lo avisa.
- Todo recurso de sonido debe ser gratuito y permitir el uso comercial. La licencia de cada uno está en «Licencias», en `README.md`. El juego se distribuirá al menos en Itch.io, sin buscar beneficio. Decidido por Tomás el 30/12/2026.

## Hoja de ruta (§2.9)

| Versión | Alcance | Estimación |
|---|---|---|
| 0.1.0 | Movimiento de enemigos, ataque de tropas, fases de combate, interfaz inicial | 8 semanas |
| 0.2.0 | Clases de tropas y sus mecánicas, ataque según el entorno, dificultad progresiva | 12 semanas |
| 0.3.0 | Todas las interfaces y mejora individual de tropas | 4 semanas |
| 0.4.0 | Motor de mapas procedurales y restricciones por dificultad | 6 semanas |
| **0.4.1** | Gatos que se distraen y obstáculos que se mueven. Añadida por Tomás el 30/12/2026 | Sin definir |
| **0.5.0** | Coste de cada rama según su fuerza, colección de gatos y modo libre. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.6.0** | Gatos Bolos, Músico y Puntero Láser, tienda nueva, candados, desbloqueo y aviso de gato nuevo. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.6.5** | Gatos Surfista, Cometa y OVNI, y ramas B y C del flotador. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.0** | Pantalla de estadísticas. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.1** | Los 4 jefes de la Casa. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.2** | Los 4 jefes de la Calle. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.3** | Los 4 jefes del Parque. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.4** | Los 4 jefes del Campo. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.7.5** | Los 6 enemigos comunes nuevos, con sus variantes, y la regla de aparición por fases. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.8.0** | Música y los 23 primeros efectos de sonido. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.8.1** | 55 sonidos nuevos. El encargo es `Design/Sonido/PROMPT-0.8.1.md`. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.8.5** | Animaciones: movimiento más natural de gatos, enemigos y jefes, el candado que se rompe, el gato dormido y el gato distraído. Decidido por Tomás el 30/12/2026 | Sin definir |
| **0.8.6** | Las 6 escenas que cuentan la historia, con sus sonidos. Decidido por Tomás el 31/12/2026 | Sin definir |
| **0.9.0** | Tutorial y frase de cada gato en la tienda. Decidido por Tomás el 30/12/2026 | Sin definir |
| **1.0** | Revisión general del proyecto y del equilibrio, compilación para Windows y distribución en itch.io, declarando el uso de IA. Los cambios están en «Mejoras de la 1.0». Decidido por Tomás el 30/12/2026 y cerrada el 31/12/2026 | Sin definir |
| **1.1** | Versión web, para PC y móvil: rendimiento, guardado en el navegador, exportar e importar la partida, y controles e interfaz para móvil. Sin cuentas ni datos del jugador. Decidido por Tomás el 30/12/2026 y cerrada el 31/12/2026 | Sin definir |
| **1.2** | Un servidor gratuito que guarda la partida del jugador, con el mismo acceso en la web y en Windows, y el paso de las partidas que iban en un código. Decidido por Tomás el 31/12/2026 y cerrada el 01/01/2027 | Sin definir |
| **1.2.1** | Pestaña de habilidades junto a la tienda, con sus iconos, y número de versión en el menú principal. Decidido por Tomás y cerrada el 01/01/2027 | Sin definir |
| **1.3** | Ranking global, con filtro de insultos, bloqueo por los botones amarillos y una página para quitar jugadores. Decidido por Tomás el 01/01/2027 y cerrada el 02/01/2027 | Sin definir |
| **1.4** | Eventos de 7 días, con un aspecto de gato para los 5 primeros. Decidido por Tomás y cerrada el 02/01/2027 | Sin definir |

Plataforma: Windows en la 1.0 y web, también para móvil, en la 1.1. La 1.2 une el progreso de las dos. Decidido por Tomás el 30/12/2026. Las apps nativas de móvil y la versión de Switch siguen sin versión asignada (§2.2).

## Técnica

Salvo el motor, los gráficos y los textos, esta sección es una propuesta de Claude.

- **Motor:** Unity 6.7 LTS con C#. Decidido por Tomás el 29/12/2026. La revisión exacta será la que figure en `ProjectSettings/ProjectVersion.txt` cuando exista el proyecto.
- **Gráficos:** 2D inicialmente. Decidido por Tomás el 29/12/2026.
  - El diseño de escenarios e interfaz lo aprobó Tomás el 30/12/2026. La guía y las capturas están en `Design/Graficos`. Los escenarios y la interfaz ya están en el juego.
  - Tipografías: Lilita One en títulos, botones y cifras, y Nunito ExtraBold en el resto. Aceptadas por Tomás el 30/12/2026. Su licencia está anotada en el README.
  - La interfaz usa las piezas de `Sprites/Interface`. Qué pieza va en cada caso, y los colores, están en `Design/Graficos/README.md`: un solo botón rojo por pantalla, verde para mejorar o comprar y azul para la velocidad y la seed.
  - El mapa se dibuja por capas. `MapPicture`, en C# puro, decide qué pieza va en cada sitio; `BoardView` solo la coloca. La decoración está en `scenery.json` y no cambia las reglas.
  - La decoración tiene su propio azar, que sale del número del mapa: el mismo mapa se ve siempre igual, y cambiarla no obliga a subir `run.generation`.
  - El comedero se dibuja en la última casilla de la cuadrícula, para que la tienda no lo tape. Ahí está también la meta (`Route.Goal`): quien llega al comedero cuenta como escapado en ese momento. Hasta el 30/12/2026 la meta estaba una casilla más allá, y un gato podía debilitar a un ratón que ya parecía escapado.
- **Textos:** idea de Tomás, cerrada el 29/12/2026.
  - Cada texto tiene un código único y legible, como `tienda.comprar`.
  - Un método propio recibe solo el código, `Texto("tienda.comprar")`, y lee por dentro la variable global de idioma.
  - Hay un archivo por idioma. Si falta una traducción, se muestra el código.
  - Al cambiar de idioma, los textos en pantalla se actualizan sin reiniciar.
  - No se usa el paquete Localization de Unity.
  - La primera vez, el juego sale en el idioma del dispositivo: español, chino o japonés, e inglés para todos los demás. Después recuerda el que elija el jugador. Decidido por Tomás el 02/01/2027, en la 1.4; antes empezaba siempre en inglés. Provisional: a quien ya jugaba sin haberlo cambiado nunca se le queda en inglés; el catalán, el gallego y el euskera cuentan como español, y el chino tradicional, como simplificado. El chino y el japonés se añadieron en la 1.0. Decidido por Tomás el 31/12/2026. Provisional: el chino es el simplificado.
  - Un texto nuevo va en los cuatro archivos: `en`, `es`, `zh-CN` y `ja`. En chino y en japonés no lleva espacios, porque Unity parte la línea en ellos. «Felipesos» y «King of the Street» no se traducen.
  - Las traducciones al chino y al japonés son de Claude; falta que las revise alguien nativo.
  - El chino y el japonés usan tipografías propias, en `Resources/Fonts`, que dice cada archivo de textos en `titleFont` y `bodyFont`. Las crea `Tools/Fonts/build.py`. Todo `Text` lleva el componente `LanguageFont`, que cambia la suya, y una prueba lo avisa.
- **Escena:** `Main.unity` tiene la cámara, el tablero y el Canvas con todas las pantallas; los gatos, los enemigos, las casillas y las tarjetas son prefabs. Pedido por Tomás el 29/12/2026, para editarlo todo en el Inspector. Los tamaños, colores, posiciones y dibujos van en la escena y en los prefabs, no en el código. Por código solo se crea lo que depende de los datos o de la partida: piezas del mapa, unidades, tarjetas de la tienda, pestañas y botones de los diálogos. `Catalog` relaciona cada `id` de `balance.json` con su prefab.
- **Lo que es de desarrollo:** todo botón o mensaje para probar el juego se ve de amarillo chillón, `#FFFF00`, para que no se confunda con el resto. Pedido por Tomás el 30/12/2026. Los botones usan el prefab `Yellow button` y van dentro de un objeto `Development`, que está oculto al abrir el juego. Alt + D los muestra y los vuelve a ocultar, también en la versión pública. Decidido por Tomás el 31/12/2026; sustituye a la tecla C. «Reiniciar todo» pide confirmación antes de borrar el progreso, para que nadie lo pierda sin querer; decidido por Tomás el 31/12/2026. Ese amarillo no se usa en nada más.
- **Separación:** las reglas del juego (combate, oleadas, economía, mejoras) van en C# puro, sin depender de Unity, para poder probarlas con .NET. Unity se ocupa de pantalla, sonido y entrada.
- **Azar:** mapas y oleadas salen de la seed de la partida, con `SeededRandom`. Cada mapa y cada oleada tienen su propia secuencia, para que nada de lo que haga el jugador cambie lo que viene después.
- **Progreso:** se guarda en `progress.json`, en la carpeta de datos del usuario, con un número de versión y una copia de la vez anterior. Al cambiar el formato, sube `Progress.CurrentVersion` y convierte las versiones anteriores en `Progress.FromFile`. La versión 3 añadió las victorias y el récord. La 4 añadió los gatos desbloqueados y las entradas en cada zona. La 5 añadió las estadísticas. La 6 añadió los jefes que el jugador ya ha visto. La 7 añadió los enemigos comunes ya vistos. La 8 añadió las escenas de la historia ya vistas. La 9 añadió si se ha visto el tutorial. La 10 añadió la mejor partida para el ranking, cómo quiere salir el jugador y si ha usado los botones amarillos. La actual es la 11, que añade los aspectos ganados y los puestos.
- **Unity y git:** cada archivo de `Assets/` se sube con su `.meta`. No se suben `Library/`, `Temp/` ni compilaciones.
- **Idioma:** código en inglés; documentación, commits y pull requests en español.
- **Historia de versiones:** cada vez que se pasa a una versión nueva, se actualiza `README.md` con todos los cambios de la que se acaba de cerrar. Por ejemplo, al pasar a la 0.5.0 se completa la anterior. Decidido por Tomás el 30/12/2026.
  - En «Historia de las versiones», su apartado recoge lo añadido, los valores, los cambios durante el desarrollo y lo comprobado.
  - En «Resumen del desarrollo» se ponen al día la situación, la tabla de versiones, lo que tiene el juego y los cambios respecto al GDD.
  - Se hace antes de empezar el trabajo de la versión nueva, o en su primer pull request.
- **Novedades en itch.io:** cada vez que se termina o se da por cerrada una versión, se actualizan sus novedades en la página del juego. Decidido por Tomás el 02/01/2027.
  - Se hace desde el Brave de Tomás, con la extensión Claude in Chrome, en el [editor de la página](https://itch.io/game/edit/5858813): «Details», «Description», apartado «Patch notes». El navegador integrado no pasa la verificación de itch.io.
  - Las novedades de la versión nueva sustituyen a las de la anterior, en inglés. El resto de la descripción no se toca.
  - Solo se cuenta lo que es útil para el jugador y va a ver en el juego. Nada de detalles técnicos ni de cambios internos, como el servidor, las pruebas o las herramientas de desarrollo.
  - Provisional, propuesto por Claude: antes de pulsar «Save» se le enseña el texto a Tomás, porque la página es pública, y se comprueba que los archivos de esa versión ya están subidos.
- **Pruebas:** todo cambio en las reglas lleva las suyas. Se pasan con `dotnet run --project Tools/CoreTests`; el README explica cómo simular partidas para ver el equilibrio.

## Pendiente de decidir

Al resolver un punto, pásalo a su sección y bórralo de aquí.

**Antes de la 0.1.0**

- Dinero inicial, precio de las tropas y vida base de los enemigos.
- Cantidad de enemigos por oleada.
- Recompensa por superar oleadas y fases.
- Contador de presas escapadas de 0 a 100 (§2.1) o vida que baja desde 100 (§7).
- Desde dónde se mide el alcance. Desde el centro del gato, un alcance de 1 apenas toca el camino de la casilla vecina.
- Qué pasa con las tropas, el dinero y las presas escapadas al cambiar de fase.

**De la 0.3.0** (el juego usa valores provisionales, marcados arriba. Tomás decidió el 31/12/2026 publicar la 1.0 con ellos)

- La activa está en la rama C, como en las tablas, pero §4.1 la sitúa por lo general en la central.
- Si rifle, escopeta y francotirador de juguete encajan.
- Reparto de la experiencia entre tiers: el cuarto llega en 10 a 20 partidas, y el quinto, en 30 a 49.
- Valor de venta. Los precios de los tiers 3, 4 y 5 son provisionales: básico 180, 420 y 3600 (3960 en 5A); lanza piedras 150, 350 y 3000; enfermo y flotador 140, 320 y 2700.
- Valores de Caza (100 de daño) y Bombardeo (150 de daño y 1,5 casillas). Los propuso Claude porque los del GDD (15 y 10) hacían poco en las fases finales; falta que Tomás los confirme.
- Curva de la reducción de experiencia por número de gatos. Quien solo mejora gatos básicos tarda ahora más de 70 partidas en completar la primera rama, porque el jefe se le escapa antes; quien usa los cuatro tipos, entre 39 y 49.

**De la 0.6.0 y la 0.6.5**

- Si bajan los costes en experiencia de los gatos actuales, como explica «Gatos nuevos». Con los diez gatos en juego, colocando bien, la primera rama del básico y del flotador llega hacia las 60 partidas, por encima de las 50 que quiere Tomás.

**Sin fecha**

- Si §6 dice «contrapicado» por error: §2.5 dice «picado».
