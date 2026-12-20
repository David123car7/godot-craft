# Project Plan

## Scope

A simplified Minecraft clone made in Godot using C#. This is my first Godot game, so the goal is a small, finished project rather than a feature-complete one.

## Features (first version)

- First-person movement: walk, jump, mouse look, gravity and collision.
- Flat world made of blocks, split into chunks.
- Break and place blocks using a raycast from the camera.
- Block type selection with a hotbar.
- Save and load the world to disk.

## Art style

Simple textured cubes using one texture atlas with a few block textures.

## Out of scope

Procedural terrain, inventory and crafting, day/night cycle, mobs and combat, multiplayer. These may be added after the first version is done.

## Milestones

1. **Project setup**: C# project builds, main scene runs.
2. **Player**: first-person camera, movement, jumping, gravity.
3. **Blocks and chunks**: block types, texture atlas, chunk mesh generation for a flat world.
4. **Collision**: player collides with the chunk meshes.
5. **Interaction**: raycast to break and place blocks, chunk mesh updates.
6. **Hotbar**: select block type, show it on screen.
7. **Save and load**: write modified chunks to disk and restore them on start.
8. **Polish**: crosshair, block highlight, basic menu, bug fixes.

## Open questions

- Chunk size and world size.
- Save file format.
