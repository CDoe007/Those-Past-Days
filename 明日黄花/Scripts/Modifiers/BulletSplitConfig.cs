[GlobalClass]
public partial class BulletSplitConfig : ModifierConfig<BulletCollisionResponse>
{
	[Export] PackedScene? splitBulletPrefab;
	[Export] int count = 3;
	[Export] float spreadAngleDegrees = 60f;
	[Export] float speedScale = 1f;

	protected override BulletCollisionResponse CreateModifier()
	{
		return new BulletSplit(splitBulletPrefab, count, speedScale, new NormalEmit(spreadAngleDegrees));
	}
}
