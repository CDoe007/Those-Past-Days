[GlobalClass]
public partial class BulletHitCounterConfig : ModifierConfig<BulletHit>
{
	protected override BulletHit CreateModifier()
	{
		return new BulletHitCounter();
	}
}
