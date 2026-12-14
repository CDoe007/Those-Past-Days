/// <summary>
/// 无敌判定词条：读取宿主的 <see cref="Invincibility"/> 黑板开关，开着就取消本次受伤。
/// 只负责判定；窗口由 <see cref="InvincibleOnHurt"/> 挂载 <see cref="InvincibleBuff"/> 维护。
/// 走 <see cref="HurtCalculate"/> 管道（由 <see cref="HealthManager.Hurt"/> 执行）：返回 null 取消。
/// </summary>
public class Invincible : HurtCalculate
{
    public override string DisplayName => "无敌判定";

    public override IHurt? CalculateHurt(HealthManager healthManager, IHurt hurtInfo)
    {
        if (healthManager.HealthOwner is not IAttributeHolder holder || !holder.Attributes.TryGetValue<Invincibility>(out var invincibility))
            return hurtInfo;

        return invincibility.CurrentValue.Value ? null : hurtInfo;
    }
}
