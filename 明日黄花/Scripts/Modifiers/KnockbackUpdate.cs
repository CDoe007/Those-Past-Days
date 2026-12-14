using Core.AttributeSet;

/// <summary>
/// 击退逐帧词条：采样击退速度写入自己挂上的 <see cref="KnockbackAdd"/>，
/// 击退窗口结束后把自己从宿主的 <see cref="CombatUpdate"/> 桶移除。
/// </summary>
public class KnockbackUpdate(Func<double, Vector2> getSpeed, Func<double, bool> isActive) : CombatUpdate
{
    KnockbackAdd? knockbackAdd = null;
    public double ElapsedSeconds { get; private set; } = 0;

    ModifierContainer? modifierContainer = null;
    public override void OnUpdate(ICombatant self, double delta)
    {
        if (!isActive(ElapsedSeconds))
        {
            modifierContainer?.RemoveModifier<CombatUpdate>(this);
            return;
        }
        knockbackAdd?.AddSpeed = getSpeed(ElapsedSeconds);
        ElapsedSeconds += delta;
    }

    public override void EnterContainer(ModifierContainer _modifierContainer)
    {
        modifierContainer = _modifierContainer;
        ElapsedSeconds = 0;
        knockbackAdd = new KnockbackAdd();
        modifierContainer.AddModifier<ModifierCalculate<KnockbackVelocity>>(knockbackAdd);
    }

    public override void ExitContainer(ModifierContainer _modifierContainer)
    {
        modifierContainer = null;
        ElapsedSeconds = 0;
        if (knockbackAdd is null)
            return;

        _modifierContainer.RemoveModifier<ModifierCalculate<KnockbackVelocity>>(knockbackAdd);
        knockbackAdd = null;
    }
}
