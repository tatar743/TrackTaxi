using Godot;
using System;

public partial class Pistol : RigidBody3D{
	
	[Export] public PackedScene bulletScene;
	
	public Player player;
	public Camera3d camera;
	
	public Node3D ShootNode;
	
	public int BulletNumber = 30;
	public int CurrentBulletNumber = 30;
	
	public float RecoilEnergy = 20f;
	public float SpeedReturningBackPistol = 2f;
	
	public override void _Ready(){
		
		AddToGroup("WeaponsGroup");
		
		ShootNode = GetNode<Node3D>("ShootNode");
		player = (Player)GetTree().GetFirstNodeInGroup("PlayerGroup");
		camera = player.Camera;
	}
	
	
	public override void _Process(double delta){
		
		Vector3 rotationa = player.HandNode.Rotation;
		rotationa.X = Mathf.MoveToward(rotationa.X, 0f, SpeedReturningBackPistol);
		player.HandNode.Rotation = rotationa;
		
		if (Input.IsActionJustPressed("Reloading")){
			
			CurrentBulletNumber = 30;
		}
		
		if (player.CurrentHotBar == 1 && CurrentBulletNumber > 0 && Input.IsActionJustPressed("PiwPaw")){
			
			CreateBullet();
			CurrentBulletNumber--;
			
			Vector3 rotation = player.HandNode.Rotation;
			
			rotation.X = Mathf.Min(rotation.X + Mathf.DegToRad(RecoilEnergy), Mathf.DegToRad(50f));
			player.HandNode.Rotation = rotation;
			//звук
		}
	}
	
	
	public void CreateBullet(){
		
		Node3D bullet = (Node3D)bulletScene.Instantiate();
		GetTree().CurrentScene.AddChild(bullet);
		bullet.GlobalPosition = ShootNode.GlobalPosition;
		bullet.GlobalRotation = ShootNode.GlobalRotation;
	}
}
