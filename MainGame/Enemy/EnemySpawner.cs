using Godot;
using System;

public partial class EnemySpawner : Node2D
{
    [Export] public PackedScene EnemyScene;

    [Export] public int Rows = 3;
    [Export] public int Columns = 6;

    [Export] public float HorizontalSpacing = 100f;
    [Export] public float VerticalSpacing = 75f;

    [Export] public float MoveSpeed = 50f;
    [Export] public float MoveDistance = 300f;
    [Export] public float DropDistance = 20f;

    private Vector2 StartingPosition;
    private int direction = 1;
    private float distanceMoved = 0f;

    private int currentWave = 1;
    private int enemiesAlive = 0;

    public override void _Process(double delta)
    {
        float movement = MoveSpeed * (float)delta * direction;

        Position += new Vector2(movement, 0);

        distanceMoved += Mathf.Abs(movement); // Adds the absolute value to distance moved

        if (distanceMoved >= MoveDistance)
        {
            direction *= -1;

            distanceMoved = 0f;

            Position += new Vector2(0, DropDistance);
        }
    }


    public override void _Ready()
    {
        StartingPosition = Position;
        SpawnWave();
    }

    private void SpawnWave()
    {
        Position = StartingPosition;
        direction = 1;
        distanceMoved = 0f;

        GD.Print($"Starting wave {currentWave}");

        enemiesAlive = 0;

        for (int row = 0; row < Rows; row ++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Enemy enemy = EnemyScene.Instantiate<Enemy>();

                AddChild(enemy);

                enemy.Position = new Vector2(column * HorizontalSpacing, row * VerticalSpacing);

                enemy.Died += OnEnemyDied;

                enemiesAlive++;
            }
        }
    }

    private void OnEnemyDied()
    {
        enemiesAlive--;

        GD.Print($"Enemies remaining: {enemiesAlive}");

        if (enemiesAlive <= 0)
        {
            currentWave++;

            CallDeferred(nameof(SpawnWave));
        }
    }
}
