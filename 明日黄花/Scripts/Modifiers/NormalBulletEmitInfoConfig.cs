using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<IBulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	[Export] float Speed;
	protected override IBulletEmitInfo ModifierInit()
	{
		return new NormalBulletEmitInfo(bulletPrefab!, Speed);
	}
}