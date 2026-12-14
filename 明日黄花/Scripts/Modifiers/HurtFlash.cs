/// <summary>
/// 受击闪红词条：受伤生效后用宿主本体做一次 Tween，不依赖宿主的具体类型。
/// 挂在敌人 / 玩家容器上都能用；连续受击时先杀掉上一条 Tween，避免叠色。
/// <see cref="AfterHurt"/> 只给 <see cref="HealthManager"/>，视觉宿主由词条自己把
/// <see cref="HealthManager.HealthOwner"/> 转成 <see cref="CanvasItem"/> 取得。
/// </summary>
public class HurtFlash(Color flashColor, float flashSeconds, float restoreSeconds) : AfterHurt
{
	Tween? tween;

	public override string DisplayName => "受击闪红";

	public override void OnAfterHurt(HealthManager healthManager, in HurtResult result)
	{
		// 被无敌窗口拒绝的受伤也会派发，这里只处理真正掉血的那一次。
		if (!result.IsHurtApplied || result.AppliedHurt <= 0)
			return;

		if (healthManager.HealthOwner is not CanvasItem canvas || !GodotObject.IsInstanceValid(canvas))
			return;

		tween?.Kill();
		tween = canvas.CreateTween();
		tween.TweenProperty(canvas, "modulate", flashColor, Mathf.Max(0.0f, flashSeconds));
		tween.TweenProperty(canvas, "modulate", Colors.White, Mathf.Max(0.0f, restoreSeconds));
	}

	public override void ExitContainer(ModifierContainer _)
	{
		tween?.Kill();
		tween = null;
	}
}
