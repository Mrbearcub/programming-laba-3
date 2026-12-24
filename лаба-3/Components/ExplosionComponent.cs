using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class ExplosionComponent : DamagingComponent
{
    // Радиус взрыва
    [Export]
    public float ExplosionRadius { get; set; } = 4f;

    // Урон от взрыва
    [Export]
    public float ExplosionDamage { get; set; } = 25f;

    // Не даём одному снаряду взорваться дважды
    private bool _exploded = false;
	
    
public override void ApplyDamage(Node3D target)
{
    if (_exploded)
        return;

    // Проверяем, что попали во врага
    if (!target.IsInGroup(TargetGroup))
        return;

    _exploded = true;

    GD.Print($"Попадание в: {target.Name}");
    GD.Print($"Целевая группа: {TargetGroup}");
    GD.Print($"Маска взрыва: {CollisionMask}");
    GD.Print($"Радиус взрыва: {ExplosionRadius}");

    // Создаём сферу взрыва
    var sphere = new SphereShape3D
    {
        Radius = ExplosionRadius
    };

    var query = new PhysicsShapeQueryParameters3D
    {
        Shape = sphere,
        Transform = new Transform3D(
            Basis.Identity,
            GlobalPosition
        ),
        CollisionMask = CollisionMask,
        CollideWithBodies = true,
        CollideWithAreas = false
    };

    // Находим все тела внутри радиуса
    var results = GetWorld3D()
        .DirectSpaceState.IntersectShape(query, 128);

    GD.Print($"Найдено объектов: {results.Count}");

    // Запоминаем, кому уже нанесли урон
    var damaged = new HashSet<ulong>();

    // Локальная функция нанесения урона
    void DamageTarget(Node3D body)
    {
        if (!GodotObject.IsInstanceValid(body))
            return;

        GD.Print($"Проверяем объект: {body.Name}");

        if (!body.IsInGroup(TargetGroup))
        {
            GD.Print("Объект не входит в нужную группу");
            return;
        }

        if (!damaged.Add(body.GetInstanceId()))
            return;

        HealthComponent health =
            body.GetNodeOrNull<HealthComponent>(
                "HealthComponent"
            );

        if (health == null)
        {
            GD.Print($"Нет HealthComponent у {body.Name}");
            return;
        }

        GD.Print($"Наносим {ExplosionDamage} урона: {body.Name}");

        health.TakeDamage(ExplosionDamage);
    }

    // Гарантированно обрабатываем прямое попадание
    DamageTarget(target);

    // Обрабатываем остальных врагов в радиусе
    foreach (var hit in results)
    {
        if (hit["collider"].AsGodotObject()
            is Node3D body)
        {
            DamageTarget(body);
        }
    }

    // Показываем визуальный эффект
    ShowExplosion();

    // Удаляем пулю
    if (DestroyOnHit)
        Destroy();
}


    private void ShowExplosion()
    {
        // Создаём сферическую модель
        var effect = new MeshInstance3D
        {
            Mesh = new SphereMesh
            {
                Radius = 1f,
                Height = 2f
            }
        };

        // Полупрозрачный оранжевый материал
        var material = new StandardMaterial3D
        {
            Transparency =
                BaseMaterial3D.TransparencyEnum.Alpha,

            AlbedoColor =
                new Color(1f, 0.35f, 0f, 0.3f),

            ShadingMode =
                BaseMaterial3D.ShadingModeEnum.Unshaded
        };

        effect.MaterialOverride = material;

        // Добавляем эффект в игровую сцену
        GetTree().CurrentScene.AddChild(effect);

        effect.GlobalPosition = GlobalPosition;
        effect.Scale = Vector3.One * 0.1f;

        // Быстро увеличиваем размер сферы
        Tween tween = effect.CreateTween();

        tween.TweenProperty(
            effect,
            "scale",
            Vector3.One * ExplosionRadius,
            0.2f
        );

        // Удаляем эффект после анимации
        tween.TweenCallback(
            Callable.From(effect.QueueFree)
        );
    }
}
