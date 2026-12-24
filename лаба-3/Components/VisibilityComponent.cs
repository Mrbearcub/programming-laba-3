
using Godot;
using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

// Позволяет добавлять VisibilityComponent как отдельный тип узла в Godot
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    // Родительский объект, которому принадлежит компонент видимости
    private Node3D parentNode;

    // Текущая цель, выбранная среди обнаруженных объектов
    private Node3D Target;

    // Ссылка на компонент стрельбы
    // [Export] позволяет назначить его через Inspector
    [Export]
    public ShootComponent shootComponent;

    // Ссылка на компонент движения, через него будем передавать цель для преследования
    [Export]
    public MoveComponent moveComponent;

    // Массив объектов, находящихся в области обнаружения
    // Храним только объекты, которые подходят под условия поиска
    private Godot.Collections.Array<Node3D> detectedBodies = new Godot.Collections.Array<Node3D>();

    // Вызывается при готовности узла в дереве сцены
    public override void _Ready()
    {
        // Получаем родительский объект
        parentNode = GetParent<Node3D>();

        // Проверяем наличие дочернего CollisionShape3D
        if (this.GetNodeOrNull<CollisionShape3D>("CollisionShape3D") != null)
        {
            this.BodyEntered += (Node3D body) => OnBodyEntered(body); // Подписываемся на сигнал входа физического тела в область. При входе вызывается OnBodyEntered(body)
            this.BodyExited += (Node3D body) => OnBodyExited(body); // Подписываемся на сигнал выхода физического тела из области. При выходе вызывается OnBodyExited(body)
            
            Godot.Collections.Array<Node3D> overlappingBodies = GetOverlappingBodies(); // Получаем тела, которые уже находятся внутри области

            // Перебираем все найденные тела
            for (int i = 0; i < overlappingBodies.Count; i++)
            {
                OnBodyEntered(overlappingBodies[i]); // Обрабатываем их так, словно они только что вошли
            }
        }
    }

    // Вызывается, когда физическое тело входит в область видимости
    private void OnBodyEntered(Node3D body)
    {
        // Флаг, показывающий, принадлежит ли объект к той же группе
        bool isInSameGroup = false;

        // Проверяем принадлежность к одинаковым группам
        if (
            (body.IsInGroup("Enemy") && parentNode.IsInGroup("Enemy"))
            ||
            (body.IsInGroup("Tower") && parentNode.IsInGroup("Tower"))
            ||
            (body.IsInGroup("Core") && parentNode.IsInGroup("Core"))
        )
        {
            // Если оба объекта — враги или обе являются башнями, считаем их союзниками
            isInSameGroup = true;
        }

        // Если объект не относится к той же группе
        if (!isInSameGroup)
        {
            // Ищем у объекта компонент здоровья
            HealthComponent h =
                body.GetNodeOrNull<HealthComponent>("HealthComponent");

            // Если компонент здоровья существует, значит, объект можно выбрать в качестве цели
            if (h != null)
            {
                detectedBodies.Add(body); // Добавляем объект в список обнаруженных тел
            }
        }
    }

    // Вызывается, когда объект выходит из области обнаружения
    private void OnBodyExited(Node3D body)
    {
        detectedBodies.Remove(body); // Удаляем объект из списка потенциальных целей
    }

    // Вызывается каждый кадр
    public override void _Process(double delta)
    {
        // Переменная для хранения ближайшего обнаруженного объекта
        // Изначально цель отсутствует
        Node3D closestBody = null;

        // Перебираем все обнаруженные объекты
        for (int i = 0; i < detectedBodies.Count; i++)
        {
            // Вычисляем вектор от обнаруженного объекта до текущего компонента видимости
            Vector3 distanceToTarget =
                GlobalPosition - detectedBodies[i].GlobalPosition;

            // Проверяем:
            // 1. Ближайший объект ещё не найден
            // ИЛИ
            // 2. Текущий объект находится ближе предыдущего
            if (
                (closestBody == null)
                ||
                (
                    distanceToTarget.Length() < (GlobalPosition - closestBody.GlobalPosition).Length()
                )
            )
            {
                // Запоминаем текущий объект как ближайший
                closestBody = detectedBodies[i];
            }
        }

        // Назначаем ближайший найденный объект текущей целью
        // Если список пуст, Target станет null
        Target = closestBody;

        // Если у объекта есть компонент стрельбы
        if (shootComponent != null)
        {
            // Передаём ему найденную цель
            shootComponent.SetTarget(Target);
        }

        // Если у объекта есть компонент движения
        if (moveComponent != null)
        {
            // Передаём ему ту же цель для преследования
            moveComponent.SetTarget(Target);
        }
    }
}

