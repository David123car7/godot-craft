using System.Collections.Generic;
using Godot;

public class Blocks
{
    public HashSet<Vector3I> BlocksData { get; private set; } = [];

    public void AddCube(Vector3I position)
    {
        BlocksData.Add(position);
    }

    public List<Vector3I> GetCubeFaces(Vector3I cubePosition)
    {
        List<Vector3I> faces = [];
        if (!BlocksData.Contains(cubePosition + Vector3I.Right))
            faces.Add(Vector3I.Right);
        if (!BlocksData.Contains(cubePosition + Vector3I.Left))
            faces.Add(Vector3I.Left);
        if (!BlocksData.Contains(cubePosition + Vector3I.Up))
            faces.Add(Vector3I.Up);
        if (!BlocksData.Contains(cubePosition + Vector3I.Down))
            faces.Add(Vector3I.Down);
        if (!BlocksData.Contains(cubePosition + Vector3I.Forward))
            faces.Add(Vector3I.Forward);
        if (!BlocksData.Contains(cubePosition + Vector3I.Back))
            faces.Add(Vector3I.Back);
        return faces;
    }
}
