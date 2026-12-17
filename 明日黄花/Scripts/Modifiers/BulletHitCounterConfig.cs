[GlobalClass]
public partial class BulletHitCounterConfig : ModifierConfig<BulletHit>
{
	public override BulletHit CreateModifier()
	{
		return new BulletHitCounter();
	}
}
