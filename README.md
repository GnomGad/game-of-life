# Game of Life

Conway's Game of Life implemented in C# using raylib

[![Build](https://img.shields.io/github/actions/workflow/status/GnomGad/game-of-life/build.yml?style=flat&logo=github)](https://github.com/GnomGad/game-of-life/actions)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Raylib-cs](https://img.shields.io/badge/Raylib--cs-8.1.0-blue)
[![Release](https://img.shields.io/github/v/release/GnomGad/game-of-life)](https://github.com/GnomGad/game-of-life/releases)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey)
[![License](https://img.shields.io/github/license/GnomGad/game-of-life)](LICENSE)

## Play Online
Play directly in your browser:
[Game of Life](https://gnomgad.github.io/game-of-life/)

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

## Downloads

Prebuilt binaries are available on the [Releases](https://github.com/GnomGad/game-of-life/releases) page.

- Windows (x64)
- Linux (x64)
- macOS (ARM64, experimental)


## Roadmap

- [x] Conway's Game of Life implementation
- [x] Interactive grid editing
- [x] Cross-platform desktop builds
- [x] GitHub Releases
- [x] WebAssembly build automation
- [x] GitHub Pages deployment
