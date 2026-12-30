# Encargo: integrar la música y los efectos

**Aparcado hasta la 0.8.0.** No lo sigas hasta que Tomás diga que se pasa a esa versión.

Añade al juego la música y los efectos que Tomás eligió el 30/12/2026. Las pistas ya están en `Assets/KingOfTheStreet/Resources/Audio`, con sus `.meta`. Lee antes `CLAUDE.md` y `Design/Sonido/README.md`, que dice qué es cada archivo y con qué volumen suena. Para oír el resultado que se busca, abre `Design/Sonido/index.html` y juega la «Oleada de prueba».

Trabaja en una rama que salga de `main`. Los nombres de este encargo son los del código a 30/12/2026: comprueba que siguen igual y si los jefes, enemigos o gatos añadidos después necesitan algún sonido.

## Antes de empezar, pregunta a Tomás

1. Qué suena en el menú principal. Propuesta: la capa `_calm` de la Calle.
2. Qué suena al atacar con los cuatro gatos sin efecto propio. Propuesta: Surfista, `splash`; Cometa, `scratch`; OVNI, `laser`, y el Músico, nada, porque la música ya lo acompaña.

Si no contesta, usa la propuesta, márcala como provisional en `CLAUDE.md` y avisa.

## 1. Música

- Las tres pistas de una fase suenan a la vez y sincronizadas. Prográmalas con `AudioSource.PlayScheduled` y la misma hora de `AudioSettings.dspTime`, en bucle, y sube o baja solo su volumen. No las pares y arranques por separado: se desfasan.
- Espera a que las tres estén cargadas antes de programarlas. Se importan con `Load In Background` y sin precarga, así que hay que llamar a `LoadAudioData`. Descarga las de la fase anterior.
- La fase da el nombre del archivo: `session.Phase.id`.

| Momento | Capas |
|---|---|
| `SessionState.Waiting` | `_calm` |
| `SessionState.Fighting` | `_calm` y `_wave` |
| Con un jefe en el mapa | Las tres, y las tres con `pitch` 1,06 |

- El cambio de capas es un fundido de unos 0,5 segundos, y el de fase, de 1 segundo.
- El momento se mira en el estado de la partida en cada fotograma, no en los eventos, como ya hace `GameRoot` con los gatos dormidos. Así no se queda una capa puesta por un camino no previsto: saltar de fase, repetir el mapa o volver al menú.
- La velocidad de la partida no cambia la de la música. En pausa, sigue sonando al 50 %. Provisional.

## 2. Efectos

Engánchalos a lo que ya existe. `GameSession` avisa con eventos de casi todo:

| Evento o lugar | Efecto |
|---|---|
| `TroopAttacked` | El del tipo de gato: básico, `scratch`; lanza piedras, `throw`; enfermo, `stain`; flotador, `splash`; Bolos, `bowling_ball`; Puntero Láser, `laser` |
| `EnemyWeakened` | `mouse_weakened` o `bird_weakened`. Un jefe no usa ninguno de los dos: ya suena `wave_cleared` o `phase_cleared` |
| `EnemyEscaped` | `enemy_escaped` |
| `TroopDistracted` | `cat_asleep` |
| `AbilityUsed` | `ability` |
| `BossAppeared` | `boss` |
| `CatFound` | `new_cat` |
| Paso a `Fighting` | `wave_start` |
| De `Fighting` a `Waiting` | `wave_cleared` |
| Paso a `PhaseCleared` o `Won` | `phase_cleared` |
| Paso a `Lost` | `defeat` |
| `PlaceTroop`, si coloca | `place_cat`, y `meow` 0,15 segundos después |
| `Upgrade` y canje de una mejora, si se hacen | `upgrade` |
| `Sell`, si vende | `sell` |
| Soltar donde no se puede, o pulsar una tarjeta sin Felipesos | `denied` |
| Cualquier otro botón | `button` |

- `StateChanged` da el estado nuevo, no el anterior: guárdalo para distinguir los pasos.
- Un botón que ya tiene su efecto, como mejorar o vender, no suena además con `button`.
- **Que no canse ni sature:** cada vez que suene, varía el tono al azar entre 0,93 y 1,07, salvo en los de momentos de la partida y los botones. El mismo efecto no se repite antes de 0,06 segundos, y suenan como mucho 4 iguales y 16 en total. Si se supera, se descarta el nuevo; los de momentos de la partida suenan siempre. Valores provisionales.
- Los límites cuentan en tiempo real, no en tiempo de partida: a velocidad rápida hay el doble de ataques.
- Ese azar es solo de sonido. No uses el de la partida: la misma seed debe dar los mismos mapas y oleadas.

## 3. Ajustes

- Dos controles deslizantes en Ajustes, «Música» y «Efectos», de 0 a 100. Empiezan en 60 y 70. En 0 no suena nada.
- Se cambian con el ratón y se oyen al momento, también en pausa.
- Se guardan en `PlayerPrefs`, como el idioma. No toques el formato de `progress.json`.
- Los textos van en `es.json` y `en.json`: «Música» y «Efectos», «Music» y «Sound effects». Usa las piezas de `Sprites/Interface`.

## Cómo hacerlo

- Un componente nuevo en `Game`, dentro de la escena `Main`, reproduce todo. `Core` no sabe nada del sonido: no le añadas referencias a Unity. Si hace falta un evento nuevo en `GameSession`, que diga qué pasa en la partida, no qué suena.
- Qué clip y qué volumen tiene cada efecto, y qué efecto tiene cada gato, se eligen en el Inspector, como el resto de `Catalog`. No van escritos en el código.
- Todo el sonido es 2D: `Spatial Blend` a 0. La cámara de `Main` ya tiene el `AudioListener`.
- Lo que no dependa de Unity, como los límites de repetición o qué capas tocan en cada momento, va en C# puro y con sus pruebas.
- Una fase, un gato o un enemigo sin sonido asignado no da error: no suena.

## Límites

- No cambies las reglas, `balance.json`, los mapas ni `run.generation`.
- No añadas paquetes a Unity ni sonidos de terceros.
- No cambies las pistas. Si alguna no encaja, dilo: se retocan en `Design/Sonido/audio.js`.

## Terminado cuando

- Cada fase y el modo infinito tienen su música, el bucle no se nota y las capas entran y salen con la oleada y el jefe sin desfasarse.
- Todos los efectos de la tabla suenan en su momento, y con 15 gatos a velocidad rápida se sigue oyendo la música.
- Los dos volúmenes se conservan al cerrar el juego.
- Pasa `dotnet run --project Tools/CoreTests`.
- `README.md` y `CLAUDE.md` describen lo nuevo, y `Design/Sonido/README.md` ya no dice que falte integrarlo.
- El pull request dice qué se probó y qué debe comprobar Tomás en el editor, de oído. No des por probado lo que no se ha escuchado.
