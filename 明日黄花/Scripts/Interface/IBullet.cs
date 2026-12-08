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
    /// 统一的销毁入口：宿主先派发 <see cref="IBulletDespawn"/> 词条，再释放节点。
    /// </summary>
    void Despawn(DespawnReason reason);


}
