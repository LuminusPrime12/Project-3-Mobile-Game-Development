using UnityEngine;

// abstract: you never use State directly, only inherit from it
public abstract class State
{
    // how long we've been in this state, handy for timers
    public float StateDuration { get; private set; } = 0;

    // runs once when the state starts
    public virtual void Enter()
    {
        StateDuration = 0;
    }

    // runs once when the state ends
    public virtual void Exit()
    {
    }

    // like FixedUpdate: for physics
    public virtual void FixedTick()
    {
    }

    // like Update: every frame
    public virtual void Tick()
    {
        StateDuration += Time.deltaTime;
    }
}