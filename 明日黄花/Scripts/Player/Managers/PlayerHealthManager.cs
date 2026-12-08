/// <summary>
/// 玩家血量结算：只接受 <see cref="HurtInfoForPlayer"/>，
/// 玩家与敌人共用 <see cref="IHurt"/> 抽象，但具体类型必须与受体匹配。
/// 无敌与受击闪红都不在这里维护，交给词条（<c>Invincible</c> / <c>HurtFlash</c>）。
/// </summary>
[GlobalClass]
public partial class PlayerHealthManager : HealthManager
{
    protected override HurtResult ApplyHurt(IHurt hurtInfo)
    {
        if (hurtInfo is not HurtInfoForPlayer playerHurtInfo)
            return new HurtResult(false, hurtInfo, 0, 0);

        var previousHealth = HP.CurrentHP;
        HP.CurrentHP -= playerHurtInfo.HurtAmount;
        var result = new HurtResult(true, hurtInfo, previousHealth, HP.CurrentHP);

        var targetName = HealthOwner.Name;
        GD.Print($"{targetName} took {result.AppliedHurt} damage, HP: {HP.CurrentHP}/{HP.MaxHP}");

        if (result.IsFatal)
            Die();

        return result;
    }

    protected override void Die()
    {
        if (HealthOwner is Player player)
            player.Die();
        else
            HealthOwner?.QueueFree();
    }
}
