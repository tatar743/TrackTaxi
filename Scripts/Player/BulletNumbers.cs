using Godot;
using System;

public partial class BulletNumbers : Label{
	
	Pistol pistol;
	
	public override void _Ready(){
		
		pistol = (Pistol)GetTree().GetFirstNodeInGroup("WeaponsGroup");
	}
	
	public override void _Process(double delta){
		
		Text = @$"{pistol.CurrentBulletNumber}/{pistol.BulletNumber}";
	}
}
