using Pathfinding;
using UnityEngine;

public class CompanionStateMachine : StateMachine
{
    public static CompanionStateMachine Instance;

    public Transform target;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //_AIDestinationSetter = GetComponent<AIDestinationSetter>();

       
    }

    private void Start()
    {
        SwitchState(new FollowPlayerState(this));
    }

}
