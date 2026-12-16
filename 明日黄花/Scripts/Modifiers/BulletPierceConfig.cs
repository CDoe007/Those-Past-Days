[GlobalClass]
public partial class BulletPierceConfig : ModifierConfig<BulletHit>
{
	[Export] int pierceCount = 2;
	[Export] float damageDecayPerHit = 0.25f;

	protected override BulletHit CreateModifier()
	{
		return new BulletPierce(pierceCount, damageDecayPerHit);
	}
}
