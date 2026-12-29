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
				chunks[pos].QueueFree();
				chunks.Remove(pos);
			}
		}
	}

	public void CreateChunk(Vector3I pos)
	{
		if (chunks.ContainsKey(pos))
			return;

		var chunk = new Chunk();
		chunk.Mesh = new ArrayMesh();
		chunk.BuildChunk(pos);
		chunks.Add(pos, chunk);
		AddChild(chunk);
	}

	public void RemoveBlock(Vector3I position)
	{
		int chunkX = Mathf.FloorToInt((float)position.X / WorldSettings.ChunkSize);
		int chunkZ = Mathf.FloorToInt((float)position.Z / WorldSettings.ChunkSize);
		int x = position.X - WorldSettings.ChunkSize * chunkX;
		int z = position.Z - WorldSettings.ChunkSize * chunkZ;
		chunks[new Vector3I(chunkX, 0, chunkZ)].RemoveBlock(x, position.Y, z);
	}

	public void PlaceBlock(Vector3I position)
	{
		int chunkX = Mathf.FloorToInt((float)position.X / WorldSettings.ChunkSize);
		int chunkZ = Mathf.FloorToInt((float)position.Z / WorldSettings.ChunkSize);
		int x = position.X - WorldSettings.ChunkSize * chunkX;
		int z = position.Z - WorldSettings.ChunkSize * chunkZ;
		chunks[new Vector3I(chunkX, 0, chunkZ)].PlaceBlock(x, position.Y, z);
	}
}
