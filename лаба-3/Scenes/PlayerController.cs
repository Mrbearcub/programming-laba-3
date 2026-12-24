using Godot;
using System;

public partial class PlayerController : CharacterBody3D
{
	[Export]
	public float Speed = 5.0f;
	[Export]
	public float JumpVelocity = 4.5f;
	[Export]
    public float MouseSensitivity { get; set; } = 0.003f;

	private Node3D _head;

	public override void _Ready()
    {
        // Находим голову
        _head = GetNode<Node3D>("Head");

        // Захватываем курсор
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("Jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector(
            "move_left",
            "move_right",
            "move_forward",
            "move_backward"
        );
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	 public override void _UnhandledInput(InputEvent @event)
    {
        // Освобождаем курсор
        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            return;
        }

        // Повторно захватываем курсор
        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.ButtonIndex == MouseButton.Left &&
            mouseButton.Pressed &&
            Input.MouseMode == Input.MouseModeEnum.Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            return;
        }

        // Поворот только при захваченной мыши
        if (Input.MouseMode != Input.MouseModeEnum.Captured)
            return;

        if (@event is InputEventMouseMotion mouseMotion)
        {
            // Поворачиваем игрока по горизонтали
            RotateY(
                -mouseMotion.Relative.X * MouseSensitivity
            );

            // Поворачиваем голову по вертикали
            _head.RotateX(
                -mouseMotion.Relative.Y * MouseSensitivity
            );

            // Ограничиваем вертикальный поворот
            Vector3 rotation = _head.Rotation;

            rotation.X = Mathf.Clamp(
                rotation.X,
                Mathf.DegToRad(-80),
                Mathf.DegToRad(80)
            );

            _head.Rotation = rotation;
        }
	}
}
