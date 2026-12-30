using Godot;
using System;
using System.Collections.Generic;

public partial class Statistic : Label{
	
	public Player player;
	public Car car;
	
	List<Node> objectlist = new();
	
	public override void _Ready(){
		
		player = (Player)this.GetParent<Player>();
		car = (Car)GetTree().GetFirstNodeInGroup("CarGroup");
		
	}
	
	
	public override void _Process(double delta){
		
		
		
		Text = @$"TakeItem {player.TakeItem}
		IsSitOnCar {player.IsSitOnCar}
		ShowHelp {player.ShowHelp}
		TakeGun {player.TakeGun}
		TakeItem {player.TakeItem}
		CurrentHotBar {player.CurrentHotBar}
		CarSpeed {car.Speed}
		IsWalkedToTrunkZone {car.DoorInItems.IsWalkedToTrunkZone}
		ParentObject {player.RayItem.ParentObject}
		BoxItemNodeList {string.Join(",", car.BoxItemNode.Items)}
		BoxItemNodeListCount {car.BoxItemNode.Items.Count}
		PlayerSpeed {player.WalkSpeed}
		PlayerIsSit {player.IsSit}";
	}
}
