[GlobalClass]
public partial class BulletLifetimeCompareConfig : ModifierConfig<BulletUpdate>
{
	[Export] float lifetimeSeconds = 5f;

	public override BulletUpdate CreateModifier()
	{
		return new BulletLifetimeCompare(lifetimeSeconds);
	}
}
