# Game of Life

Conway's Game of Life implemented in C# using raylib

## Features

- Classic Conway's Game of Life rules (B3/S23)
- Toroidal grid with wrapping boundaries
- Frame rate independent simulation
- Automatic and step-by-step simulation
- Random grid initialization
- Manual cell editing
- Generation counter

## Controls

- `Space` Start or pause the simulation
- `N` Advance to the next generation
- `R` Randomize the grid
- `C` Clear the grid
- `Left Mouse Button` Toggle a cell

Cell editing, randomization, clearing, and manual generation steps are available while the simulation is paused

## Technologies

- C#
- .NET
- Raylib-cs

## Running

Make sure you have the .NET SDK installed

```bash
dotnet run
```