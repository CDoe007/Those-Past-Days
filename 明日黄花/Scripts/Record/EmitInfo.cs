/// <summary>
/// 一次子弹发射的上下文快照。发射器只关心"把哪种子弹、以什么弹速倍率放到哪里"，
/// 不再区分发射源是玩家攻击还是子弹分裂。
/// </summary>
public abstract record EmitInfo(Node Parent)
{
    /// <summary>子弹在世界坐标中的出生位置。</summary>
    public abstract Vector2 Position { get; }

    /// <summary>子弹的发射方向（单位向量）。</summary>
    public abstract Vector2 Direction { get; }

    /// <summary>发射前的基准弹速；弹种基准倍率由 <see cref="BulletEmitInfo.SpeedScale"/> 承担。</summary>
    public abstract float Speed { get; }

    /// <summary>子弹入树前需要继承的词条容器（例如玩家容器）。</summary>
    public abstract IModifierContainer[] InheritedContainers { get; }

    /// <summary>本次发射需要生成的子弹数量；形状（方向、位置等）由 <see cref="Emit"/> 决定。</summary>
    public virtual int BulletCount => 1;
}
