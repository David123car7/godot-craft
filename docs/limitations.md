# Limitations and known problems

This list is updated as problems are fixed and new limitations are found.

## Open

### 1. Stutters with a large chunk distance

A large `ChunksDistance` causes stutters while chunks are loaded.

### 2. Faces are not culled between chunks

**Priority: higher than item 3.**

Face culling works inside each chunk, but chunks do not check their neighbours. Faces on the border between two chunks are built even though they are hidden.

### 3. No greedy meshing

The mesh uses face culling only, so every visible block face is a separate quad. Greedy meshing would merge neighbouring faces into larger rectangles, for example four block faces into one.

## Fixed

Nothing yet.
