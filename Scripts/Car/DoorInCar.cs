using Godot;
using System;

public partial class DoorInCar : Area3D{
	
	public override void _Ready(){
		
		AreaEntered += Entered;
		AreaExited += Exited;
	}
	
	
	public void Entered(Area3D area){
		
		if (area.Name == "AreaPlayer"){
			
			Player player = area.GetParent<Player>();
			player.ShowHelp = true;
		}
	}
	
	public void Exited(Area3D area){
		
		Player player = area.GetParent<Player>();
		player.ShowHelp = false;
	}
}
