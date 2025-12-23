using UnityEngine;

public abstract class PlayerToolsBaseState : State
{
    protected readonly PlayerToolsStateMachine stateMachine;

    public PlayerToolsBaseState(PlayerToolsStateMachine stateMachine)
    {
        this.stateMachine = stateMachine; 
    }
}
