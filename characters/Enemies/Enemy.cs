using Godot;
using System;



public partial class Enemy : PlatformerCharacter2D
{
	public const float Speed = 75f;
	public const float JumpVelocity = -300.0f;

	Timer myTimer;

	public float timeElapsed;

	KinematicCollision2D collision;

	RandomNumberGenerator rng;
	float randf;

    public override void _Ready()
	{
        direction = new(1, 0);
        rng = new();
        randf = rng.RandfRange(0.5f, 9.5f);
    }
    public override void _PhysicsProcess(double delta)
	{
		

		Vector2 velocity = Velocity;

		timeElapsed += (float)delta;
		if(timeElapsed > 10f)
		{
			GD.Print("timer reset");
			timeElapsed = 0;
		}

	
        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }
        else
        {
            velocity.Y = 0;
        }

		if (timeElapsed == 0)randf = rng.RandfRange(0.5f, 9.5f);
		

        // Handle Jump.
        if (timeElapsed >= randf && timeElapsed <= (randf + 0.5f) && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}else

		// Get the input direction and handle the movement/deceleration.

		if(velocity.X == 0)
		{
			
			switch (direction.X) { 
					
				case 1:
					direction = new Vector2(-1, 0);
				break;
					
				case -1:
					direction = new Vector2(1,0);
				break;
			}
			collision = null;
		}


		velocity.X = direction.X * Speed;
		
		



		Velocity = velocity;
		MoveAndSlide();
	}
}
