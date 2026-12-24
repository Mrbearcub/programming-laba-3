using Godot;
using System;


public partial class Crawler : CharacterBody3D
{
    // Компонент нанесения урона
    private DamagingComponent _damagingComponent;

    public override void _Ready()
    {
        _damagingComponent = GetNode<DamagingComponent>("DamagingComponent");
    }

	private void _on_attack_timer_timeout()
	{
		Attack();
	}

    private void Attack()
    {
		
        // Получаем все физические тела в зоне атаки
        var bodies = _damagingComponent.GetOverlappingBodies();

        foreach (Node3D body in bodies)
        {
            // Проверяем, существует ли объект
            if (!GodotObject.IsInstanceValid(body))
                continue;
            // Наносим урон через общий компонент
            _damagingComponent.ApplyDamage(body);
        }
    }
}