/// <summary>
/// 敌人血量结算：只接受 <see cref="HurtInfoForEnemy"/>，
/// 玩家与敌人共用 <see cref="IHurt"/> 抽象，但具体类型必须与受体匹配。
/// </summary>
[GlobalClass]
public partial class EnemyHealthManager : HealthManager
{
    protected override HurtResult ApplyHurt(IHurt hurtInfo)
    {
        if (hurtInfo is not HurtInfoForEnemy enemyHurtInfo)
            return new HurtResult(false, hurtInfo, 0, 0);

        var previousHealth = HP.CurrentHP;
        HP.CurrentHP -= enemyHurtInfo.HurtAmount;
        var result = new HurtResult(true, hurtInfo, previousHealth, HP.CurrentHP);

        var targetName = HealthOwner.Name;
        GD.Print($"{targetName} took {result.AppliedHurt} damage, HP: {HP.CurrentHP}/{HP.MaxHP}");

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
