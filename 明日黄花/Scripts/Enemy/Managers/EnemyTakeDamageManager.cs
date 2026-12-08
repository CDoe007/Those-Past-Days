/// <summary>
/// 把「对敌人的伤害」翻译成受伤数值，并构造 <see cref="HurtInfoForEnemy"/>。
/// 类型必须成对：只接受 <see cref="DamageInfoForEnemy"/>，对玩家的伤害会被丢弃。
/// </summary>
[GlobalClass]
public partial class EnemyTakeDamageManager : TakeDamageManager
{
    protected override bool TryGetHurtAmount(IDamage damageInfo, out double amount)
    {
        if (damageInfo is DamageInfoForEnemy enemyDamageInfo)
        {
            amount = enemyDamageInfo.Amount;
            return true;
        }

        amount = 0;
        return false;
    }

    protected override IHurt CreateHurt(double amount) => new HurtInfoForEnemy(amount);
}
