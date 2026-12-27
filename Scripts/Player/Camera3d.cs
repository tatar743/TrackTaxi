using System;
using Godot;

public partial class Camera3d : Camera3D
{
	[Export] public Player player;
	public Car car;
	public float Sensa = 0.01f;

	// Vertical = текущий pitch в радианах. Раньше его не было — метод не компилировался.
	[Export] public float Vertical = 0f;
	// Ссылка на оружие с полем CurrentRecoil (в градусах).
	// Если у тебя есть класс Pistol — замени dynamic на Pistol.
	public dynamic pistol;

	public Vector3 rotation;

	private float _yaw = 0f;
	private bool _wasInCar = false;

	public override void _Ready()
	{
		AddToGroup("camera");
		Input.MouseMode = Input.MouseModeEnum.Captured;

		if (pistol == null)
			pistol = GetTree().GetFirstNodeInGroup("WeaponsGroup");
	}

	private Car FindCar()
	{
		if (car != null && IsInstanceValid(car)) return car;
		car = GetTree().GetFirstNodeInGroup("CarGroup") as Car;
		return car;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (player == null) return;

		if (player.IsSitOnCar)
		{
			Car c = FindCar();
			if (c == null) return;

			if (!_wasInCar)
			{
				_wasInCar = true;
				_yaw = 0f;
				Vertical = 0f;
			}

			float carYaw = c.GlobalRotation.Y;
			GlobalRotation = new Vector3(Vertical, carYaw + _yaw, 0f);
		}
		else
		{
			if (_wasInCar)
			{
				_wasInCar = false;
				_yaw = 0f;
				Rotation = new Vector3(Vertical, 0f, 0f);
			}
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (player == null) return;

		if (@event is InputEventMouseMotion mm)
		{
			if (player.IsSitOnCar)
			{
				_yaw     -= mm.Relative.X * Sensa;
				Vertical -= mm.Relative.Y * Sensa;
				_yaw     = Mathf.Clamp(_yaw,     Mathf.DegToRad(-90f), Mathf.DegToRad(90f));
				Vertical = Mathf.Clamp(Vertical, Mathf.DegToRad(-90f), Mathf.DegToRad(90f));
			}
			else
			{
				_yaw = 0f;
				player.RotateY(-mm.Relative.X * Sensa);
				Vertical -= mm.Relative.Y * Sensa;
				Vertical = Mathf.Clamp(Vertical, Mathf.DegToRad(-90f), Mathf.DegToRad(90f));
				Rotation = new Vector3(Vertical, 0f, 0f);
			}
		}
	}
}
