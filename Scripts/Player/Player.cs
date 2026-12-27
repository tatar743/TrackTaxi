using Godot;
using System;

public partial class Player : CharacterBody3D{
	
	public float WalkSpeed = 5f;
	
	//motion
	public Vector3 velocity;
	public Vector3 Direction;
	public Vector2 InputDirection;
	
	//Gravity
	public float Gravity = 0.5f;
	public float JumpSpeed = 6f;
	
	public RayItem RayItem;
	public Node3D ItemNode;
	public Node3D GunNode;
	public Node3D GunObject;
	
	public Camera3d Camera;
	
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
		TeleportationObjectsInItemNode();
		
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
				//сделать анимацию достования оружия;
			}
		}
	}
	
	
	public float GetGravity(float delta, float velocityY){
		
		if(IsOnFloor() && Input.IsActionJustPressed("Jump")){
			
			velocityY += JumpSpeed;
		}
		else if (!IsOnFloor()){
			
			velocityY -= Gravity;
		}
		
		return velocityY;
	}
	
	
	public void DropItem(){
		
		WalkSpeed = 5f;
		
		if (RayItem.ParentObject == null) return;
		
		RayItem.ParentObject.GlobalPosition = new Vector3(
			
			ItemNode.GlobalPosition.X,
			ItemNode.GlobalPosition.Y - 0.6f,
			ItemNode.GlobalPosition.Z
		);
		RayItem.ParentObject.GlobalRotation = this.GlobalRotation;
		
		if (RayItem.CurrentArea != null){
			RayItem.RemoveException(RayItem.CurrentArea);
			RayItem.CurrentArea = null;
		}
			
		RayItem.ParentObject = null;
		TakeItem = false;
	}
	
	
	public void UpItem(){
		
		WalkSpeed = 3f;
		
		if (TakeGun && GunObject != null){
			GunObject.Visible = false;
			BulletNumbersLabel.Visible = false;
			CurrentHotBar = 0;
		}
		
		EmitSignal(SignalName.HandsInItemPosition);
		
		RayItem.ParentObject.GlobalPosition = ItemNode.GlobalPosition;
		TakeItem = true;
	}
	
	
	public void UpGun(){
		
		GunObject = RayItem.ParentObject;
		
		if (GunObject != null){
			GunObject.GlobalPosition = GunNode.GlobalPosition;
			GunObject.Visible = false;
		}
		
		TakeGun = true;
		CurrentHotBar = 0;
		HandPositionChangeModeForItem();
	}
	
	
	public void TeleportationObjectsInItemNode(){
		
		if (TakeItem && RayItem.ParentObject != null){
			
			RayItem.ParentObject.GlobalPosition = ItemNode.GlobalPosition;
			RayItem.ParentObject.GlobalRotation = new Vector3(Camera.GlobalRotation.X, Camera.GlobalRotation.Y, 0f);
		}
		
		else if (TakeGun && GunObject != null){
			
			GunObject.GlobalPosition = GunNode.GlobalPosition;
			GunObject.GlobalRotation = GunNode.GlobalRotation;
		}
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
