/// <summary>
/// 玩家血量结算：只接受 <see cref="HurtInfoForPlayer"/>，并维护唯一的无敌窗口。
/// </summary>
[GlobalClass]
public partial class PlayerHealthManager : HealthManager
{
    [Export] float invincibilitySeconds = 1.0f;

    Tween? hitFlashTween;
    double invincibleTimer;

    public bool IsInvincible => invincibleTimer > 0.0;

    public override void _Process(double delta)
    {
        if (invincibleTimer > 0.0)
            invincibleTimer = Mathf.Max(0.0, invincibleTimer - delta);
    }

    public override HurtResult Hurt(IHurt hurtInfo)
    {
        if (hurtInfo is not HurtInfoForPlayer playerHurtInfo)
            return new HurtResult(false, hurtInfo, 0, 0);

        if (IsInvincible)
            return new HurtResult(false, hurtInfo, 0, 0);

        var previousHealth = HP.CurrentHP;
        HP.CurrentHP = previousHealth - playerHurtInfo.HurtAmount;
        var result = new HurtResult(true, hurtInfo, previousHealth, HP.CurrentHP);

        var targetName = HealthOwner.Name;
        GD.Print($"{targetName} took {result.AppliedHurt} damage, HP: {HP.CurrentHP}/{HP.MaxHP}");

        if (result.AppliedHurt > 0)
            Flash();

        if (result.IsFatal)
        {
            Die();
            return result;
        }

        if (result.AppliedHurt > 0)
            invincibleTimer = Mathf.Max(0.0, invincibilitySeconds);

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
