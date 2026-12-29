using System;
using Godot;

public partial class GodotCraft : Node
{
	[Export]
	private FirstPersonController firstPersonController;

	[Export]
	private DebugController debugController;

	[Export]
	private WorldGeneration worldGeneration;

	private bool isDebug;
	private bool isWireframe = false;

	public override void _Ready()
	{
		firstPersonController.ProcessMode = ProcessModeEnum.Inherit;
		firstPersonController.MakeCameraCurrent();
		firstPersonController.BlockBreakRequested += worldGeneration.RemoveBlock;
		firstPersonController.BlockPlaceRequested += worldGeneration.PlaceBlock;

		debugController.ProcessMode = ProcessModeEnum.Disabled;
		isDebug = false;
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("debug"))
		{
			isDebug = !isDebug;
			if (isDebug)
			{
				debugController.ProcessMode = ProcessModeEnum.Inherit;
				firstPersonController.ProcessMode = ProcessModeEnum.Disabled;
				debugController.MakeCameraCurrent();
			}
			else
			{
				debugController.ProcessMode = ProcessModeEnum.Disabled;
				firstPersonController.ProcessMode = ProcessModeEnum.Inherit;
				firstPersonController.MakeCameraCurrent();
			}
		}
		if (Input.IsActionJustReleased("tab"))
		{
			GetViewport().DebugDraw = isWireframe
				? Viewport.DebugDrawEnum.Disabled
				: Viewport.DebugDrawEnum.Wireframe;
			isWireframe = !isWireframe;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Node3D activeController = isDebug ? debugController : firstPersonController;
		worldGeneration.UpdateChunks(activeController.GlobalPosition);
	}
}
