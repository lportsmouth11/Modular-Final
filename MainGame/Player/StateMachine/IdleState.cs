using Godot;
using System;

public partial class IdleState : PlayerState
{
    public override void Enter()
    {
        Player.ApplyMovement(0);
    }

    public override void PhysicsUpdate(double delta)
    {
        if (Player.MovementDirection != 0)
        {
            StateMachine.ChangeState(StateMachine.Moving);
        }

        Player.ApplyMovement(0);
    }

}
