using Core.AttributeSet;

[GlobalClass]
public partial class DamageUpConfig : ModifierConfig<ModifierCalculate<Damage>>
{
	[Export] float percent = 0.25f;

	protected override ModifierCalculate<Damage> CreateModifier()
	{
		return new DamageUp(percent);
	}
}
