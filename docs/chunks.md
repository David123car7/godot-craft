# Chunks

Decisions about how the world is split into chunks.

## Block storage: 3D array

Each chunk stores its blocks in a 3D array, indexed by local coordinates:

```csharp
blocks[x, y, z]
```

Each slot holds a `BlockType`. See [block.md](block.md), including the option of a `Block` struct in the future.

### Why

- **Fixed size.** A chunk has known dimensions, so every position has its own slot.
- **Dense data.** Terrain fills much of a chunk, so few slots are wasted.
- **Fast access.** Coordinates index the array directly, with no hashing. This matters because building the mesh checks 6 neighbours for every block.
- **Low memory.** Only the block values are stored, not the positions.
- **Simple bounds.** It is easy to tell whether a neighbour is outside the chunk.

### Alternative considered

A `Dictionary<Vector3I, T>` or `HashSet<Vector3I>` suits sparse data or data with no fixed size. Inside a chunk neither applies.

### Consequences

- Coordinates inside a chunk are local. World position = chunk position × chunk size + local position.
- Neighbour checks must test the bounds first, otherwise they throw `IndexOutOfRangeException`.
- Empty cells still use a slot, so air needs its own value.
