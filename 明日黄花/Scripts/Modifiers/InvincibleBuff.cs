using Core.AttributeSet;

/// <summary>
/// 临时无敌修饰词条：恒为真的 <see cref="ModifierCalculate{T}"/>。
/// 挂在 <see cref="Invincibility"/> 属性的计算链上时，<c>CurrentValue</c> 恒为 true；
/// 由 <see cref="InvincibleOnHurt"/> 受伤后动态挂载、定时移除，移除后属性回落到基础值 false。
/// </summary>
public class InvincibleBuff : ModifierCalculate<Invincibility>
{
    public override string DisplayName => "临时无敌";

    public override Invincibility OnCalculate(Invincibility value) => new(true);
}
