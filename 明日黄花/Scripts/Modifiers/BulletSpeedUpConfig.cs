using Core.AttributeSet;

[GlobalClass]
public partial class BulletSpeedUpConfig : ModifierConfig<ModifierCalculate<BulletSpeed>>
{
	[Export] float percent = 0.15f;

	protected override ModifierCalculate<BulletSpeed> CreateModifier()
	{
		return new BulletSpeedUp(percent);
	}
}
