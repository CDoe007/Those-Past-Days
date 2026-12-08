/// <summary>
/// 战斗单位（敌人 / 玩家）的通用标识：词条只依赖该接口识别宿主，不假定 <see cref="EnemyBase"/> / <see cref="Player"/> 的具体类型。
/// 与 <see cref="IBullet"/> 对称：宿主侧把逐帧、受伤前后、死亡等时机通过它交给词条。
/// 只暴露词条需要的战斗状态与黑板，不暴露节点本身；需要节点或视觉的词条自行转换宿主类型。
/// </summary>
public interface ICombatant : IHitReceiver, IModifierContainerNode, IAttributeHolder
{
    /// <summary>角色自身的运动速度（不含击退），逐帧词条可读改；最终移动时宿主再与击退速度相加。</summary>
    Vector2 Speed { get; set; }

    /// <summary>角色是否已死亡（已结算死亡、即将释放）。</summary>
    bool IsDead { get; }
}
