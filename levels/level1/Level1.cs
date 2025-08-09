using Godot;
using System;

public partial class Level1 : Node2D
{

	PlatformerCharacter2D player;
	Node2D playerStart;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetNode<PlatformerCharacter2D>("player");
		playerStart = GetNode<Node2D>("PlayerStart");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	public void deathAnimEnded()
	{    
		player.Transform = playerStart.Transform;
		player.isAlive = true;
    }

}
