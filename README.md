# Лабораторная работа № 3 — автоматическое сражение в Godot

Проект представляет собой трёхмерную сцену, на которой башня автоматически обнаруживает противников и стреляет по ним. Враги движутся по полю, выбирают цель, приближаются к ней и ведут ответный огонь. Объекты уничтожаются, когда их здоровье заканчивается.

## Запуск

1. Установить Godot 4.7 с поддержкой .NET и .NET SDK 8.0. В проекте указан Godot.NET.Sdk версии 4.7.2.
2. Импортировать файл `project.godot` в Godot.
3. Открыть проект и запустить главную сцену клавишей F5. Главная сцена — `Scenes/GameField.tscn`.

Управление не требуется: сражение происходит автоматически.

## Структура проекта

```text
Components/
├── HealthComponent.cs
├── MoveComponent.cs
├── ShootComponent.cs
└── VisibilityComponent.cs
Scenes/
├── GameField.tscn
├── Tower.tscn
├── Enemy.tscn
├── Bullet.tscn
├── Bullet_Enemy.tscn
└── Bullet.cs
project.godot
Практика-3.csproj
Практика-3.sln
```

В папке Components находятся универсальные компоненты поведения, а в Scenes — игровые сцены и скрипт снаряда.

## Структура сцен

### GameField.tscn — игровое поле

```text
Field (Node3D)
├── Floor (Node3D)
│   ├── StaticBody3D
│   │   └── CollisionShape3D
│   ├── MeshInstance3D
│   └── Camera3D
├── DirectionalLight3D
├── Tower (экземпляр Tower.tscn)
├── Enemy3 (экземпляр Enemy.tscn)
├── Enemy (экземпляр Enemy.tscn)
└── Enemy2 (экземпляр Enemy.tscn)
```

Сцена содержит пол с коллизией, камеру с видом сверху, источник освещения, одну башню и три экземпляра врага. Снаряды добавляются в Field во время выполнения.

### Tower.tscn — башня

```text
Tower (CharacterBody3D, группа Tower)
├── CollisionShape3D
├── MeshInstance3D
├── HealthComponent (Node)
├── ShootComponent (Node3D)
│   ├── MeshInstance3D
│   └── Timer (создаётся в _Ready)
├── VisibilityComponent (Area3D)
│   └── CollisionShape3D
└── Node3D
    └── MeshInstance3D
```

Башня неподвижна, имеет здоровье, область обнаружения противников и пушку. VisibilityComponent связан с ShootComponent через экспортируемую ссылку. Компонент движения отсутствует.

### Enemy.tscn — противник

```text
Enemy (CharacterBody3D, группа Enemy)
├── CollisionShape3D
├── MeshInstance3D
├── HealthComponent (Node)
├── Node3D
│   └── MeshInstance3D
├── ShootComponent (Node3D)
│   ├── MeshInstance3D
│   └── Timer (создаётся в _Ready)
├── VisibilityComponent (Area3D)
│   └── CollisionShape3D
└── MoveComponent (Node)
```

Враг использует те же компоненты здоровья, стрельбы и обнаружения, что и башня. Дополнительно он имеет MoveComponent. VisibilityComponent передаёт найденную цель обоим компонентам.

### Bullet.tscn и Bullet_Enemy.tscn — снаряды

```text
Bullet / Bullet_Enemy (Area3D, скрипт Bullet)
├── CollisionShape3D
└── MeshInstance3D
```

Обе сцены используют один класс Bullet, но отличаются материалом и настройками физических слоёв. Снаряд башни светится белым цветом и обнаруживает тела слоя 2; снаряд врага — красным цветом и использует стандартный слой и маску 1. Сигнал body_entered связан с методом OnBulletBodyEntered.

## Назначение компонентов

| Компонент | Базовый класс | Назначение |
|---|---|---|
| HealthComponent | Node | Хранит максимальное и текущее здоровье, принимает урон, удаляет родительский объект при исчерпании здоровья. |
| MoveComponent | Node | Управляет скоростью родительского CharacterBody3D. Движется к цели или к началу координат при её отсутствии. Останавливается в заданном радиусе. |
| ShootComponent | Node3D | Поворачивается к цели, управляет таймером стрельбы, создаёт снаряды и передаёт им скорость и урон. |
| VisibilityComponent | Area3D | Учитывает вход и выход тел из области обнаружения, исключает союзников, выбирает ближайшую подходящую цель и передаёт её другим компонентам. |
| Bullet (скрипт снаряда) | Area3D | Перемещает снаряд вперёд, при столкновении наносит урон объекту с HealthComponent и удаляет себя. |

Первые четыре класса отмечены атрибутом GlobalClass, поэтому их можно добавлять как пользовательские типы узлов в редакторе.

## Реализованная логика

### 1. Обнаружение и выбор цели

VisibilityComponent подписывается на BodyEntered и BodyExited при наличии CollisionShape3D. При входе тела он проверяет группы Tower и Enemy, чтобы исключить союзников, и наличие HealthComponent. Подходящие тела хранятся в detectedBodies.

