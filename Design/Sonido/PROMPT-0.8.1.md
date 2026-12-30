# Pasamos a la 0.8.1: 55 sonidos más

Soy Tomás y con esto empieza la 0.8.1. Añade al juego los 55 sonidos que elegí después de la 0.8.0: ataques, impactos, habilidades, jefes, enemigos, interfaz y ambiente. Hay que ampliar el sistema de la 0.8.0, no hacer otro.

**Antes de empezar:** comprueba que la 0.8.0 está en `main`. Si no lo está, para y dímelo. Lee `CLAUDE.md`, sobre todo «Sonido», y `Design/Sonido/README.md`. Para oír cada sonido, abre `Design/Sonido/faltan.html`. Trabaja en una rama que salga de `main` y comprueba que los nombres de este encargo siguen siendo los del código.

Lo marcado como «Provisional» lo propuso Claude: úsalo así, anótalo como provisional en `CLAUDE.md` y avísame.

## Las pistas

Ya están en `Assets/KingOfTheStreet/Resources/Audio`, con sus `.meta`: 50 en `Effects` y 5 en `Ambient`. Son propias, sin licencias de terceros, y su licencia está en el README. No las cambies: si alguna no encaja, dímelo.

El volumen de las tablas es el de cada sonido en `GameSound`, relativo al del control «Efectos».

## 1. Ataques e impactos

| Archivo | Cuándo suena | Dónde engancharlo | Volumen |
|---|---|---|---|
| `kite_attack` | Ataque del Cometa | `Attacks`, `kite_cat`. Sustituye a `scratch` | 0,4 |
| `surf_attack` | Ataque del Surfista | `Attacks`, `surf_cat`. Sustituye a `splash` | 0,45 |
| `ufo_attack` | Ataque del OVNI | `Attacks`, `ufo_cat`. Sustituye a `laser` | 0,45 |
| `stone_hit` | La piedra o el corcho da en un enemigo | Evento nuevo en `GameSession`, en `Hit`, si el golpe es del `stone_cat` | 0,45 |
| `ball_hit` | La bola de Bolos toca a un enemigo | Evento nuevo en `GameSession`, por cada enemigo que toca una `Ball` del `bowling_cat` | 0,55 |

- Los eventos nuevos dicen qué ha pasado en la partida, no qué suena.
- `Hit` sirve igual para los disparos con proyectil y para los que dan al momento. Un golpe que alcanza a varios enemigos suena una vez.
- La bola de «Pleno» también usa `ball_hit`.

## 2. Habilidades activas

Cada una sustituye a `ability`. Añade a `GameSound` una lista `Abilities`, como `Attacks`, con el `id` de `AbilityData`. Se consulta en `AbilityUsed`, con `session.AbilityOf(troop)`. Una habilidad que no esté en la lista sigue sonando con `ability`.

| Archivo | Habilidad (`id`) | Volumen |
|---|---|---|
| `ability_hunt` | Caza (`hunt`) | 0,85 |
| `ability_bombardment` | Bombardeo (`bombardment`) | 0,9 |
| `ability_bile` | Bilis (`bile`) | 0,8 |
| `ability_big_wave` | Gran ola (`big_wave`) | 0,85 |
| `ability_strike` | Pleno (`strike`) | 0,9 |
| `ability_red_dot` | Punto rojo (`red_dot`) | 0,7 |
| `ability_concert` | Concierto (`concert`) | 0,9 |
| `ability_whirl` | Torbellino (`whirl`) | 0,8 |
| `ability_party` | Fiesta en la playa (`party`) | 0,85 |
| `ability_mothership` | Nave nodriza (`mothership`) | 0,9 |

`GameSound.Play` calla el sonido del botón cuando suena `Effect.Ability`. Las habilidades nuevas tienen que hacer lo mismo.

## 3. Jefes

