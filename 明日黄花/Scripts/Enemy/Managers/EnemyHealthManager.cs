/// <summary>
/// 敌人血量结算：只接受 <see cref="HurtInfoForEnemy"/>，
/// 玩家与敌人共用 <see cref="IHurt"/> 抽象，但具体类型必须与受体匹配。
/// </summary>
[GlobalClass]
public partial class EnemyHealthManager : HealthManager
{
    Tween? hitFlashTween;

    public override HurtResult Hurt(IHurt hurtInfo)
    {
        if (hurtInfo is not HurtInfoForEnemy enemyHurtInfo)
            return new HurtResult(false, hurtInfo, 0, 0);

        var previousHealth = HP.CurrentHP;
        // HurtInfoForEnemy 已把负数夹到 0；HP 的 setter 负责把结果夹在 [0, MaxHP]。
        HP.CurrentHP = previousHealth - enemyHurtInfo.HurtAmount;
        var result = new HurtResult(true, hurtInfo, previousHealth, HP.CurrentHP);

        var targetName = HealthOwner.Name;
        GD.Print($"{targetName} took {result.AppliedHurt} damage, HP: {HP.CurrentHP}/{HP.MaxHP}");

        if (result.AppliedHurt > 0)
        {
            hitFlashTween?.Kill();
            hitFlashTween = HealthOwner.CreateTween();
            hitFlashTween.TweenProperty(HealthOwner, "modulate", new Color(1.0f, 0.45f, 0.45f), 0.04f);
            hitFlashTween.TweenProperty(HealthOwner, "modulate", Colors.White, 0.10f);
        }

        if (result.IsFatal)
            Die();

        return result;
    }

    protected override void Die()
    {
        if (HealthOwner is EnemyBase enemy)
            enemy.Die();
        else
            HealthOwner?.QueueFree();
    }
}
