using System;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
     private State _currentState;

    public void SwitchState(State newState)
    {
        if(_currentState != null)
        {
            if (_currentState.GetType() != newState.GetType())
            {
                _currentState?.Exit();
                _currentState = newState;
                _currentState?.Enter();
            }
        }
        else
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }
        
    }

    private void Update()
    {
        _currentState?.Tick(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        _currentState?.FixedTick(Time.fixedDeltaTime);
    }
}