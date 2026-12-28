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

	public override void _Ready()
	{
		firstPersonController.ProcessMode = ProcessModeEnum.Inherit;
		firstPersonController.MakeCameraCurrent();
		debugController.ProcessMode = ProcessModeEnum.Disabled;
		isDebug = false;
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("alt"))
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
	}

	public override void _PhysicsProcess(double delta)
	{
		Node3D activeController = isDebug ? debugController : firstPersonController;
		worldGeneration.UpdateChunks(activeController.GlobalPosition);
	}
}
