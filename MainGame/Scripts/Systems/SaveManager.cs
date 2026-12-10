using Godot;
using System;
using System.Text.Json;

public partial class SaveManager : Node
{
    private const string SavePath = "user://save.json";

    public SaveData Data {get; private set;} = new();

    public override void _Ready()
    {
        LoadGame();
    }

    public override void _ExitTree()
    {
        SaveGame();
    }


    public void SaveGame()
    {
        string json = JsonSerializer.Serialize(Data, new JsonSerializerOptions{WriteIndented = true});

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);

        if (file == null)
        {
            GD.PrintErr("Could not open the save file to write.");
            return;
        }
        
        file.StoreString(json);
        GD.Print("Game Saved!");
    }

    public void LoadGame()
    {
        if (!FileAccess.FileExists(SavePath))
        {
            GD.Print("No save file found, creating a new save.");
            Data = new SaveData();
            SaveGame();
            return;
        }

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);

        if (file == null)
        {
            GD.PrintErr("Could not open the save file.");
        }

        string json = file.GetAsText();
        Data = JsonSerializer.Deserialize<SaveData>(json)
            ?? new SaveData();
        
        GD.Print("Save data loaded succesfully!");
    }

}
