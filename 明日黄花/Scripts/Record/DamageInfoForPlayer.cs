/// <summary>
/// 对玩家造成的伤害值。只实现 <see cref="IDamage"/>；
/// 结算方会把它翻译成 <see cref="HurtInfoForPlayer"/> 再交给血量管理器。
/// </summary>
public record struct DamageInfoForPlayer(double Amount) : IDamage;
