using Core.AttributeSet;

/// <summary>
/// 伤害修饰词条：按比例放大经过伤害属性的数值，可挂在玩家或子弹容器。
/// </summary>
public class DamageUp(float percent) : ModifierCalculate<Damage>
{
	public override string DisplayName => "伤害修饰";

	public override string Description => $"造成的伤害变为原来的 {(1f + percent) * 100f:0.#}%。";

	public override Damage OnCalculate(Damage value)
	{
		return new Damage(value.Value * (1f + percent));
	}
}
