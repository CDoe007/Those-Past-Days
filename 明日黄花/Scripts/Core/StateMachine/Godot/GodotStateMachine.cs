#if GODOT4

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Godot;

namespace Core.StateMachine.Godot;

public abstract partial class GodotStateMachine<TState, TTrigger> : Node where TState : notnull where TTrigger : notnull
{

    public enum UpdateMode
    {
        Idle,
        Physics,
        Manual,
    }

    /// <summary>
    /// 驱动方式。默认 <see cref="UpdateMode.Manual"/>：由拥有者调用 <see cref="Update(double)"/>。
    /// 若改成 Idle/Physics，就必须停止手动 Tick，否则状态每帧会更新两次。
    /// </summary>
    [Export] protected UpdateMode updateMode = UpdateMode.Manual;

    protected StateMachine<TState, TTrigger> stateMachine;

    public GodotStateFactory Factory { get; private set; }

    protected abstract TState defaultState { get; }

    public override void _Process(double delta)
    {
        if (updateMode == UpdateMode.Idle)
            Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (updateMode == UpdateMode.Physics)
            Update(delta);
    }

    public GodotStateMachine()
    {
        stateMachine = new(defaultState);
        Factory = new(this);
    }

    double delta;

    /// <summary>推进一帧（内部调用 Stateless 的 Activate，当前状态的 OnActivate 会执行 TickState）。</summary>
    public void Update(double delta)
    {
        this.delta = delta;
        stateMachine.Activate();
    }

    public TState CurrentState => stateMachine.CurrentState;

    public void SetSubstateOf(TState state, TState substate)
    {
        stateMachine.SetSubstateOf(state, substate);
    }

    public void SetOnEntryFrom(TState state, TTrigger trigger, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnEntryFrom(state, trigger, action);
    }

    public void SetOnEntry(TState state, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnEntry(state, action);
    }

    public void SetOnEntry(TState state, System.Action action)
    {
        stateMachine.SetOnEntry(state, action);
    }

    public void SetOnExit(TState state, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnExit(state, action);
    }

    public void SetOnExit(TState state, System.Action action)
    {
        stateMachine.SetOnExit(state, action);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState)
    {
        stateMachine.SetPermit(state, trigger, targetState);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState, System.Func<bool> condition)
    {
        stateMachine.SetPermit(state, trigger, targetState, condition);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, System.Func<TState> targetStateFunc)
    {
        stateMachine.SetPermitDynamic(state, trigger, targetStateFunc);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, System.Func<TState> targetStateFunc, System.Func<bool> condition)
    {
        stateMachine.SetPermitDynamic(state, trigger, targetStateFunc, condition);
    }

    public void SetPermitReentry(TState state, TTrigger trigger)
    {
        stateMachine.SetPermitReentry(state, trigger);
    }

    public void SetPermitReentry(TState state, TTrigger trigger, System.Func<bool> condition)
    {
        stateMachine.SetPermitReentry(state, trigger, condition);
    }

    public void SetInitialTransition(TState state, TState substate)
    {
        stateMachine.SetInitialTransition(state, substate);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, System.Action action)
    {
        stateMachine.SetInternalTransition(state, trigger, action);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetInternalTransition(state, trigger, action);
    }

    public void SetTransitioned(System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetTransitioned(action);
    }

    public void SetTransition(System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetTransition(action);
    }

    public bool CanFire(TTrigger trigger)
    {
        return stateMachine.CanFire(trigger);
    }

    public bool TryFire(TTrigger trigger)
    {
        return stateMachine.TryFire(trigger);
    }

    public void Fire(TTrigger trigger)
    {
        stateMachine.Fire(trigger);
    }

    public bool IsInState(TState state)
    {
        return stateMachine.IsInState(state);
    }


    public class GodotStateFactory(GodotStateMachine<TState, TTrigger> stateMachine) : IDictionary<TState, IGodotState<TState, TTrigger>>
    {
        GodotStateMachine<TState, TTrigger> StateMachine = stateMachine;

        StateMachine<TState, TTrigger>.StateFactory Factory = stateMachine.stateMachine.Factory;

        public ICollection<TState> Keys => Factory.Keys;

        public ICollection<IGodotState<TState, TTrigger>> Values
        {
            get
            {
                var values = new List<IGodotState<TState, TTrigger>>(Factory.Count);
                foreach (var value in Factory.Values)
                    values.Add((IGodotState<TState, TTrigger>)value);
                return values;
            }
        }

        public int Count => Factory.Count;

        public bool IsReadOnly => false;

        public IGodotState<TState, TTrigger> this[TState key]
        {
            get => (IGodotState<TState, TTrigger>)Factory[key];
            set
            {
                if (ContainsKey(key))
                    Factory[key] = value;
                else Add(key, value);
            }
        }


        public void Clear()
        {
            Factory.Clear();
        }

        public void Add(TState key, IGodotState<TState, TTrigger> value)
        {
            Factory.Add(key, value);
            StateMachine.stateMachine.SetOnActivate(key, () => ((IGodotState<TState, TTrigger>)Factory[key]).Update(StateMachine.delta));
        }

        public bool ContainsKey(TState key) => Factory.ContainsKey(key);

        public bool Remove(TState key) => Factory.Remove(key);

        public bool TryGetValue(TState key, [MaybeNullWhen(false)] out IGodotState<TState, TTrigger> value)
        {
            if (Factory.TryGetValue(key, out var state))
            {
                value = (IGodotState<TState, TTrigger>)state;
                return true;
            }

            value = null;
            return false;
        }

        public void Add(KeyValuePair<TState, IGodotState<TState, TTrigger>> item) => Add(item.Key, item.Value);

        public bool Contains(KeyValuePair<TState, IGodotState<TState, TTrigger>> item) => Factory.Contains(new KeyValuePair<TState, IState<TState, TTrigger>>(item.Key, item.Value));

        public void CopyTo(KeyValuePair<TState, IGodotState<TState, TTrigger>>[] array, int arrayIndex)
        {
            foreach (var pair in Factory)
                array[arrayIndex++] = new(pair.Key, (IGodotState<TState, TTrigger>)pair.Value);
        }

        public bool Remove(KeyValuePair<TState, IGodotState<TState, TTrigger>> item) => Remove(item.Key);

        public IEnumerator<KeyValuePair<TState, IGodotState<TState, TTrigger>>> GetEnumerator()
        {
            foreach (var pair in Factory)
                yield return new(pair.Key, (IGodotState<TState, TTrigger>)pair.Value);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
#endif