[GlobalClass]
public partial class BulletLifetimeTimerConfig : ModifierConfig<BulletUpdate>
{
	protected override BulletUpdate CreateModifier()
	{
		return new BulletLifetimeTimer();
	}
}
