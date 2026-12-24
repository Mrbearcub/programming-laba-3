using Godot;

public partial class GameOver : Control
{
    public override void _Ready()
    {
        // Освобождаем мышь после поражения
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

	private void _on_button_pressed()
	{
		RestartGame();
	}

    private void RestartGame()
    {
        // Повторно загружаем игровое поле
        GetTree().ChangeSceneToFile(
            "res://Scenes/GameField.tscn"
        );
    }
}
