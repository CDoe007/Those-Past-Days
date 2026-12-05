using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class BulletLifetimeConfig : ModifierConfig<IBulletInit>
{
	[Export] float lifetimeSeconds = 5f;

	protected override IBulletInit ModifierInit()
	{
		return new BulletLifetime(lifetimeSeconds);
	}
}
