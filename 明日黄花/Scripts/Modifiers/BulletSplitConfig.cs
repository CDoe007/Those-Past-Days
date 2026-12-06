using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class BulletSplitConfig : ModifierConfig<IBulletCollisionResponse>
{
	[Export] PackedScene? splitBulletPrefab;
	[Export] int count = 3;
	[Export] float spreadAngleDegrees = 60f;
	[Export] float speedScale = 1f;
	[Export] bool despawnOnSplit = true;

	protected override IBulletCollisionResponse CreateModifier()
	{
		return new BulletSplit(ModifierSequenceManager.GetSequence(), splitBulletPrefab, count, spreadAngleDegrees, speedScale, despawnOnSplit);
	}
}
