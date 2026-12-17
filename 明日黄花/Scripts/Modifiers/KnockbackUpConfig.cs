using Core.AttributeSet;

[GlobalClass]
public partial class KnockbackUpConfig : ModifierConfig<ModifierCalculate<Knockback>>
{
	[Export] float amount = 180f;

	public override ModifierCalculate<Knockback> CreateModifier()
	{
		return new KnockbackUp(amount);
	}
}
