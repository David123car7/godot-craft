using System.Collections.Generic;
using Godot;

public partial class WorldGeneration : Node3D
{
    private Dictionary<Vector3I, Chunk> chunks = [];

    private HashSet<Vector3I> chunksToRebuild = [];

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
                chunksToRebuild.UnionWith(GetNeighourChunks(pos));
                chunks[pos].QueueFree();
                chunks.Remove(pos);
            }
        }

        foreach (var pos in chunksToRebuild)
        {
            if (chunks.TryGetValue(pos, out var chunk))
                chunk.BuildChunkMesh();
        }
        chunksToRebuild.Clear();
    }

    public void CreateChunk(Vector3I pos)
    {
        if (chunks.ContainsKey(pos))
            return;

        var chunk = new Chunk();
        chunk.Mesh = new ArrayMesh();
        chunk.GetWorldBlock = GetBlockType;
        chunk.BuildChunkData(pos);
        chunksToRebuild.Add(pos);
        chunksToRebuild.UnionWith(GetNeighourChunks(pos));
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
            chunksToRebuild.UnionWith(GetNeighourChunks(chunkPos));
        }
        chunksToRebuild.Add(chunkPos);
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
            chunksToRebuild.UnionWith(GetNeighourChunks(chunkPos));
        }
        chunksToRebuild.Add(chunkPos);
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
