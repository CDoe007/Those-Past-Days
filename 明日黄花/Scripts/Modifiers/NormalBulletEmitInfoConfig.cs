using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<IBulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	protected override IBulletEmitInfo ModifierInit()
	{
		return new NormalBulletEmitInfo(bulletPrefab!);
	}
}