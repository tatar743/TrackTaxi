using Godot;
using System;

public partial class DoorInItems : Area3D{
	
	public Player player;
	
	
	public bool IsWalkedToTrunkZone = false;
	
	public override void _Ready(){
		
		player = (Player)GetTree().GetFirstNodeInGroup("PlayerGroup");
		
		AreaEntered += Entered;
		AreaExited += Exited;
	}
	
	
	public void Entered(Area3D area){
		
		if (area.Name == "AreaPlayer"){
			
			IsWalkedToTrunkZone = true;
		}
	}
	
	public void Exited(Area3D area){
		
		if (IsWalkedToTrunkZone && area.Name == "AreaPlayer"){
			
			IsWalkedToTrunkZone = false;
		}
	}
}
