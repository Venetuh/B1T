using Godot;
using System;

public partial class PlatformerCharacter2D : CharacterBody2D
{
    
    public Vector2 direction { get; set; }
    public Vector2 oldDirection = new (0,0);

    
    public bool isAlive { get; set; }
    

}
