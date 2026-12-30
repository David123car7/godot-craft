using System.Collections.Generic;
using Godot;

public partial class WorldGeneration : Node3D
{
	private Dictionary<Vector3I, Chunk> chunks = [];

	public override void _Ready()
	{
		RenderingServer.SetDebugGenerateWireframes(true); //For the Debug
	}

	public void UpdateChunks(Vector3 position)
	{
		int chunkX = Mathf.FloorToInt(position.X / WorldSettings.ChunkSize);
		int chunkZ = Mathf.FloorToInt(position.Z / WorldSettings.ChunkSize);

		for (
			int x = chunkX - WorldSettings.ChunksDistance;
			x <= chunkX + WorldSettings.ChunksDistance;
			x++
		)
		{
			for (
				int z = chunkZ - WorldSettings.ChunksDistance;
				z <= chunkZ + WorldSettings.ChunksDistance;
				z++
			)
			{
				CreateChunk(new Vector3I(x, 0, z));
			}
		}

		foreach (var pos in chunks.Keys)
		{
			if (
				pos.X < chunkX - WorldSettings.ChunksDistance
				|| pos.X > chunkX + WorldSettings.ChunksDistance
				|| pos.Z < chunkZ - WorldSettings.ChunksDistance
				|| pos.Z > chunkZ + WorldSettings.ChunksDistance
			)
			{
				chunks[pos].needsRemoval = true;
				chunks[pos].needsNeighoursMesh = true;
			}

			if (chunks[pos].needsMesh)
			{
				chunks[pos].BuildChunkMesh();
				chunks[pos].needsMesh = false;
			}
			if (chunks[pos].needsNeighoursMesh)
			{
				BuildNeighoursMesh(pos);
				chunks[pos].needsNeighoursMesh = false;
			}
			if (chunks[pos].needsRemoval)
			{
				chunks[pos].QueueFree();
				chunks.Remove(pos);
			}
		}
	}

	public void BuildNeighoursMesh(Vector3I position)
	{
		var neighbours = GetNeighourChunks(position);
		foreach (var neighbour in neighbours)
		{
			chunks[neighbour].BuildChunkMesh();
		}
	}

	public void CreateChunk(Vector3I pos)
	{
		if (chunks.ContainsKey(pos))
			return;

		var chunk = new Chunk();
		chunk.Mesh = new ArrayMesh();
		chunk.GetWorldBlock = GetBlockType;
		chunk.BuildChunkData(pos);
		chunk.needsMesh = true;
		chunk.needsNeighoursMesh = true;
		chunks.Add(pos, chunk);
		AddChild(chunk);
	}

    public void RemoveBlock(Vector3I position)
    {
        int chunkX = Mathf.FloorToInt((float)position.X / WorldSettings.ChunkSize);
        int chunkZ = Mathf.FloorToInt((float)position.Z / WorldSettings.ChunkSize);
        int x = position.X - WorldSettings.ChunkSize * chunkX;
        int z = position.Z - WorldSettings.ChunkSize * chunkZ;
        var chunkPos = new Vector3I(chunkX, 0, chunkZ);
        if (
            x == WorldSettings.ChunkSize - 1
            || x == 0
            || z == WorldSettings.ChunkSize - 1
            || z == 0
        )
        {
            chunks[chunkPos].needsNeighoursMesh = true;
        }
        chunks[chunkPos].RemoveBlock(x, position.Y, z);
    }

	public void PlaceBlock(Vector3I position)
	{
		int chunkX = Mathf.FloorToInt((float)position.X / WorldSettings.ChunkSize);
		int chunkZ = Mathf.FloorToInt((float)position.Z / WorldSettings.ChunkSize);
		int x = position.X - WorldSettings.ChunkSize * chunkX;
		int z = position.Z - WorldSettings.ChunkSize * chunkZ;
		var chunkPos = new Vector3I(chunkX, 0, chunkZ);
		if (
			x == WorldSettings.ChunkSize - 1
			|| x == 0
			|| z == WorldSettings.ChunkSize - 1
			|| z == 0
		)
		{
			chunks[chunkPos].needsNeighoursMesh = true;
		}
		chunks[chunkPos].PlaceBlock(x, position.Y, z);
	}

	private BlockType GetBlockType(int globalX, int globalZ, int localY)
	{
		int chunkX = Mathf.FloorToInt((float)globalX / WorldSettings.ChunkSize);
		int chunkZ = Mathf.FloorToInt((float)globalZ / WorldSettings.ChunkSize);
		var chunkPos = new Vector3I(chunkX, 0, chunkZ);
		int x = globalX - WorldSettings.ChunkSize * chunkX;
		int z = globalZ - WorldSettings.ChunkSize * chunkZ;
		if (chunks.ContainsKey(chunkPos))
		{
			return chunks[chunkPos].GetBlockType(x, localY, z);
		}
		return BlockType.Air;
	}

	private List<Vector3I> GetNeighourChunks(Vector3I position)
	{
		var neighbours = new List<Vector3I>();
		if (chunks.ContainsKey(position + Vector3I.Left))
			neighbours.Add(position + Vector3I.Left);
		if (chunks.ContainsKey(position + Vector3I.Right))
			neighbours.Add(position + Vector3I.Right);
		if (chunks.ContainsKey(position + Vector3I.Forward))
			neighbours.Add(position + Vector3I.Forward);
		if (chunks.ContainsKey(position + Vector3I.Back))
			neighbours.Add(position + Vector3I.Back);
		return neighbours;
	}
}
