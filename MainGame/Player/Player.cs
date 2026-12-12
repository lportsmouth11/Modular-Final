using Godot;
using System;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
    [Export] public float MoveSpeed = 300f;
    [Export] public int CurrentHealth = 3;
    [Export] PackedScene BulletScene;

    public float MovementDirection { get; private set; }

    private PlayerStateMachine StateMachine;

    public override void _Ready()
    {
        StateMachine = GetNode<PlayerStateMachine>("StateMachine");
        StateMachine.Initialize(this);

        InputReader inputReader = GetNode<InputReader>("/root/InputReader");

        inputReader.MoveInput += OnMoveInput;
        inputReader.PlayerShoot += OnShoot;
    }

    public override void _ExitTree()
    {
        InputReader inputReader = GetNodeOrNull<InputReader>("/root/InputReader");

        if (inputReader != null)
        {
            inputReader.MoveInput -= OnMoveInput;
            inputReader.PlayerShoot -= OnShoot;
        }
    }

    private void OnMoveInput(float direction)
    {
        if (StateMachine.IsDead)
        {
            return;
        }

        MovementDirection = direction;
    }

    private void OnShoot()
    {
        if (StateMachine.IsDead)
        {
            return;
        }

        Bullet bullet = BulletScene.Instantiate<Bullet>();

        GetTree().CurrentScene.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition;

        GameEvents.OnPlayerShot();
    }

    public void ApplyMovement(float direction)
    {
        Velocity = new Vector2(direction * MoveSpeed, 0);

        MoveAndSlide();
    }

    public void SetMovementDirection(float direction)
    {
        MovementDirection = direction;
    }

    public async Task TakeDamage(int damage)
    {
        if (StateMachine.IsDead || damage <= 0)
        {
            return;
        }

        CurrentHealth -= damage;

        GameEvents.OnPlayerDamaged();

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;

            StateMachine.ChangeState(StateMachine.Dead);

            GameEvents.OnPlayerDied();
        }

        await AnimateDamageTaken();
    }

    private async Task AnimateDamageTaken()
    {
        var playerPoly = GetNode<Polygon2D>("Polygon2D");
        var defaultColor = playerPoly.Color;

        playerPoly.Color = Colors.Red;

        await ToSignal(GetTree().CreateTimer(0.1), "timeout");

        if (IsInstanceValid(playerPoly))
        {
            playerPoly.Color = defaultColor;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        StateMachine.PhysicsUpdate(delta);
    }
}