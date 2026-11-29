using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Godot;

namespace Core.StateMachine;

public partial class StateMachine<TState, TTrigger> where TState : notnull where TTrigger : notnull
{

    protected Stateless.StateMachine<TState, TTrigger> stateMachine { get; set; }

    public StateFactory Factory { get; protected set; }

    public StateMachine(TState defaultState)
    {
        stateMachine = new(defaultState);
        Factory = new(this);
    }

    public TState CurrentState => stateMachine.State;

    public void SetSubstateOf(TState state, TState substate)
    {
        stateMachine.Configure(state).SubstateOf(substate);
    }

    public void SetFactory(StateFactory factory)
    {
        Factory = factory;
    }

    public void SetOnEntryFrom(TState state, TTrigger trigger, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnEntryFrom(trigger, action);
    }

    public void SetOnEntry(TState state, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnEntry(action);
    }

    public void SetOnEntry(TState state, Action action)
    {
        stateMachine.Configure(state).OnEntry(action);
    }

    public void SetOnExit(TState state, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnExit(action);
    }

    public void SetOnExit(TState state, Action action)
    {
        stateMachine.Configure(state).OnExit(action);
    }

    public void SetOnActivate(TState state, Action action)
    {
        stateMachine.Configure(state).OnActivate(action);
    }

    public void SetOnDeactivate(TState state, Action action)
    {
        stateMachine.Configure(state).OnDeactivate(action);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitIf(trigger, targetState, condition);
        else
            config.Permit(trigger, targetState);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, Func<TState> targetStateFunc, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitDynamicIf(trigger, targetStateFunc, condition);
        else
            config.PermitDynamic(trigger, targetStateFunc);
    }

    public void SetPermitReentry(TState state, TTrigger trigger, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitReentryIf(trigger, condition);
        else
            config.PermitReentry(trigger);
    }

    public void SetInitialTransition(TState state, TState substate)
    {
        stateMachine.Configure(state).InitialTransition(substate);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, Action action)
    {
        stateMachine.Configure(state).InternalTransition(trigger, action);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).InternalTransition(trigger, action);
    }

    public void SetTransitioned(Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.OnTransitioned(action);
    }

    public void SetTransition(Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.OnTransitionCompleted(action);
    }

    public bool CanFire(TTrigger trigger)
    {
        return stateMachine.CanFire(trigger);
    }

    public bool TryFire(TTrigger trigger)
    {
        if (!CanFire(trigger))
            return false;
        Fire(trigger);
        return true;
    }

    public void Fire(TTrigger trigger)
    {
        stateMachine.Fire(trigger);
    }

    public bool IsInState(TState state)
    {
        return stateMachine.IsInState(state);
    }

    public void Activate()
    {
        stateMachine.Activate();
    }

    public void Deactivate()
    {
        stateMachine.Deactivate();
    }

    public void ToDotGraph()
    {
        string graph = Stateless.Graph.UmlDotGraph.Format(stateMachine.GetInfo());
        string path = "res://";
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        if (file != null)
            file.StoreString(graph);
    }

    public class StateFactory(StateMachine<TState, TTrigger> stateMachine) : IDictionary<TState, IState<TState, TTrigger>>
    {
        public Dictionary<TState, IState<TState, TTrigger>> StateDictionary { get; } = new();

        protected Stateless.StateMachine<TState, TTrigger> StateMachine => stateMachine.stateMachine;

        public ICollection<TState> Keys => StateDictionary.Keys;

        public ICollection<IState<TState, TTrigger>> Values => StateDictionary.Values;

        public int Count => StateDictionary.Count;

        public bool IsReadOnly => false;

        public IState<TState, TTrigger> this[TState key]
        {
            get => StateDictionary[key];
            set
            {
                if (ContainsKey(key))
                    StateDictionary[key] = value;
                else Add(key, value);
            }
        }


        public void Clear()
        {
            StateDictionary.Clear();
        }

        public void Add(TState key, IState<TState, TTrigger> value)
        {
            StateDictionary.Add(key, value);
            var config = StateMachine.Configure(key).OnEntry(() => this[key].Enter()).OnEntry(t => this[key].Enter(t.Source, t.Trigger, t.Destination)).OnExit(() => this[key].Exit()).OnExit(t => this[key].Exit(t.Source, t.Trigger, t.Destination));
        }

        public bool ContainsKey(TState key) => StateDictionary.ContainsKey(key);

        public bool Remove(TState key) => StateDictionary.Remove(key);

        public bool TryGetValue(TState key, [MaybeNullWhen(false)] out IState<TState, TTrigger> value) => StateDictionary.TryGetValue(key, out value);

        public void Add(KeyValuePair<TState, IState<TState, TTrigger>> item) => Add(item.Key, item.Value);

        public bool Contains(KeyValuePair<TState, IState<TState, TTrigger>> item) => StateDictionary.Contains(item);

        public void CopyTo(KeyValuePair<TState, IState<TState, TTrigger>>[] array, int arrayIndex) => ((IDictionary<TState, IState<TState, TTrigger>>)StateDictionary).CopyTo(array, arrayIndex);

        public bool Remove(KeyValuePair<TState, IState<TState, TTrigger>> item) => ((IDictionary<TState, IState<TState, TTrigger>>)StateDictionary).Remove(item);

        public IEnumerator<KeyValuePair<TState, IState<TState, TTrigger>>> GetEnumerator() => StateDictionary.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
