using Godot;
using System;

public partial class Car : CharacterBody3D{
	
	[Export] public BoxItemNode BoxItemNode;
	[Export] public DoorInItems DoorInItems;
	[Export] public Node3D DriverPlaceNode;
	[Export] public Node3D ExitFromCarNode;
	
	public Player player;
	public Camera3d camera;
	
	
	public const float StartSpeed = 2f;
	public const float MaxSpeed = 20f;
	public const float MaxBackSpeed = 10f;
	public const float TransionSpeedGo = 0.05f;
	public const float SpeedAcceleration = 0.08f;
	public const float SpeedStopAcceleration = 0.2f;
	public float Speed;
	
	
	public float Gravity = 0.5f;
	
	
	public Vector3 velocity;
	public Vector2 InputDirection;
	public Vector3 Direction;
	
	
	public override void _Ready(){
		
		AddToGroup("CarGroup");
		
		player = (Player)GetTree().GetFirstNodeInGroup("PlayerGroup");
		camera = (Camera3d)GetTree().GetFirstNodeInGroup("CameraGroup");
	}
	
	
	public override void _PhysicsProcess(double delta){
		
		if (player.IsSitOnCar){
			
			velocity = Velocity;
			
			InputDirection = Input.GetVector("Left", "Right", "Forward", "Back");
			CarRotation();
			Direction = (Transform.Basis * new Vector3(InputDirection.X, 0, InputDirection.Y));
		}
		
		velocity.Y = GetGravity(velocity.Y);
		
		if (InputDirection != Vector2.Zero){
			velocity.X = Direction.X * Speed;
			velocity.Z = Direction.Z * Speed;
		}
		else if (InputDirection == Vector2.Zero){
			velocity.X = Mathf.MoveToward(velocity.X, 0f, SpeedAcceleration);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0f, SpeedAcceleration);
		}
		
		Velocity = velocity;
		MoveAndSlide();
	}
	
	
	public override void _Process(double delta){
		
		if (player.IsSitOnCar){
			SmoothnessSpeed();
		}
		else if (!player.IsSitOnCar){
			Speed = Mathf.MoveToward(Speed, 0f, SpeedAcceleration);
		}
	}
	
	
	public float GetGravity(float velocityY){
		
		if (!IsOnFloor()){
			
			velocityY -= Gravity;
		}
		
		return velocityY;
	}
	
	
	public void CarRotation(){
		
		if (InputDirection.X > 0f){
			
			Vector3 rotation = Rotation;
			rotation.Y -= 0.02f;
			Rotation = rotation;
		}
		
		else if (InputDirection.X < 0f){
			
			Vector3 rotation = Rotation;
			rotation.Y += 0.02f;
			Rotation = rotation;
		}
	}
	
	
	public void SmoothnessSpeed(){
		
		if (InputDirection.Y < 0f){
			Speed = Mathf.MoveToward(Speed, MaxSpeed, StartSpeed * TransionSpeedGo);
		}
		if (InputDirection.Y > 0f){
			Speed = Mathf.MoveToward(Speed, MaxBackSpeed, TransionSpeedGo);
		}
		if (InputDirection.Y == 0f){
			Speed = Mathf.MoveToward(Speed, 0f, SpeedAcceleration);
		}
		if (Input.IsActionPressed("BrakeCar")){
			Speed = Mathf.MoveToward(Speed, 0f, SpeedStopAcceleration);
		}
	}
}
