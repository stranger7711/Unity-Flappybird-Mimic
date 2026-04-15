using UnityEngine;

public class StateMachine 
{
    public EntityState currentState { get; private set; }

    public void InitializeState(EntityState state)
    {
        currentState = state;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState()
    {
        if (currentState != null)
        {
            currentState.Update();
            currentState.PostUpdate();
        }
        Debug.Log("Current State: " + currentState.GetType().Name);
    }

}

