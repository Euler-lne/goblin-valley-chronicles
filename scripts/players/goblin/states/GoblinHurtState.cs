using Godot;
using System;

public partial class GoblinHurtState : GoblinBaseState
{
    public override void OnStateEnter()
    {
        GetStateMachine().animationPlayer.Play("goblin_hurt");
    }
    public override void OnStateFrameUpdate(double delta)
    {
    }

    public override void OnStatePhysicsUpdate(double delta)
    {
    }

    public override void OnStateExit()
    {
    }

    public void HurtStateOver()
    {
        GetStateMachine().ChangeToState(Enums.State.IDLE);
    }
}