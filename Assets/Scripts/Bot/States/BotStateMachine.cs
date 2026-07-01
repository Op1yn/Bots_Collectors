using System;
using System.Collections.Generic;

public class BotStateMachine
{
    public BotState CurrentState { get; private set; }
    private Dictionary<Type, BotState> _states = new Dictionary<Type, BotState>();

    public void AddState(BotState enemyState)
    {
        _states.Add(enemyState.GetType(), enemyState);
    }

    public void ChangeState<T>() where T : BotState
    {
        var type = typeof(T);

        if (CurrentState != null && CurrentState.GetType() == type)
            return;

        if (_states.TryGetValue(type, out var newState))
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }
    }

    public void Update()
    {
        CurrentState?.Update();
    }
}