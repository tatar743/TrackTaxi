using Godot;
using System;

public partial class RayItem : RayCast3D{
	
	public Node3D ParentObject;
	[Export] public Player player;
	public Area3D hitObject;
	public Area3D CurrentArea;
	
	
	public override void _Process(double delta){
		
		if (IsColliding()){
			
			if (ParentObject == null && !player.TakeItem){
				
				hitObject = (Area3D)GetCollider();
				
				if (hitObject != null){
					ParentObject = hitObject.GetParent<Node3D>();
				}
			}
		}
		else if (!player.TakeItem){
			
			ParentObject = null;
			hitObject = null;
		}
		
		if (!player.TakeItem && hitObject != null && hitObject.Name != "DoorInCar" && Input.IsActionJustPressed("InteractionItem")){
			
			if (ParentObject.IsInGroup("WeaponsGroup") && !player.TakeGun){
				
				AddException(hitObject);
				CurrentArea = hitObject;
				
				player.UpGun();
				player.CurrentHotBar = 0;
				player.HandPositionChangeModeForItem();
				
				ParentObject = null;
				hitObject = null;
			}
			else{
				
				AddException(hitObject);
				CurrentArea = hitObject;
				
				player.UpItem();
			}
		}
		
		if (player.TakeItem && Input.IsActionJustPressed("DropItem")){
			
			player.DropItem();
		}
	}
}
