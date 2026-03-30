using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Main : Node
{
	[Export]
	public PackedScene PipeScene { get; set; }

	private List<Pipe> activePipes = [];

	private bool shouldProcessPipes = true;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Timer>("PipeTimer").Start();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (shouldProcessPipes)
		{
			List<Pipe> pipesToRemove = [];
			foreach (Pipe pipe in activePipes.Where(pipe => (pipe.Position.X < (-480 - pipe.Width)) || (pipe.RotationDegrees == 180 && pipe.Position.X < (480 - pipe.Width))))
			{
				pipe.QueueFree();
				pipesToRemove.Add(pipe);
			}

			foreach (Pipe pipe in pipesToRemove)
			{
				activePipes.Remove(pipe);
			}
		}
	}

	private void OnPipeTimerTimeout()
	{
		float scaleModifier = (float)GD.RandRange(0.5d, 1.2d);

		Pipe topPipe = PipeScene.Instantiate<Pipe>();
		topPipe.Scale = new Vector2(topPipe.Scale.X, scaleModifier);

		Pipe bottomPipe = PipeScene.Instantiate<Pipe>();
		bottomPipe.RotationDegrees = 180;
		bottomPipe.Scale = new Vector2(bottomPipe.Scale.X, scaleModifier + 0.1f);
		bottomPipe.Position = new Vector2(1005, 720.5f);

		GD.Print(bottomPipe.Position);
		AddChild(topPipe);
		AddChild(bottomPipe);
		activePipes = [.. activePipes, topPipe, bottomPipe];

		GetNode<Timer>("PipeTimer").Start();
	}

	private void StopPipes()
	{
		GetNode<Timer>("PipeTimer").Stop();
		foreach (Pipe pipe in activePipes)
		{
			pipe.StopScroll();
		}
	}

	private void RestartGame()
	{
		GetNode<Timer>("PipeTimer").Stop();
		shouldProcessPipes = false;
		foreach (Pipe pipe in activePipes)
		{
			pipe.QueueFree();
		}
		activePipes = [];
		shouldProcessPipes = true;
		GetNode<Timer>("PipeTimer").Start();
	}
}
