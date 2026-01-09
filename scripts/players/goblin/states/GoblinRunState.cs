using Godot;
using System;

public partial class GoblinRunState : GoblinBaseState
{
    public override void OnStateEnter()
    {
        GetStateMachine().animationPlayer.Play("goblin_run");
    }
    public override void OnStateFrameUpdate(double delta)
    {
        if (GetGoblin().Velocity.Length() <= 0.000001)
        {
            GetStateMachine().ChangeToState(Enums.State.IDLE);
        }
        if (GetGoblin().IsAttack())
        {
            GetStateMachine().ChangeToState(Enums.State.ATTACK);
        }
    }

    public override void OnStatePhysicsUpdate(double delta)
    {
        GetGoblin().Move(delta);
    }

    public override void OnStateExit()
    {
    }
}