using System.Runtime.Serialization;
using UnityEngine;

public class UsingMopState : PlayerToolsBaseState
{

    public UsingMopState(PlayerToolsStateMachine playerToolsStateMachine) : base(playerToolsStateMachine)
    {
    }

    public override void Enter()
    {

    }

    public override void Exit()
    {

    }

    public override void FixedTick(float fixedDeltaTime)
    {

    }

    public override void Tick(float deltaTime)
    {
        if (Input.GetMouseButtonDown(0))
        {

            GameObject cleanableDirt = stateMachine.SetRaycast(10f, stateMachine.cleanableLayer);

            if (cleanableDirt != null)
            {
                ICleanable cleanable = cleanableDirt.GetComponent<ICleanable>();

                if (cleanable != null)
                {
                    cleanable.Clean();
                }
            }
        }

    }
}
