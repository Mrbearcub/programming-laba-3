
using Godot;

[GlobalClass]
public partial class HealthComponent : Node
{
    // Сигнал уничтожения объекта
    [Signal]
    public delegate void DiedEventHandler();

    // Родительский объект
    private Node3D _parentNode;

    // Максимальное здоровье
    [Export]
    public float MaxHealth { get; set; } = 100f;

    // Текущее здоровье
    public float CurrentHealth { get; private set; }

    // Защита от повторного уничтожения
    private bool _isDead = false;

    public override void _Ready()
    {
        _parentNode = GetParent<Node3D>();

        CurrentHealth = MaxHealth;
    }

    // Получение урона
    public void TakeDamage(float damage)
    {
        if (_isDead || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(
            CurrentHealth - damage,
            0f
        );

        GD.Print($"{_parentNode.Name}: {CurrentHealth}/{MaxHealth} HP");

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;

        // Сообщаем другим объектам о смерти
        EmitSignal(SignalName.Died);

        // Удаляем объект
        _parentNode.QueueFree();
    }
}
