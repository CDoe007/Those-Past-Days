/// <summary>
/// 玩家血量结算：只接受 <see cref="HurtInfoForPlayer"/>。
/// 无敌窗口不在这里维护，交给 <see cref="IHurtCalculate"/> 词条（<c>Invincible</c>）。
/// </summary>
[GlobalClass]
public partial class PlayerHealthManager : HealthManager
{
    Tween? hitFlashTween;

    protected override HurtResult ApplyHurt(IHurt hurtInfo)
    {
        if (hurtInfo is not HurtInfoForPlayer playerHurtInfo)
            return new HurtResult(false, hurtInfo, 0, 0);

        var previousHealth = HP.CurrentHP;
        HP.CurrentHP = previousHealth - playerHurtInfo.HurtAmount;
        var result = new HurtResult(true, hurtInfo, previousHealth, HP.CurrentHP);

        var targetName = HealthOwner.Name;
        GD.Print($"{targetName} took {result.AppliedHurt} damage, HP: {HP.CurrentHP}/{HP.MaxHP}");

        if (result.AppliedHurt > 0)
            Flash();

        if (result.IsFatal)
            Die();

        return result;
    }

    void Flash()
    {
        hitFlashTween?.Kill();
        hitFlashTween = HealthOwner.CreateTween();
        hitFlashTween.TweenProperty(HealthOwner, "modulate", new Color(1.0f, 0.45f, 0.45f), 0.04f);
        hitFlashTween.TweenProperty(HealthOwner, "modulate", Colors.White, 0.10f);
    }

    protected override void Die()
    {
        if (HealthOwner is Player player)
            player.Die();
        else
            HealthOwner.QueueFree();
    }
}