| Archivo | Cuándo suena | Dónde engancharlo | Volumen |
|---|---|---|---|
| `boss_weakened` | Se debilita cualquier jefe | `EnemyWeakened`, si `IsBoss` | 0,9 |
| `poodle_dash` | El caniche acelera | Al empezar `IsDashing` | 0,65 |
| `mop_push` | La fregona mueve a un gato | `TroopShoved`, con la fregona en el mapa | 0,65 |
| `toy_car_horn` | El coche teledirigido duerme a los gatos | `BossLulled` | 0,6 |
| `truck_bag` | El camión suelta una bolsa | Bolsa nueva en `Bags` | 0,65 |
| `parcel_drop` | El repartidor deja un paquete | `ParcelsChanged`, solo si hay más `Parcels` que antes | 0,6 |
| `umbrella_open` | El peatón abre el paraguas | Al empezar `HasUmbrella` | 0,7 |
| `crow_fly` | El cuervo alza el vuelo | Al empezar `IsFlying` | 0,65 |
| `kid_laugh` | El niño saluda a un gato | `TroopShoved`, con el niño en el mapa | 0,6 |
| `bulldog_bark` | El bulldog acelera | Al perder el 25, el 50 y el 75 % de la vida. Provisional | 0,7 |
| `net_catch` | El señor de la perrera se lleva a un gato | `TroopCaught` | 0,7 |
| `wolf_howl` | El lobo aúlla | `BossHowled` | 0,75 |
| `scarecrow_whisper` | El espantapájaros alcanza a un gato | Al entrar el primer gato en su `silenceRange` y, mientras quede alguno, cada 8 segundos. Provisional | 0,7 |
| `bear_eat` | El oso se para a comer | Al empezar `IsEating` | 0,6 |
| `bear_drops_pot` | El oso pierde el tarro | `PotDropped` | 0,75 |

- Donde no hay evento, `GameSound` compara el estado con el del fotograma anterior, o se añade un evento a `GameSession`. Elige lo más sencillo.
- **Jefe debilitado y fin de fase:** en las 4 fases ocurren a la vez. Suena primero `boss_weakened`, y `phase_cleared` o `victory`, 1,2 segundos después. Provisional. En el modo infinito suena solo `boss_weakened` en ese momento.

## 4. Sonidos continuos

Se repiten sin corte. Suenan mientras haya uno de su tipo activo en el mapa, una sola vez aunque haya varios, y entran y salen en 0,3 segundos.

| Archivo | De quién | Cómo cambia | Volumen |
|---|---|---|---|
| `vacuum_hum` | Robot aspirador (`robot_vacuum`) | No cambia | 0,28 |
| `loud_car_beat` | Coche con música (`loud_car`) | Del 50 al 100 % del volumen, según lo que lleva recorrido del camino. Provisional | 0,45 |
| `tractor_engine` | Tractor (`tractor`) | No cambia | 0,35 |
| `hamster_roll` | Hámster en su bola (`hamster`) | `pitch` de 1 a 1,5, según el `Roll` del más rápido. Provisional | 0,25 |

- **El coche va a compás con la música.** El archivo dura 4 pulsos a 110,24 por minuto, que es el ritmo de la Calle con jefe. Empieza en un pulso de la música, calculado con `timeSamples` de la capa `_calm`: en la Calle, un pulso son 60 / 104 segundos del archivo. En el modo infinito la música va a 86 pulsos, así que el `pitch` del coche es 86 / 104.
- En pausa se callan. La velocidad de la partida no los cambia.
- No cuentan para los límites de `EffectLimiter`.

## 5. Enemigos comunes

| Archivo | Cuándo suena | Dónde engancharlo | Volumen |
|---|---|---|---|
| `coat_open` | Se abre la gabardina | `Weakened`, `trench_coat`. Sustituye a `mouse_weakened` | 0,55 |
| `pigeon_coo` | Sale una bandada | `EnemyAppeared`, `pigeon`. Una vez por bandada | 0,45 |
| `duck_quack` | Sale un pato, o algo le resbala | `EnemyAppeared` y `EnemyShruggedOff`, `duck` | 0,5 |
| `vole_dig` | El topillo se entierra | `EnemyBurrowed` | 0,5 |
| `vole_surface` | El topillo sale | `EnemySurfaced` | 0,5 |
| `egg_laid` | La gallina pone el huevo | Huevo nuevo en `Eggs` | 0,55 |
| `egg_hatch` | Sale el pollito | `EnemyAppeared`, `chick` | 0,5 |

Para que no cansen, cada sonido puede tener su propio tiempo mínimo de repetición, en el Inspector. Provisional: 1,5 segundos para `pigeon_coo` y 2 para `duck_quack`. Los demás conservan los 0,06.

## 6. Partida e interfaz

