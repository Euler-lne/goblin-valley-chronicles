using Godot;
using System;
using System.Collections.Generic;

public partial class BaseState : Node
{
    protected BaseStateMachine stateMachine;
    protected Node stateOwner;
    [Export] protected Enums.State state;
    public Enums.State GetState() { return state; }

    public virtual void Initialize(BaseStateMachine _stateMachine, Node _stateOwner)
    {
        stateMachine = _stateMachine;
        stateOwner = _stateOwner;
    }

    public virtual void OnStateEnter() { }
    public virtual void OnStateFrameUpdate(double delta) { }
    public virtual void OnStatePhysicsUpdate(double delta) { }
    public virtual void OnStateExit() { }

}
