/// <summary>
/// 受伤结算基类：把受到的伤害翻译成受伤数值，在扣血前派发词条钩子，最后构造 <see cref="IHurt"/> 交给同级的 <see cref="HealthManager"/> 结算。
/// 「翻译 → 受伤前 → 结算 → 受伤后」统一在这里收口：子弹、接触、未来的 DoT / 爆裂只要走 <see cref="ITakeDamage"/> 都会经过钩子。
/// </summary>
[GlobalClass]
public abstract partial class TakeDamageManager : Node, ITakeDamage
{
    HealthManager? healthManager;
    IModifierContainer? container;

    public HealthManager HealthManager => healthManager!;

    public IModifierContainer Container => container!;

    public virtual void Setup(HealthManager _healthManager, IModifierContainer _container)
    {
        healthManager = _healthManager;
        container = _container;
    }

    /// <summary>
    /// 受伤统一入口：先跑伤害计算管道（<see cref="IDamageCalculate"/>），再校验伤害与受伤类型是否成对，
    /// 构造 <see cref="IHurt"/> 交给 <see cref="HealthManager.Hurt"/>（内部派发 <see cref="IBeforeHurt"/>、
    /// 跑 <see cref="IHurtCalculate"/> 管道并结算），最后派发 <see cref="IAfterHurt"/>。
    /// 任一管道返回 null 表示取消：不扣血、不派发受伤后、不结算击退。
    /// </summary>
    public DamageResult TakeDamage(IDamage damageInfo)
    {
        // 伤害管道（仿照 IHurtCalculate）：先于类型翻译与受伤链。
        if (container is not null)
        {
            IDamage? current = damageInfo;
            foreach (var calculate in container.GetModifiers<IDamageCalculate>())
            {
                current = calculate.CalculateDamage(HealthManager, current);
                if (current is null)
                    return new DamageResult(false, damageInfo, null);
            }

            damageInfo = current;
        }

        if (!TryGetHurtAmount(damageInfo, out var amount))
            return new DamageResult(false, damageInfo, null);

        // IHurt 载荷在这里创建；受伤前钩子、计算管道与结算都在 HealthManager.Hurt 内。
        var hurtResult = HealthManager.Hurt(CreateHurt(amount));
        if (hurtResult is not { } result)
            return new DamageResult(false, damageInfo, null);

        // 被 IHurtCalculate 取消时不会走到这里；结算被拒绝（类型不匹配）时仍会派发。
        if (container is not null)
        {
            foreach (var modifier in container.GetModifiers<IAfterHurt>())
                modifier.OnAfterHurt(HealthManager, in result);
        }

        return new DamageResult(result.IsHurtApplied, damageInfo, result);
    }

    /// <summary>把具体伤害翻译成受伤数值；类型不成对（对敌 / 对玩家用错）时返回 false。</summary>
    protected abstract bool TryGetHurtAmount(IDamage damageInfo, out double amount);

    /// <summary>按最终受伤数值构造与受体匹配的受伤载荷，构造器负责把负数夹到 0。</summary>
    protected abstract IHurt CreateHurt(double amount);
}
