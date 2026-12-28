# Block

A block represents a single cube in the world and holds the data about it.

## Data

For now, a block holds only its **type**, so it is stored as a `BlockType` value (one byte) in the chunk array. There is no `Block` class.

`Air` is the first value of the enum, so every unset slot is air.

Data shared by all blocks of a type, such as texture or hardness, is not stored per block. It is looked up by `BlockType`.

## Future

If the project grows beyond the current scope and blocks need their own state, such as orientation or water level, `BlockType` can be replaced by a `Block` struct that holds the type and that state.
