[GlobalClass]
public partial class BulletLifetimeCompareConfig : ModifierConfig<BulletUpdate>
{
	[Export] float lifetimeSeconds = 5f;

	protected override BulletUpdate CreateModifier()
	{
		return new BulletLifetimeCompare(lifetimeSeconds);
	}
}
