/// <summary>
/// 把「对敌人的伤害」翻译成「敌人受到的伤害」。
/// 必须生成 <see cref="HurtInfoForEnemy"/>：<see cref="EnemyHealthManager"/> 只结算这一种类型。
/// </summary>
[GlobalClass]
public partial class EnemyTakeDamageManager : TakeDamageManager
{
    public override DamageResult TakeDamage(IDamage damageInfo)
    {
        if (damageInfo is not DamageInfoForEnemy enemyDamageInfo || HealthManager is null)
            return new DamageResult(false, damageInfo, null);

        IHurt hurtInfo = new HurtInfoForEnemy(enemyDamageInfo.Amount);
        var hurtResult = HealthManager.Hurt(hurtInfo);
        return new DamageResult(hurtResult.IsHurtApplied, damageInfo, hurtResult);
    }
}
