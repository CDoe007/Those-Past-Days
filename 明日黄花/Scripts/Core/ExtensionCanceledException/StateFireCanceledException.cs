using Core.StateMachine;

namespace Core.ExtensionCanceledException;

public class StateFireCanceledException<TState, TTrigger> : OperationCanceledException where TState : notnull where TTrigger : notnull
{
    public StateMachine<TState, TTrigger> StateMachine { get; }
    public TTrigger Trigger;
    public StateFireCanceledException(StateMachine<TState, TTrigger> stateMachine, TTrigger transition)
    {
        StateMachine = stateMachine;
        Trigger = transition;
    }
}