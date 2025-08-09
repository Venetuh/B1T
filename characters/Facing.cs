using Godot;
using System;
using static Godot.TextServer;

public partial class Facing : Node2D
{
	[Export]
	AnimatedSprite2D animSprite { get; set; }
    [Export]
    PlatformerCharacter2D Character { get; set; }

    


    public override void _Process(double delta)
    {
        //Matching facing direction to input direciton
        if (Character.direction.X > 0)
        {
            animSprite.FlipH = false;
        }
        else if (Character.direction.X < 0)
        {
            animSprite.FlipH = true;
        }

       




    }
}
