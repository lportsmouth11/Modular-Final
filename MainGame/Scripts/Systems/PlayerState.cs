using Godot;
using System;

public partial class PlayerState : Node
{
    protected Player Player;
    protected PlayerStateMachine StateMachine;

    public virtual void Setup(Player player, PlayerStateMachine stateMachine)
    {
        Player = player;
        StateMachine = stateMachine;
    }

    public virtual void Enter()
    {
        
    }

    public virtual void Exit()
    {
        
    }

    public virtual void PhysicsUpdate(double delta)
    {
        
    }
}
