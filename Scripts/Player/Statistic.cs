using Godot;
using System;

public partial class Statistic : Label{
	
	public Player player;
	public Car car;
	
	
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
		CarSpeed {car.Speed}";
	}
}
