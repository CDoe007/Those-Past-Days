/// <summary>
/// 子弹命中物体后分裂成多枚子弹。
/// 分裂子弹按 <see cref="IBullet"/> 匹配并加载对应预制体，发射点取命中位置，沿原飞行方向扇形展开。
/// </summary>
public class BulletSplit(
	PackedScene? splitBulletPrefab,
	int count,
	float spreadAngleDegrees,
	float speedScale,
	bool despawnOnSplit) : BulletCollisionResponse
{
	// 同一枚子弹只分裂一次，避免同帧多次碰撞重复生成分裂子弹。
	bool split;

	public override void OnCollisionEntered(IBullet bullet, Node self, Node node)
	{
		if (split)
			return;

		split = true;

		if (bullet is not Node sourceNode || splitBulletPrefab is null)
			return;

		var parent = sourceNode.GetParent();
		if (parent is null)
			return;

		// 先取出原子弹的状态：延迟执行时原子弹可能已经被释放。
		var position = bullet.GlobalPosition;
		var velocity = bullet.Velocity;
		var inheritedContainers = GetInheritedContainers(bullet);

		// 物理查询回调期间不能新增物理节点，延迟到本帧末尾再生成分裂子弹。
		Callable.From(() => Spawn(parent, position, velocity, inheritedContainers)).CallDeferred();

		if (despawnOnSplit)
			bullet.Despawn(DespawnReason.Hit);
	}

	void Spawn(Node parent, Vector2 position, Vector2 velocity, IModifierContainer[] inheritedContainers)
	{
		if (!GodotObject.IsInstanceValid(parent) || splitBulletPrefab is null)
			return;

		var direction = velocity.IsZeroApprox() ? Vector2.Right : velocity.Normalized();
		var speed = velocity.Length() * speedScale;
		var spawnCount = Math.Max(count, 0);
		var startAngle = spawnCount > 1 ? -spreadAngleDegrees / 2 : 0;
		var angleStep = spawnCount > 1 ? spreadAngleDegrees / (spawnCount - 1) : 0;

		for (var i = 0; i < spawnCount; i++)
		{
			var instance = splitBulletPrefab.Instantiate();
			// 只有实现了 IBullet 的节点才被视为分裂子弹，其余实例直接丢弃。
			if (instance is not IBullet splitBullet)
			{
				GD.PushError($"{nameof(BulletSplit)}：分裂子弹 {splitBulletPrefab.ResourcePath} 未实现 {nameof(IBullet)}。");
				instance.Free();
				continue;
			}

			var angle = Mathf.DegToRad(startAngle + angleStep * i);
			splitBullet.Velocity = direction.Rotated(angle) * speed;

			// 分裂子弹继承原子弹的外部词条容器（如玩家），但不继承原子弹自身的词条容器。
			if (instance is IModifierContainerNode target)
				InheritModifierContainers(target, inheritedContainers);

			parent.AddChild(instance);
			splitBullet.GlobalPosition = position;
		}
	}

	static IModifierContainer[] GetInheritedContainers(IBullet bullet)
	{
		if (bullet is not IModifierContainerNode source)
			return Array.Empty<IModifierContainer>();

		var containers = source.ModifierContainerSet.GetModifierContainers();
		var inherited = new List<IModifierContainer>(containers.Count);
		foreach (var container in containers)
		{
			if (ReferenceEquals(container, source.ModifierContainer))
				continue;

			inherited.Add(container);
		}

		return inherited.ToArray();
	}

	static void InheritModifierContainers(IModifierContainerNode target, IModifierContainer[] inheritedContainers)
	{
		foreach (var container in inheritedContainers)
		{
			if (target.ModifierContainerSet.GetModifierContainers().Contains(container))
				continue;

			target.ModifierContainerSet.AddModifierContainer(container);
		}
	}
}
