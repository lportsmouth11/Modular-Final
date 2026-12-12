using Godot;
using System;

public partial class PlayerStateMachine : Node
{
    public IdleState Idle {get; private set;}
    public MovingState Moving {get; private set;}
    public DeadState Dead {get; private set;}

    private PlayerState CurrentState;

    public bool IsDead => CurrentState is DeadState;

    public void Initialize(Player player)
    {
        Idle = GetNode<IdleState>("IdleState");
        Moving = GetNode<MovingState>("MovingState");
        Dead = GetNode<DeadState>("DeadState");

        Idle.Setup(player, this);
        Moving.Setup(player, this);
        Dead.Setup(player, this);

        ChangeState(Idle);
    }

    public void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState)
        {
            return;
        }

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void PhysicsUpdate(double delta)
    {
        CurrentState?.PhysicsUpdate(delta);
    }
}
