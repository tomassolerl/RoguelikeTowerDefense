# King of the Street

Tower defense con elementos roguelike: gatos que defienden su comida de ratones y pájaros. Proyecto de Unity 6.7 LTS en 2D.

## Jugar en el editor

Abre `Assets/KingOfTheStreet/Scenes/Main.unity` y pulsa Play.

| Entrada | Acción |
|---|---|
| Arrastrar con el clic izquierdo | Colocar un gato desde la tienda |
| Clic derecho | Cancelar el arrastre |
| Clic en un gato | Ver su alcance |
| Rueda | Zoom |
| Espacio o botón de velocidad | Lento, rápido y parado |
| T o botón de tienda | Mostrar u ocultar la tienda |
| Escape o botón de pausa | Menú de pausa |

### Botones de desarrollo

Abajo a la derecha hay tres botones para probar el juego: ir a la oleada 10, saltar de fase y sumar 10000 Felipesos. Solo existen en el editor y en las compilaciones con **Development Build** marcado.

## Estructura

Todo está en `Assets/KingOfTheStreet`:

- `Core`: reglas del juego en C# puro, sin Unity.
- `Game`: mapa, interfaz y controles.
- `Resources/Data/balance.json`: tropas, enemigos, mapas, oleadas y economía.
- `Resources/Texts`: un archivo por idioma. El código pide cada texto con `Texts.Get("menu.jugar")`.
- `Resources/Sprites`: dibujos provisionales, hechos para este proyecto.

## Ajustar las oleadas

Cada oleada se genera al empezar, con la semilla de la partida. Todo se configura en `balance.json`:

- `variants`: tipos especiales de enemigo, con multiplicadores de vida (`health`), velocidad (`speed`) y tamaño (`size`). Su dibujo es `Resources/Sprites/{enemigo}_{variante}.png`.
- `patterns`: formas de salir de un grupo, con su tamaño, el tiempo entre enemigos (`gap`) y la pausa posterior (`pause`).
- `enemies` de cada fase: qué enemigos comunes salen y con qué frecuencia.
- `waves` de cada fase: `points` limita cuántos enemigos salen, `health` multiplica su vida y `variantChance` es la probabilidad de que un enemigo sea especial.

## Probar las reglas sin Unity

Hace falta el SDK de .NET 8 o posterior.

```
dotnet run --project Tools/CoreTests
dotnet run -c Release --project Tools/CoreTests -- --balance
```

El primero pasa las pruebas. El segundo juega partidas completas con distintas formas de jugar para valorar el equilibrio.
