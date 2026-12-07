/// <summary>
/// 词条侧的伤害载荷：命中词条用它改写伤害，宿主再把它转成具体的 <see cref="IDamage"/>
/// 交给受击方，避免词条直接依赖敌人 / 玩家的具体类型。
/// </summary>
public readonly record struct DamageInfo(
    float Amount,
    Vector2 Position,
    Vector2 Direction,
    IBullet? Source,
    int Depth = 0);
