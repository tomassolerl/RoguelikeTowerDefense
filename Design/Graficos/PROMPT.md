# Encargo: integrar los gráficos nuevos

Integra en el juego el diseño de escenarios e interfaz que Tomás aprobó el 30/12/2026. Todo está en `Design/Graficos/`. Lee antes `CLAUDE.md` y `Design/Graficos/README.md`, que explica cada pieza y cómo se monta, y mira las capturas de `Design/Graficos/Referencias/`: el resultado debe verse así.

Hazlo en dos pull requests, uno detrás de otro. Tomás prueba y fusiona el primero antes de que empieces el segundo.

## 1. Escenarios

- Copia las piezas a `Assets/` como dice la guía, con sus `.meta`. Los obstáculos que ya existen conservan los suyos.
- Cambia `BoardView.BuildMap` para montar el mapa por capas: suelo, detalles, agua, camino con curvas, puentes, sombra exterior, franja superior y adornos.
- Lo que hoy se elige en el Inspector se sigue eligiendo ahí: los sprites de cada fase van en `Catalog`, y las capas nuevas, en la escena o en prefabs.
- Ajusta el encuadre y el comedero.
- Saca a C# puro, con sus pruebas, lo que no dependa de Unity: qué pieza de camino toca en cada casilla y los rectángulos de agua.

## 2. Interfaz

- Aplica los sprites a la escena y a los prefabs de `Prefabs/Interface`: barra superior, tienda, panel de la tropa, diálogos, menú principal, ajustes, seed, carga y mejoras. Para las pantallas sin maqueta, usa las mismas piezas.
- La oleada pasa a verse también con 10 puntos; escapados y dinero llevan icono, y el nombre va separado de la cifra.
- Los textos nuevos o partidos van en `es.json` y `en.json`.
- Antes de añadir las tipografías, pregunta a Tomás. Mientras no conteste, deja la actual.

## Límites

- No cambies los gatos, los enemigos, las reglas, `balance.json` ni la generación de mapas. `run.generation` se queda como está.
- No decidas lo que sigue en «Pendiente de decidir»: la tienda se queda abajo y los escapados, de 0 a 100.
- La cámara no rota y todo se puede hacer con el ratón. Los adornos no reciben clics.
- No añadas paquetes a Unity.

## Terminado cuando

- Las 4 fases y las pantallas se parecen a las capturas, con cualquier seed: camino por cualquier lado, río, lagos y ambos juntos.
- La misma seed se ve igual dos veces.
- Pasa `dotnet run --project Tools/CoreTests`.
- `README.md` y `CLAUDE.md` describen lo nuevo, y se han borrado los sprites que ya no use nadie.
- Cada pull request dice qué se probó y qué debe comprobar Tomás en el editor. En la nube no hay Unity: no des por visto lo que no se ha abierto.
