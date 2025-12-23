using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;

public class UsingCompanionState : PlayerToolsBaseState
{
    private Vector3 _targetPos;
    private FollowerEntity _followerEntity;

    public UsingCompanionState(PlayerToolsStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        _targetPos = Vector3.zero;
        _followerEntity = CompanionStateMachine.Instance.gameObject.GetComponent<FollowerEntity>(); 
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
            stateMachine.targetHover.SetActive(true);
        }

        if (Input.GetMouseButton(0))
        {
            _targetPos = stateMachine.SetRaycastForGround(10f);

            if (stateMachine.targetHover != null && _targetPos != Vector3.zero)
            {
                Debug.Log("Test Hold Mouse");
                stateMachine.targetHover.transform.position = _targetPos;
                stateMachine.targetHover.SetActive(true);
                
            }
            else
            {
                stateMachine.targetHover.SetActive(false);
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            stateMachine.targetHover.SetActive(false);
            if(_targetPos != Vector3.zero)
            {
                SetTarget(_targetPos, 0.01f);
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            SetTarget(stateMachine.transform.position, 2f);
        }
    }


    private void SetTarget(Vector3 target, float stopDistance)
    {
        stateMachine.companionTarget.position = target;
        _followerEntity.stopDistance = stopDistance;
    }
}
