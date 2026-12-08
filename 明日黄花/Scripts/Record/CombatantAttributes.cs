/// <summary>
/// 战斗单位黑板上的一次性数值：无敌开关。
/// 由临时的无敌修饰词条（<see cref="InvincibleBuff"/>）写入，受伤计算词条（<see cref="Invincible"/>）读取。
/// </summary>
public readonly record struct Invincibility(bool Value);
