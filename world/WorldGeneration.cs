using System.Collections.Generic;
using Godot;

public partial class WorldGeneration : Node3D
{
	private Dictionary<Vector3I, Chunk> chunks = [];

	public override void _Ready()
	{
		RenderingServer.SetDebugGenerateWireframes(true); //For the Debug
		CreateChunk(new Vector3I(0, 0, 0));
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
}
