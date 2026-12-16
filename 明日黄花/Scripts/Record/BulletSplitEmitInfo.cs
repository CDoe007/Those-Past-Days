/// <summary>
/// 子弹分裂时的发射上下文：位置、基准方向与基准弹速来自原子弹的飞行状态，
/// <see cref="BulletCount"/> 表示需要 Emit 生成的子弹数量，具体形状由 Emit 决定。
/// 容器只继承原子弹的外部容器，不继承原子弹自身的词条。
/// </summary>
public sealed record BulletSplitEmitInfo : EmitInfo
{
	public BulletSplitEmitInfo(
		Node parent,
		Vector2 position,
		Vector2 direction,
		float speed,
		IModifierContainer[] inheritedContainers,
		int bulletCount = 1) : base(parent)
	{
		Position = position;
		Direction = direction;
		Speed = speed;
		InheritedContainers = inheritedContainers;
		BulletCount = bulletCount;
	}

	public override Vector2 Position { get; }

	public override Vector2 Direction { get; }

	public override float Speed { get; }

	public override IModifierContainer[] InheritedContainers { get; }

	public override int BulletCount { get; }
}
