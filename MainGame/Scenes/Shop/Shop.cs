using Godot;
using System;

public partial class Shop : Control
{
    [Export] private Label CashLabel;
    [Export] private Button CashUpgradeButton;
    [Export] private Button ScoreUpgradeButton;
    [Export] private Button IncreaseDamageButton;
    [Export] private Button MainMenu;
    [Export] private Button NewRun;

    RunData runData;

    public override void _Ready()
    {
        runData = GetNode<RunData>("/root/RunData");

        MainMenu.Pressed += OnMainMenuPressed;
        NewRun.Pressed += OnNewRunPressed;

    }

    private void OnMainMenuPressed()
    {
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/MainMenu/main_menu.tscn");
    }

    private void OnNewRunPressed()
    {
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/PlayScene/play_scene.tscn");
        runData.ResetRun();
    }

}
