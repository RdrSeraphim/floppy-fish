using Godot;
using System;

public partial class ScoreCounter : Label
{
	private static readonly string _template = "Score: {0}";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Text = string.Format(_template, "0");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
		Text = string.Format(_template, score);
	}
}
