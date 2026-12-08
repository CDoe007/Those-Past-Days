[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<IBulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	[Export] float speed;
	protected override IBulletEmitInfo CreateModifier()
	{
		return new NormalBulletEmitInfo(ModifierSequenceManager.GetSequence(), bulletPrefab!, speed);
	}
}