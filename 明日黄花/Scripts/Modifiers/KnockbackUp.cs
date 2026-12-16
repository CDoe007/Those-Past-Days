using Core.AttributeSet;

/// <summary>
/// 击退修饰词条：在子弹的基础击退值上追加数值，可挂在玩家或子弹容器。
/// </summary>
public class KnockbackUp(float amount) : ModifierCalculate<Knockback>
{
	public override string DisplayName => "击退强化";

	public override string Description => $"命中时追加 {amount:0.#} 点击退值。";

	public override Knockback OnCalculate(Knockback value)
	{
		return new Knockback(value.Value + amount);
	}
}
