using Godot;
using System;

public partial class MainMenu : Control
{
    [Export] private Button PlayButton;
    [Export] private Button QuitButton;

    public override void _Ready()
    {
        PlayButton.Pressed += OnPlayPressed;
        QuitButton.Pressed += OnQuitPressed;
    }

    private void OnPlayPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().ChangeSceneToFile(
            "res://MainGame/Scenes/PlayScene/play_scene.tscn"
        );
    }

    private void OnQuitPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().Quit();
    }

}
