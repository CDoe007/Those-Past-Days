/// <summary>
/// 战斗单位黑板上的一次性数值。
/// </summary>
/// <param name="Value">无敌开关：由临时的无敌修饰词条（<see cref="InvincibleBuff"/>）写入，受伤计算词条（<see cref="Invincible"/>）读取。</param>
public readonly record struct Invincibility(bool Value);

/// <summary>
/// 战斗单位黑板上的击退速度：BaseValue 恒为 0，由 <see cref="KnockbackAdd"/> 按次叠加。
/// 移动前读 <c>CurrentValue</c> 加进 <see cref="CharacterBody2D.Velocity"/>，移动后减回，保证自身运动速度不被污染。
/// </summary>
public readonly record struct KnockbackVelocity(Vector2 Value);
