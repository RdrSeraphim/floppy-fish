using Godot;

public partial class ParallaxBackgroundLayer : Sprite2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Scale = new Vector2(2.25f, 2.25f);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Position = new Vector2(Texture.GetWidth() / 2, (Texture.GetHeight() / 2) - 15);
    }
}
