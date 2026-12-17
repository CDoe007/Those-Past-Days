/// <summary>
/// 子弹命中物体后分裂成多枚子弹。
/// 分裂本身只负责命中判定并传入子弹数量；具体形状、实例化、弹速倍率、容器继承和入树统一交给 <see cref="Emit"/>。
/// </summary>
public class BulletSplit(int count, Emit emit, BulletEmitInfo bulletEmitInfo) : BulletCollisionResponse
{
	// 同一枚子弹只分裂一次，避免多次碰撞重复生成分裂子弹。
	bool split;

	public override void OnCollisionEntered(IBullet bullet, Node self, Node node)
	{
		if (split)
			return;

		split = true;

		if (bullet is not Node sourceNode)
			return;

		var parent = sourceNode.GetParent();
		if (parent is null)
			return;

		// 先取出原子弹的状态：延迟执行时原子弹可能已经被释放。
		var position = bullet.GlobalPosition;
		var velocity = bullet.Velocity;
		var inheritedContainers = bullet is IModifierContainerNode source
			? IModifierContainerNode.GetInheritedContainers(source)
			: Array.Empty<IModifierContainer>();

		// 物理查询回调期间不能新增物理节点，延迟到本帧末尾再生成分裂子弹。
		Callable.From(() => Spawn(parent, position, velocity, inheritedContainers)).CallDeferred();
	}

	void Spawn(Node parent, Vector2 position, Vector2 velocity, IModifierContainer[] inheritedContainers)
	{
		if (!GodotObject.IsInstanceValid(parent))
			return;

		emit.OnEmit(bulletEmitInfo, new BulletSplitEmitInfo(parent, position, velocity, inheritedContainers, Math.Max(count, 0)));
	}
}
