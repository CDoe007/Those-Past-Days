using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<IBulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	[Export] float Speed;
	protected override IBulletEmitInfo CreateModifier()
	{
		return new NormalBulletEmitInfo(ModifierSequenceManager.GetSequence(), bulletPrefab!, Speed);
	}
}