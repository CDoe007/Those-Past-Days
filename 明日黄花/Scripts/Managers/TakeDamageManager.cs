/// <summary>
/// 受伤结算基类：把受到的伤害翻译成受伤，再交给同级的 <see cref="HealthManager"/>。
/// </summary>
[GlobalClass]
public abstract partial class TakeDamageManager : Node, ITakeDamage
{
    HealthManager? healthManager;
    IModifierContainer? container;
    public HealthManager HealthManager => healthManager!;
    public IModifierContainer Container => container!;
    public virtual void Setup(HealthManager _healthManager, IModifierContainer? _container = null)
    {
        healthManager = _healthManager;
        container = _container;
    }

    public abstract DamageResult TakeDamage(IDamage damageInfo);

}
