using Godot;
using System;
using System.Linq;

public partial class Background : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void StopScrolling()
	{
		GD.Print("background stop");
		EmitSignal(SignalName.StopScroll);
	}

	public void RestartScrolling()
    {
		EmitSignal(SignalName.RestartScroll);
    }

	[Signal]
	public delegate void StopScrollEventHandler();
	
	[Signal]
	public delegate void RestartScrollEventHandler();
}
