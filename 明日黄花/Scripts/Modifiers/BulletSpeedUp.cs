using Core.AttributeSet;

/// <summary>
/// 弹速修饰词条：按比例修改玩家的发射弹速；正数为加速，负数为减速。
/// </summary>
public class BulletSpeedUp(float percent) : ModifierCalculate<BulletSpeed>
{
	public override string DisplayName => "弹速修饰";

	public override string Description => $"发射弹速变为原来的 {(1f + percent) * 100f:0.#}%。";

	public override BulletSpeed OnCalculate(BulletSpeed value)
	{
		return new BulletSpeed(value.Value * (1f + percent));
	}
}
