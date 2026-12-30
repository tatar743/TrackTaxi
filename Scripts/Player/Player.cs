using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody3D{
	
	public float WalkSpeed = 5f;
	
	public Vector3 velocity;
	public Vector3 Direction;
	public Vector2 InputDirection;
	
	public float Gravity = 0.5f;
	public float JumpSpeed = 6f;
	
	public Car car;
	public RayItem RayItem;
	public Node3D ItemNode;
	public Node3D GunNode;
	public Node3D GunObject;
	
	public Camera3d Camera;
	
	public bool IsSit = false;
	public bool TakeItem = false;
	public bool TakeGun = false;
	public bool IsSitOnCar = false;
	public bool ShowHelp = false;
	
	public int CurrentHotBar;
	
	public Label BulletNumbersLabel;
	
	[Export] public Node3D HandNode;
	[Export] public Node3D LeftHand;
	[Export] public Node3D RightHand;
	[Export] public Node3D LeftHandPositionForItem;
	[Export] public Node3D RightHandPositionForItem;
	[Export] public Node3D LeftHandPositionForGun;
	[Export] public Node3D RightHandPositionForGun;
	
	
	public override void _Ready(){
		AddToGroup("PlayerGroup");
		
		RayItem = GetNode<RayItem>("Camera3D/RayItem");
		GunNode = GetNode<Node3D>("Camera3D/RayItem/HandNode/GunNode");
		ItemNode = GetNode<Node3D>("Camera3D/RayItem/HandNode/ItemNode");
		
		Camera = GetNode<Camera3d>("Camera3D");
		
		BulletNumbersLabel = GetNode<Label>("BulletNumbers");
		car = (Car)GetTree().GetFirstNodeInGroup("CarGroup");
		
		this.HandsInItemPosition += HandPositionChangeModeForItem;
		this.HandsInGunPosition += HandPositionChangeModeForGun;
	}
	
	
	public override void _PhysicsProcess(double delta){
		velocity = Velocity;
		
		InputDirection = Input.GetVector("Left", "Right", "Forward", "Back");
		Direction = (Transform.Basis * new Vector3(InputDirection.X, 0, InputDirection.Y));
		
		velocity.X = Direction.X * WalkSpeed;
		velocity.Z = Direction.Z * WalkSpeed;
		velocity.Y = GetGravity((float)delta, velocity.Y);
		
		Velocity = velocity;
		MoveAndSlide();
	}
	
	
	public override void _Process(double delta){
		TestOnEntranceExit();
		TestOnOpenTrunkTakeItem();
		
		if (IsSit && TakeItem){
			
			WalkSpeed = 2f;
		}

		else if (IsSit){
			WalkSpeed = 3f;
		}
		
		else if (!TakeItem || IsSit){
			
			WalkSpeed = 5f;
		}
		else if (TakeItem){
			
			WalkSpeed = 3f;
		}
		
		if (TakeItem || CurrentHotBar == 1){
			
			HandNode.Visible = true;
		}
		else{
			
			HandNode.Visible = false;
		}
		
		if (IsSitOnCar){
			
			Car Car = (Car)GetTree().GetFirstNodeInGroup("CarGroup");
			GlobalPosition = Car.DriverPlaceNode.GlobalPosition;
		}
	}
	
	public override void _Input(InputEvent @event){
		
		if (@event.IsActionPressed("TakeHotBar1")){
			
			if (CurrentHotBar == 1){
				
				if (GunObject != null) GunObject.Visible = false;
				
				HandPositionChangeModeForItem();
				CurrentHotBar = 0;
				BulletNumbersLabel.Visible = false;
			}
			else if (TakeGun == false){
				
				BulletNumbersLabel.Visible = false;
				CurrentHotBar = 0;
			}
			else{
				
				if (TakeItem){
					
					DropItem();
				}
				
				HandPositionChangeModeForGun();
				
				if (GunObject != null) GunObject.Visible = true;
				
				BulletNumbersLabel.Visible = true;
				CurrentHotBar = 1;
			}
		}
		
		if (@event.IsActionPressed("Sit")){
			
			IsSit = !IsSit;
			Sit();
		}
	}
	
	
	public float GetGravity(float delta, float velocityY){
		
		if (IsOnFloor() && Input.IsActionJustPressed("Jump")){
			
			velocityY += JumpSpeed;
		}
		else if (!IsOnFloor()){
			
			velocityY -= Gravity;
		}
		
		return velocityY;
	}
	
	
	public void Sit(){
		
		if (IsSit){
			Camera.Position = new Vector3(
							Camera.Position.X,
							Camera.Position.Y - 0.4f,
							Camera.Position.Z);
		}
		else if(!IsSit){
			Camera.Position = new Vector3(
							Camera.Position.X,
							1.56f,
							Camera.Position.Z);
		}
	}
	
	
	public void DropItem(){
		
		RayItem.ParentObject.Reparent(GetTree().CurrentScene, true);
		
		if (!IsSit)
			RayItem.ParentObject.GlobalPosition = ItemNode.GlobalPosition;
		else{
			RayItem.ParentObject.GlobalPosition = new Vector3(
				ItemNode.GlobalPosition.X,
				ItemNode.GlobalPosition.Y+0.3f,
				ItemNode.GlobalPosition.Z
			);
		}
		RayItem.ParentObject.GlobalRotation = GlobalRotation;
		
		if (RayItem.CurrentArea != null){
			
			RayItem.RemoveException(RayItem.CurrentArea);
			RayItem.CurrentArea = null;
		}
			
		RayItem.ParentObject = null;
		TakeItem = false;
	}
	
	
	public void UpItem(){
		
		if (TakeGun && GunObject != null){
			
			GunObject.Visible = false;
			BulletNumbersLabel.Visible = false;
			CurrentHotBar = 0;
		}
		
		EmitSignal(SignalName.HandsInItemPosition);
		
		RayItem.ParentObject.Reparent(ItemNode);
		RayItem.ParentObject.Position = Vector3.Zero;
		RayItem.ParentObject.Rotation = Vector3.Zero;
		
		TakeItem = true;
	}
	
	
	public void UpGun(){
		
		
		GunObject = RayItem.ParentObject;
		
		GunObject.Reparent(GunNode);
		GunObject.Position = Vector3.Zero;
		GunObject.Rotation = Vector3.Zero;
		GunObject.Visible = false;
		
		TakeGun = true;
		CurrentHotBar = 0;
		HandPositionChangeModeForItem();
	}
	

	public void TestOnEntranceExit(){
		
		if (ShowHelp && Input.IsActionJustPressed("InteractionItem")){
			
			Car Car = (Car)GetTree().GetFirstNodeInGroup("CarGroup");
			GlobalPosition = Car.DriverPlaceNode.GlobalPosition;
			
			WalkSpeed = 0f;
			JumpSpeed = 0f;
			IsSitOnCar = true;
		}
		
		if (IsSitOnCar && Input.IsActionJustPressed("ExitFromCar")){
			
			Car Car = (Car)GetTree().GetFirstNodeInGroup("CarGroup");
			GlobalPosition = Car.ExitFromCarNode.GlobalPosition;
			
			WalkSpeed = 5f;
			JumpSpeed = 6f;
			IsSitOnCar = false;
		}
	}
	
	
	public void TestOnOpenTrunkTakeItem(){

		if (TakeItem && RayItem.ParentObject != null && car.DoorInItems.IsWalkedToTrunkZone && Input.IsActionJustPressed("InteractionItem")){
			
			if (RayItem.CurrentArea != null){
				
				RayItem.RemoveException(RayItem.CurrentArea);
				RayItem.CurrentArea = null;
			}

			car.BoxItemNode.Items.Add(RayItem.ParentObject);
			
			
			RayItem.ParentObject.Reparent(car.BoxItemNode);
			RayItem.ParentObject.Position = Vector3.Zero;
			RayItem.ParentObject.Rotation = Vector3.Zero;
			
			RayItem.ParentObject = null;
			TakeItem = false;
			WalkSpeed = 5f;
		}
		else if (!TakeItem && car.BoxItemNode.Items.Count > 0 && car.DoorInItems.IsWalkedToTrunkZone && Input.IsActionJustPressed("InteractionItem")){
			
			int lastIndex = car.BoxItemNode.Items.Count - 1;
			RigidBody3D itemToTake = car.BoxItemNode.Items[lastIndex];

			RayItem.ParentObject = itemToTake;
			
			itemToTake.Reparent(ItemNode);
			itemToTake.Position = Vector3.Zero;
			itemToTake.Rotation = Vector3.Zero;

			Area3D itemArea = itemToTake.GetNodeOrNull<Area3D>("Area3D"); 
			if (itemArea != null){
				
				RayItem.AddException(itemArea);
				RayItem.CurrentArea = itemArea;
			}

			car.BoxItemNode.Items.RemoveAt(lastIndex);
			TakeItem = true;
		}
	}
	
	
	public void HandPositionChangeModeForGun(){
		
		LeftHand.GlobalPosition = LeftHandPositionForGun.GlobalPosition;
		RightHand.GlobalPosition = RightHandPositionForGun.GlobalPosition;
		
		LeftHand.GlobalRotation = LeftHandPositionForGun.GlobalRotation;
		RightHand.GlobalRotation = RightHandPositionForGun.GlobalRotation;
		
		if (TakeItem){
			
			DropItem();
		}
	}
	
	
	public void HandPositionChangeModeForItem(){
		
		LeftHand.GlobalPosition = LeftHandPositionForItem.GlobalPosition;
		RightHand.GlobalPosition = RightHandPositionForItem.GlobalPosition;
	}
	
	[Signal] public delegate void HandsInGunPositionEventHandler();
	[Signal] public delegate void HandsInItemPositionEventHandler();
}
