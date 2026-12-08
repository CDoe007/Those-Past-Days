/// <summary>
/// 子弹的通用标识：词条只依赖该接口识别子弹并读取其运动状态，不必了解宿主的具体类型。
/// </summary>
public interface IBullet : IHitSender, IAttributeHolder
{
    /// <summary>子弹在世界坐标中的位置。</summary>
    Vector2 GlobalPosition { get; set; }

    /// <summary>子弹当前的速度（包含方向与速率）。</summary>
    Vector2 Velocity { get; set; }

    /// <summary>
    /// 是否已进入 <see cref="Despawn"/> 流程。宿主在派发 <see cref="IBulletDespawn"/> 前置位，
    /// 为 true 时后续 <see cref="Despawn"/> 调用会被忽略，保证销毁流程只执行一次。
    /// </summary>
    bool IsDespawning { get; }

    /// <summary>
    /// 统一的销毁入口：宿主先派发 <see cref="IBulletDespawn"/> 词条，再释放节点。
    /// </summary>
    void Despawn(DespawnReason reason);


}
