# Limitations and known problems

This list is updated as problems are fixed and new limitations are found.

## Open

### 1. Stutters with a large chunk distance

A large `ChunksDistance` causes stutters while chunks are loaded.

### 2. No greedy meshing

The mesh uses face culling only, so every visible block face is a separate quad. Greedy meshing would merge neighbouring faces into larger rectangles, for example four block faces into one.

## Fixed

### Faces were not culled between chunks

Chunks did not check their neighbours, so hidden faces on the border between two chunks were built. Chunks now look up the neighbouring block at their edges, and affected chunks are rebuilt when chunks are loaded, unloaded or edited.
