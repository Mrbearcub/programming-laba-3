using Godot;
using System;

// Класс пули, наследуется от Area3D
public partial class Bullet : Area3D
{
    // Скорость движения пули
    private float Speed = 100f;

    // Урон, который пуля наносит при попадании
    private float Damage = 10f;

    // Метод установки скорости пули
    // s — новая скорость, передаваемая извне
    public void SetSpeed(float s)
    {
        Speed = s;
    }

    // Метод установки урона пули
    // d — количество урона, передаваемое извне
    public void SetDamage(float d)
    {
        Damage = d;
    }

    // Вызывается каждый физический кадр
    public override void _PhysicsProcess(double delta)
    {
        // Перемещаем пулю вперёд относительно её направления
        Position += -Transform.Basis.Z * Speed * (float)delta;
    }
}
