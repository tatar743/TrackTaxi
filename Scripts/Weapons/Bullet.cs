using Godot;
using System;

public partial class Bullet : CharacterBody3D{
	
	public float Speed = 1.5f;
	
	public override void _PhysicsProcess(double delta){
		
		GlobalPosition += -Transform.Basis.Z * Speed;
	}
}
