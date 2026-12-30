using System;
using System.Collections.Generic;
using Godot;

public enum BlockType : byte
{
	Air, // 0: the value of every unset array slot
	Solid,
}

public partial class Chunk : MeshInstance3D
{
	private List<Vector3> verts = [];
	private List<Vector2> uvs = [];
	private List<Vector3> normals = [];
	private List<int> indices = [];

	public bool needsMesh { get; set; } = false;
	public bool needsNeighoursMesh { get; set; } = false;
	public bool needsRemoval { get; set; } = false;

	public Func<int, int, int, BlockType> GetWorldBlock;

	private BlockType[,,] chunkArray = new BlockType[
		WorldSettings.ChunkSize,
		WorldSettings.ChunkHeight,
		WorldSettings.ChunkSize
	];

	public void BuildChunkData(Vector3I pos)
	{
		Position = (Vector3)pos * WorldSettings.ChunkSize;

		for (int x = 0; x < WorldSettings.ChunkSize; x++)
		{
			for (int y = 0; y < WorldSettings.ChunkHeight / 2; y++)
			{
				for (int z = 0; z < WorldSettings.ChunkSize; z++)
				{
					AddBlock(new Vector3I(x, y, z));
				}
			}
		}
	}

	public void BuildChunkMesh()
	{
		Godot.Collections.Array surfaceArray = [];
		surfaceArray.Resize((int)Mesh.ArrayType.Max);

		verts = [];
		uvs = [];
		normals = [];
		indices = [];

		for (int x = 0; x < WorldSettings.ChunkSize; x++)
		{
			for (int y = 0; y < WorldSettings.ChunkHeight; y++)
			{
				for (int z = 0; z < WorldSettings.ChunkSize; z++)
				{
					if (chunkArray[x, y, z] != BlockType.Air)
					{
						var faces = GetBlockFaces(x, y, z);
						foreach (var face in faces)
						{
							AddFace(new Vector3I(x, y, z), face);
						}
					}
				}
			}
		}

		surfaceArray[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
		surfaceArray[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
		surfaceArray[(int)Mesh.ArrayType.Normal] = normals.ToArray();
		surfaceArray[(int)Mesh.ArrayType.Index] = indices.ToArray();

		var arrMesh = Mesh as ArrayMesh;
		if (arrMesh != null)
		{
			arrMesh.ClearSurfaces();
			arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);
			foreach (var node in GetChildren())
			{
				RemoveChild(node);
				node.QueueFree();
			}
			CreateTrimeshCollision();
		}
	}

	private void AddFace(Vector3I pos, Vector3I face)
	{
		int x = verts.Count;
		foreach (var k in MeshData.FaceVerts[face])
		{
			verts.Add(pos + k);
		}
		uvs.AddRange(MeshData.FaceUvs);
		for (int i = 0; i < 4; i++)
			normals.Add(face);
		indices.AddRange(new int[] { x, x + 1, x + 2, x, x + 2, x + 3 });
	}

	private void AddBlock(Vector3I position)
	{
		chunkArray[position.X, position.Y, position.Z] = BlockType.Solid;
	}

	private List<Vector3I> GetBlockFaces(int x, int y, int z)
	{
		var faces = new List<Vector3I>();
		int chunkPosX = (int)Position.X;
		int chunkPosZ = (int)Position.Z;
		int globalPosX = chunkPosX + x;
		int globalPosZ = chunkPosZ + z;
		if (x != 0)
		{
			if (chunkArray[x - 1, y, z] != BlockType.Solid)
				faces.Add(Vector3I.Left);
		}
		else
		{
			if (GetWorldBlock(globalPosX - 1, globalPosZ, y) != BlockType.Solid)
				faces.Add(Vector3I.Left);
		}

		if (x != WorldSettings.ChunkSize - 1)
		{
			if (chunkArray[x + 1, y, z] != BlockType.Solid)
				faces.Add(Vector3I.Right);
		}
		else
		{
			if (GetWorldBlock(globalPosX + 1, globalPosZ, y) != BlockType.Solid)
				faces.Add(Vector3I.Right);
		}

		if (y != WorldSettings.ChunkHeight - 1)
		{
			if (chunkArray[x, y + 1, z] != BlockType.Solid)
				faces.Add(Vector3I.Up);
		}
		else
		{
			faces.Add(Vector3I.Up);
		}

		if (y != 0)
		{
			if (chunkArray[x, y - 1, z] != BlockType.Solid)
				faces.Add(Vector3I.Down);
		}
		else
		{
			faces.Add(Vector3I.Down);
		}

		if (z != WorldSettings.ChunkSize - 1)
		{
			if (chunkArray[x, y, z + 1] != BlockType.Solid)
				faces.Add(Vector3I.Back);
		}
		else
		{
			if (GetWorldBlock(globalPosX, globalPosZ + 1, y) != BlockType.Solid)
				faces.Add(Vector3I.Back);
		}

		if (z != 0)
		{
			if (chunkArray[x, y, z - 1] != BlockType.Solid)
				faces.Add(Vector3I.Forward);
		}
		else
		{
			if (GetWorldBlock(globalPosX, globalPosZ - 1, y) != BlockType.Solid)
				faces.Add(Vector3I.Forward);
		}

		return faces;
	}

	public void RemoveBlock(int x, int y, int z)
	{
		chunkArray[x, y, z] = BlockType.Air;
		needsMesh = true;
	}

	public void PlaceBlock(int x, int y, int z)
	{
		chunkArray[x, y, z] = BlockType.Solid;
		needsMesh = true;
	}

	public BlockType GetBlockType(int x, int y, int z)
	{
		return chunkArray[x, y, z];
	}
}
