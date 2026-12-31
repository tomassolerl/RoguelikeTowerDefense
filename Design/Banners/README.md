# Banners para itch.io

Aprobados por Tomás el 31/12/2026. Son dibujos originales, hechos por código, con el mundo del menú principal. `es` es español y `en`, inglés.

| Archivo | Medidas | Uso |
|---|---|---|
| `portada` | 630 × 500 y 1260 × 1000 | Miniatura del juego en los listados. itch.io recomienda 630 × 500 |
| `cover` | 630 × 500 y 1260 × 1000 | Miniatura con «Tower defense ROGUELIKE» en grande. Vale para los dos idiomas |
| `cabecera` | 960 × 300 y 1920 × 600 | Banner de la página, en lugar del título |
| `social` | 1200 × 630 | Compartir el enlace en redes |
| `destacado` | 1920 × 1080 | Devlogs, tráiler o anuncios |
| `fondo` | 1920 × 1080 | Fondo de la página, sin texto |

Las medidas de la cabecera y del fondo son una propuesta: las guías de itch.io consultadas no dan ninguna.

`Fuentes/banner.html#formato,idioma` muestra cada uno, por ejemplo `banner.html#portada,es`. `banners.js` tiene los dibujos y los textos; `ribbon.js`, la cinta y el sello; `place.js`, dónde va cada cosa; `cover.js`, la miniatura `cover`; `overlays.js`, los rótulos y el cierre del tráiler. `crop.ps1` recorta las capturas a su medida. El fondo sale de `menu_background.svg`, de `Design/Graficos`. La letra es Lilita One, la del juego.
