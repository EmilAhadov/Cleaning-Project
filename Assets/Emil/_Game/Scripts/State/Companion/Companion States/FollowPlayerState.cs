using Pathfinding;
using UnityEngine;

public class FollowPlayerState : CompanionBaseState
{

    private AIDestinationSetter _AIDestinationSetter;
    public FollowPlayerState(CompanionStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("State Works");

        stateMachine.target.position = PlayerToolsStateMachine.Instance.transform.position;
    }

    public override void Exit()
    {

    }

    public override void FixedTick(float fixedDeltaTime)
    {

    }

    public override void Tick(float deltaTime)
    {
        if(Input.GetKeyUp(KeyCode.M))
        {
            
        }
    }
}
