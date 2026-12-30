# godot-craft

A simplified Minecraft clone made in Godot using C#.

This is my first game in Godot, so the project is also a way for me to learn the engine.

## Status

Early development.

## Features

### World

- Flat terrain made of a single solid block type, 18 blocks high.
- The world is split into chunks of 8x36x8 blocks.
- Chunks are loaded and unloaded around the player as they move, up to 6 chunks in each horizontal direction.
- Hidden faces are culled, both inside a chunk and between neighbouring chunks.

### Player

- First-person movement with mouse look, sprinting and jumping.
- Gravity and collision with the terrain.
- Breaking and placing blocks.

### Debug tools

- A free-flying camera that moves in the direction you look. Chunks load around it while it is active.
- A wireframe view of the world.

## Controls

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| Mouse | Look around |
| `Space` | Jump |
| `Shift` | Sprint |
| Left click | Break a block |
| Right click | Place a block |
| `` ` `` (key left of `1`) | Switch between the player and the debug camera |
| `Tab` | Toggle wireframe view |

## Requirements

- Godot 4.8 (.NET version)
- .NET 10 SDK

## Documentation

- [Blocks](docs/block.md)
- [Chunks](docs/chunks.md)
- [Limitations and known problems](docs/limitations.md)
