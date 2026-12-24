using Godot;

public partial class Core : StaticBody3D
{

	private void _on_health_component_died()
	{
		OnCoreDestroyed();
	}
    private void OnCoreDestroyed()
    {
        GD.Print("Ядро уничтожено! Игра окончена.");

        // Переходим к экрану поражения
        GetTree().CallDeferred(
            "change_scene_to_file",
            "res://Scenes/GameOver.tscn"
        );
    }
}
