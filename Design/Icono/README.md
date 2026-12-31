# Icono del juego

El Gato básico, con corona, protege su comedero de un ratón. Aprobado por Tomás el 31/12/2026. Es un dibujo original, hecho por código.

| Archivo | Uso |
|---|---|
| `icono.png` | Principal, 1024 × 1024, con esquinas redondeadas y fondo transparente |
| `icono-cuadrado.png` | 1024 × 1024, sin marco ni esquinas redondeadas |
| `icono-pequeno.png` | 1024 × 1024, solo la cara y la corona. Para 32 píxeles o menos |
| `icono.ico` | Windows: 16, 24 y 32 con la versión pequeña; 48, 64, 128 y 256 con la principal |

`Fuentes/icon.js` tiene el dibujo en SVG, y `full.html`, `square.html` y `small.html` muestran cada versión. `Fuentes/make.ps1` monta el `.ico`: recibe una carpeta con las capturas `full.png` y `small.png`.
