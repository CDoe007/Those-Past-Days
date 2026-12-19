[GlobalClass]
public partial class BulletHomingConfig : ModifierConfig<BulletUpdate>
{
	/// <summary>最大转向速度，单位为度/秒。</summary>
	[Export] float turnRate = 240f;

	/// <summary>索敌半径；超出后立即放弃当前目标。</summary>
	[Export] float lockRadius = 320f;

	public override BulletUpdate CreateModifier()
	{
		return new BulletHoming(turnRate, lockRadius);
	}
}
