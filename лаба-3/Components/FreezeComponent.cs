using Godot;

[GlobalClass]
public partial class FreezeComponent : DamagingComponent
{
    // Длительность замедления
    [Export]
    public float FreezeDuration { get; set; } = 3f;

    // Доля исходной скорости
    [Export(PropertyHint.Range, "0,1,0.05")] //Ползунок от 0 до 1 с шагом 0.05
    public float SpeedMultiplier { get; set; } = 0.4f;

    // Переопределяем нанесение урона
    public override void ApplyDamage(Node3D target)
    {
        // Проверяем группу цели
        if (!target.IsInGroup(TargetGroup))
            return;

        // Ищем компонент движения
        MoveComponent move =
            target.GetNodeOrNull<MoveComponent>(
                "MoveComponent"
            );

        // Если компонент найден — замедляем
        if (move != null)
        {
            move.ApplySlow(
                SpeedMultiplier,
                FreezeDuration
            );
        }

        // Используем стандартную логику урона
        base.ApplyDamage(target);
    }
}