| Archivo | Cuándo suena | Dónde engancharlo | Volumen |
|---|---|---|---|
| `countdown` | Los 3 últimos segundos antes de la oleada | En `Waiting`, cuando `WaitTime` baja de 3, 2 y 1. No suena en pausa ni al adelantar la oleada | 0,5 |
| `danger` | Quedan pocas presas para perder | Cuando `Escaped` llega al 80 % de `MaxEscaped`. Una vez por partida. Provisional | 0,8 |
| `victory` | Se gana la partida | Paso a `Won`. Sustituye a `phase_cleared` | 0,95 |
| `record` | Récord del modo infinito | Al perder con `IsNewRecord`, 1,5 segundos después de `defeat`. Provisional | 0,85 |
| `enemy_new` | Aviso de enemigo nuevo | Cuando `EnemyNotice` enseña cada recuadro | 0,6 |
| `prop_move` | Se mueve un obstáculo | `PropMoved` | 0,65 |
| `shop_open` | Se abre la tienda | `Hud.ToggleShop` | 0,5 |
| `shop_close` | Se cierra la tienda | `Hud.ToggleShop` | 0,5 |
| `upgrade_ready` | Hay experiencia para canjear una mejora | `UnlockReached` | 0,7 |

- `shop_open` y `shop_close` suenan también con la tecla T, y callan el sonido del botón.
- Suenan siempre, sin contar los límites: `boss_weakened`, `danger`, `victory`, `record`, `countdown` y las habilidades.
- El tono varía al azar en los ataques, los impactos y los enemigos comunes. En los demás, no.

## 7. Ambiente

| Archivo (`Audio/Ambient`) | Fase (`id`) | Contenido |
|---|---|---|
| `ambient_house` | Casa (`house`) | Reloj y nevera |
| `ambient_street` | Calle (`street`) | Tráfico lejano |
| `ambient_park` | Parque (`park`) | Agua y hojas |
| `ambient_countryside` | Campo (`countryside`) | Viento |
| `ambient_night` | Modo infinito (`night`) | Búhos y grillos |

- Suena debajo de la música durante toda la fase, en bucle, con volumen 0,3. Si tapa algo, bájalo antes que cambiar otra cosa.
- Al cambiar de fase, un fundido de 1 segundo, como la música. En pausa, al 50 %. En el menú no suena.
- Lo controla el volumen «Efectos». Provisional.
- Son archivos comprimidos, sin precarga y de 12 segundos. Cárgalos y descárgalos como hace `MusicPlayer`.

## Descartado

«Gato que se despierta»: al recolocar un gato dormido no suena nada nuevo. No crees un sonido para eso.

## Cómo hacerlo

- `Effect` conserva sus números, porque la escena los guarda: los nuevos van al final.
- Qué archivo y qué volumen tiene cada cosa se elige en el Inspector, en el objeto `Sound` de `Main`. No va escrito en el código.
- Lo que no dependa de Unity va en `SoundRules`, con sus pruebas. Actualiza la que dice que al ganar suena `PhaseCleared`.
- `Core` no sabe nada del sonido: no le añadas referencias a Unity.
- El azar del sonido no es el de la partida: la misma seed debe dar los mismos mapas y oleadas.
- Al salir al menú, saltar de fase o repetir el mapa no puede quedarse ningún sonido continuo, ni sonar después uno que estaba esperando.

## Límites

- No cambies las reglas, `balance.json`, los mapas ni `run.generation`.
- No añadas paquetes a Unity ni sonidos de terceros.
- No adelantes las animaciones de la 0.8.5.

## Terminado cuando

- Los 55 sonidos suenan en su momento, y con 15 gatos y un jefe a velocidad rápida se sigue oyendo la música.
- Los continuos y el ambiente no tienen cortes y se callan cuando toca.
- El coche con música va a compás en la Calle y en el modo infinito.
- Pasa `dotnet run --project Tools/CoreTests`.
- `CLAUDE.md` describe lo nuevo en «Sonido», con lo provisional marcado, y tiene la 0.8.1 en «Estado» y en la hoja de ruta. `README.md` cierra la 0.8.0 y cuenta la 0.8.1.
- El pull request dice qué se probó y qué debo comprobar yo en el editor, de oído. No des por probado lo que no se ha escuchado. La fusión la hago yo.
