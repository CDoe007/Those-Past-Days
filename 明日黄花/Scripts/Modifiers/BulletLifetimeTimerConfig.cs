[GlobalClass]
public partial class BulletLifetimeTimerConfig : ModifierConfig<IBulletUpdate>
{
	protected override IBulletUpdate CreateModifier()
	{
		return new BulletLifetimeTimer(ModifierSequenceManager.GetSequence());
	}
}