В каждом кадре выбирается ближайший объект по расстоянию между глобальными позициями. Цель передаётся в ShootComponent и, если он имеется, в MoveComponent методом SetTarget. Если подходящих объектов нет, передаётся null.

### 2. Движение врагов

MoveComponent сохраняет ссылку на родительский CharacterBody3D. В каждом физическом кадре вычисляет направление к цели или к точке (0, 0, 0), нормализует его и устанавливает скорость по осям X и Z. Перемещение выполняется через MoveAndSlide. При достижении StopRadius скорость обнуляется.

### 3. Автоматическая стрельба

ShootComponent поворачивается к цели с помощью LookAt и запускает повторяющийся Timer. Интервал между выстрелами равен 1 / FireRate. По сигналу Timeout создаётся экземпляр BulletScene, который добавляется на игровое поле. Ему передаются позиция, поворот, скорость и урон.

При отсутствии цели таймер останавливается, а компонент вращается вокруг оси Y в поисковом режиме.

### 4. Снаряды, урон и уничтожение

Bullet перемещается вдоль локальной отрицательной оси Z с учётом времени физического кадра. При входе тела в область снаряда проверяется, является ли оно CharacterBody3D, и ищется его HealthComponent. Если компонент найден, вызывается TakeDamage. После любого обработанного столкновения с телом снаряд удаляется.

HealthComponent в _Ready устанавливает CurrentHealth равным MaxHealth. При получении урона вычитает его из CurrentHealth и при значении не больше нуля удаляет родительский объект через QueueFree.

### 5. Различия между башней и врагом

| Параметр | Башня | Враг |
|---|---:|---:|
| Максимальное здоровье | 300 | 100 |
| Урон снаряда | 15 | 10 |
| Скорострельность, выстрелов/с | 3 | 2 |
| Параметр скорости снаряда | 50 | 50 |
| Радиус области обнаружения | ≈ 10 | ≈ 9,03 |
| Параметр скорости движения | — | 5 |
| Радиус остановки | — | 5 |

Разные характеристики задаются через Export в инспекторе без создания отдельных классов для башни и врага.

## Проверка механик

- При запуске на поле должны находиться одна башня и три врага.
- Враги без цели движутся к началу координат.
- При обнаружении противника компоненты выбирают ближайшую доступную цель; пушки направляются на неё и начинают стрельбу.
- Враг прекращает приближение при достижении радиуса остановки.
- Попадания уменьшают здоровье, а объекты с исчерпанным здоровьем удаляются.
- При отсутствии целей стрельба прекращается.

# UML-диаграмма классов

```mermaid
classDiagram
    direction TB

    class Node
    class Node3D
    class CollisionObject3D
    class Area3D
    class PhysicsBody3D
    class CharacterBody3D
    class Timer

    class HealthComponent {
        -Node3D parentNode
        #float MaxHealth
        #float CurrentHealth
        +_Ready() void
        +TakeDamage(float damage) void
        -Die() void
    }

    class MoveComponent {
        #CharacterBody3D parentNode
        #Node3D Target
        #float speed
        #float StopRadius
        +_Ready() void
        +SetTarget(Node3D target) void
        +_PhysicsProcess(double delta) void
        -Move(CharacterBody3D p) void
    }

    class ShootComponent {
        -PackedScene BulletScene
        -float BulletSpeed
        -float BulletDamage
        -float FireRate
        -Node3D Target
        -Timer shootTimer
        +_Ready() void
        +SetTarget(Node3D target) void
        +_Process(double delta) void
        -TryShoot() void
        -SpawnBullet() void
        -TurnOnCannon() void
        -TurnOffCannon() void
    }

    class VisibilityComponent {
        -Node3D parentNode
        -Node3D Target
        +ShootComponent shootComponent
        +MoveComponent moveComponent
        -Array~Node3D~ detectedBodies
        +_Ready() void
        +_Process(double delta) void
        -OnBodyEntered(Node3D body) void
        -OnBodyExited(Node3D body) void
    }

    class Bullet {
        -float Speed
        -float Damage
        +SetSpeed(float s) void
        +SetDamage(float d) void
        +_PhysicsProcess(double delta) void
        +OnBulletBodyEntered(Node3D body) void
    }

    Node <|-- Node3D
    Node <|-- Timer
    Node3D <|-- CollisionObject3D
    CollisionObject3D <|-- Area3D
    CollisionObject3D <|-- PhysicsBody3D
    PhysicsBody3D <|-- CharacterBody3D

    Node <|-- HealthComponent
    Node <|-- MoveComponent
    Node3D <|-- ShootComponent
    Area3D <|-- VisibilityComponent
    Area3D <|-- Bullet

    VisibilityComponent --> "0..1" ShootComponent : SetTarget
    VisibilityComponent --> "0..1" MoveComponent : SetTarget
    VisibilityComponent ..> HealthComponent : проверяет наличие
    ShootComponent *-- "1" Timer : таймер стрельбы
    ShootComponent ..> Bullet : создаёт
    Bullet ..> HealthComponent : TakeDamage
    HealthComponent --> Node3D : parentNode
    VisibilityComponent --> Node3D : parentNode и Target
    MoveComponent --> CharacterBody3D : parentNode
```
