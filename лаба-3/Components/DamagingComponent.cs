
using Godot;

[GlobalClass]
public partial class DamagingComponent : Area3D
{
    [Export]
    public float Damage { get; set; } = 10f;

    [Export]
    public bool DestroyOnHit { get; set; } = true;

	[Export]
	public bool ApplyOnEnter { get; set; } = true;

	[Export]
	public string TargetGroup { get; set; } = "Enemy";

    public override void _Ready()
    {

    }

    private void _on_body_entered(Node3D body)
    {
		GD.Print($"Столкновение с: {body.Name}");

    	if (!ApplyOnEnter)
        	return;

    	if (!body.IsInGroup(TargetGroup))
        	return;

    	ApplyDamage(body);
    }

    public virtual void ApplyDamage(Node3D target) //функция нанесения урона объекту
    {
        if (target is CharacterBody3D character)
        {
            HealthComponent h = character.GetNodeOrNull<HealthComponent>("HealthComponent");
            if (h != null)
                h.TakeDamage(Damage); // Наносим персонажу урон
        }

		if (target is StaticBody3D construction)
        {
            HealthComponent h = construction.GetNodeOrNull<HealthComponent>("HealthComponent");
            if (h != null)
                h.TakeDamage(Damage); // Наносим структуре урон
        }
        // Удаляем пулю после столкновения
        if (DestroyOnHit)
            Destroy();
    }

    protected virtual void Destroy()
    {
        // Удаляем объект, которому принадлежит компонент
        GetParent().QueueFree();
    }
}
