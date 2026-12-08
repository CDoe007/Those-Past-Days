[GlobalClass]
public partial class BulletLifetimeCompareConfig : ModifierConfig<IBulletUpdate>
{
	[Export] float lifetimeSeconds = 5f;

	protected override IBulletUpdate CreateModifier()
	{
		return new BulletLifetimeCompare(ModifierSequenceManager.GetSequence(), lifetimeSeconds);
	}
}
