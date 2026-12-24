
using Godot;
using Godot.Collections;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

// Позволяет добавлять ShootComponent как отдельный тип узла в Godot
[GlobalClass]
public partial class ShootComponent : Node3D
{
    // Сцена пули, которую будем создавать при выстреле
    // PackedScene хранит шаблон объекта (сцену)
    [Export]
    private PackedScene BulletScene;

    // Скорость полёта пули
    [Export]
    private float BulletSpeed = 100f;

    // Урон, который наносит одна пуля
    [Export]
    private float BulletDamage = 10f;

    // Количество выстрелов в секунду
    [Export]
    private float FireRate = 2f;

    // Объект, в который должна целиться пушка
    private Node3D Target;

    // Создаём таймер, отвечающий за интервалы между выстрелами
    private Timer shootTimer = new Timer();

    // Вызывается один раз при готовности узла в дереве сцены
    public override void _Ready()
    {
        // Вычисляем интервал между выстрелами
        shootTimer.WaitTime = 1.0f / FireRate;

        // Таймер будет повторяться
        shootTimer.OneShot = false;

        // Добавляем таймер как дочерний узел shootComponent
        AddChild(shootTimer);

        // Подписываемся на сигнал Timeout
        // Когда время таймера истечёт, вызывается TryShoot()
        shootTimer.Timeout += () => TryShoot();
    }

    // Проверяет, можно ли создать пулю
    private void TryShoot()
    {
        // Если сцена пули назначена в Inspector
        if (BulletScene != null)
            SpawnBullet(); // Создаём пулю
        else
            GD.Print("No bullet scene attached"); // Выводим сообщение
    }

    // Метод создания и настройки пули
    private void SpawnBullet()
    {
        // Создаём экземпляр сцены пули
        Bullet bullet = BulletScene.Instantiate<Bullet>();

        // Добавляем пулю в текущую сцену так, чтобы пуля не была дочерним объектом пушки
        GetTree().CurrentScene.AddChild(bullet);

        // Устанавливаем глобальную позицию пули, пуля появляется в том же месте, где находится ShootComponent
        bullet.GlobalPosition = GlobalPosition - GlobalBasis.Z * 2f;

        // Передаём пуле поворот пушки
        bullet.Rotation = GlobalRotation;

        // Устанавливаем скорость пули
        bullet.SetSpeed(BulletSpeed);

        // Устанавливаем урон пули
        bullet.SetDamage(BulletDamage);
    }

    // Включает стрельбу
    private void TurnOnCannon()
    {
        // Проверяем, остановлен ли таймер
        if (shootTimer.IsStopped())
            shootTimer.Start(); // Запускаем таймер
    }

    // Выключает стрельбу
    private void TurnOffCannon()
    {
        // Проверяем, работает ли таймер
        if (!shootTimer.IsStopped())
            shootTimer.Stop(); // Останавливаем таймер
    }

    // Устанавливает цель для пушки
    // target — объект, за которым пушка должна следить
    public void SetTarget(Node3D target)
    {
        // Сохраняем ссылку на цель
        Target = target;
    }

    // Вызывается каждый кадр
    public override void _Process(double delta)
    {
        // Если у пушки есть цель
        if (Target != null)
        {
            // Поворачиваем пушку в сторону цели
            LookAt(Target.GlobalPosition);

            // Включаем стрельбу по цели
            TurnOnCannon();
        }
        else
        {
            // Если цели нет, прекращаем стрельбу
            TurnOffCannon();

            // Плавно вращаем пушку вокруг оси Y
            Rotation = new Vector3(
                Rotation.X, // Сохраняем поворот вокруг X

                // Увеличиваем поворот вокруг Y
                Rotation.Y + (float)delta * 0.5f,

                Rotation.Z // Сохраняем поворот вокруг Z
            );
        }
    }
}
