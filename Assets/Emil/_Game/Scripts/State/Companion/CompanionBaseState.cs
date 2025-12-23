using UnityEngine;

public abstract class CompanionBaseState : State
{
    protected readonly CompanionStateMachine stateMachine;

    public CompanionBaseState(CompanionStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }
}
