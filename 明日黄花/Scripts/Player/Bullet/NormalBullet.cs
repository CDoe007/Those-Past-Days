using Core.AttributeSet;
using Core.ComponentModel;

public partial class NormalBullet : RigidBody2D, IModifierContainerNode, IBullet
{
	#region Exports

	[Export] ModifierContainerConfig? modConfigs;
	[Export] float baseDamage = 10f;
	[Export] float baseKnockback = 180f;

	#endregion


	#region Nodes

	BulletHitbox? hitbox;

	#endregion

	#region 运行时参数

	// 本发子弹自己的属性维度：命中词条只读这里，不直接依赖宿主字段。
	readonly AttributeSet attributes = new();
	AttributeInfo<Damage>? damageAttribute;
	AttributeInfo<Knockback>? knockbackAttribute;

	// 同一目标只结算一次：Area2D 与 RigidBody2D 的多条碰撞路径可能同时触发。
	readonly HashSet<ulong> hitTargets = new();

	#endregion

	#region 对外输出参数

	public BulletHitbox Hitbox => hitbox!;

	public ModifierContainer ModifierContainer { get; init; }

	public ModifierContainerSet ModifierContainerSet { get; init; }

	public AttributeSet Attributes => attributes;

	public Vector2 Velocity
	{
		get => LinearVelocity;
		set => LinearVelocity = value;
	}

	#endregion

	public NormalBullet()
	{
		ModifierContainer = new();
		ModifierContainerSet = new(ModifierContainer);
	}

	public override void _Ready()
	{
		// 每个属性维度只能 AddValue 一次；伤害/击退的基础值来自预制体的导出字段。
		damageAttribute = attributes.AddValue(new Damage(baseDamage));
		knockbackAttribute = attributes.AddValue(new Knockback(baseKnockback));

		// 命中派发是子弹的固定职责：先于场景配置注入，保证同一次碰撞里
		// 先结算伤害，再执行分裂等后置响应。
		if (!ModifierContainer.GetComponents<IBulletCollisionResponse>().Any(modifier => modifier is BulletHit))
			ModifierContainer.AddModifier<IBulletCollisionResponse>(new BulletHit(ModifierSequenceManager.GetSequence()));

		modConfigs!.AddRangeTo(ModifierContainer);
		hitbox = GetNode<BulletHitbox>("BulletHitbox");

		BodyEntered += OnCollisionEntered;
		BodyExited += OnCollisionExited;

		Hitbox.Setup(this, this);

		foreach (var init in ((IModifierContainer)this).GetModifiers<IBulletInit>())
			init.OnInit(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (IsQueuedForDeletion())
			return;

		var updates = ((IModifierContainer)this).GetModifiers<IBulletUpdate>();
		foreach (var update in updates)
			update.OnUpdate(this, delta);

		if (IsQueuedForDeletion())
			return;

		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			foreach (var collision in GetCollidingBodies())
				response.OnCollisionUpdate(this, this, collision, delta);
	}

	public void OnCollisionEntered(Node node)
	{
		if (IsQueuedForDeletion())
			return;
		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionEntered(this, this, node);
	}

	public void OnCollisionExited(Node node)
	{
		if (IsQueuedForDeletion())
			return;

		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionExited(this, this, node);
	}

	/// <summary>
	/// 把子弹的伤害/击退整理成受击方认识的组件，交给 <see cref="IHitReceiver"/> 解析。
	/// 命中词条只在这里改写 <see cref="DamageInfo"/> 并回答弹体是否继续飞行。
	/// </summary>
	public void OnHitSend(IHitReceiver receiver)
	{
		if (IsQueuedForDeletion() || receiver is not Node target || !GodotObject.IsInstanceValid(target))
			return;

		// 同一枚子弹对同一目标只结算一次，穿透时也不重复扣血。
		if (!hitTargets.Add(target.GetInstanceId()))
			return;

		var receiverPosition = GetReceiverPosition(receiver, target);
		var direction = Velocity.IsZeroApprox()
			? (receiverPosition - GlobalPosition).Normalized()
			: Velocity.Normalized();
		if (direction.IsZeroApprox())
			direction = Vector2.Right;

		var damage = new DamageInfo(
			damageAttribute?.CurrentValue.Value ?? baseDamage,
			receiverPosition,
			direction,
			this);

		var keepFlying = true;
		var hasHitModifier = false;
		foreach (var hit in ((IModifierContainer)this).GetModifiers<IBulletHit>())
		{
			hasHitModifier = true;
			keepFlying &= hit.OnHit(this, target, ref damage);
		}

		var hitInfo = new ComponentContainer<IHitInfo>();
		hitInfo.AddComponent(new DamageInfoForEnemy(damage.Amount));
		hitInfo.AddComponent(new KnockbackInfoForEnemy(damage.Direction * (knockbackAttribute?.CurrentValue.Value ?? baseKnockback)));
		receiver.OnHitReceive(hitInfo);

		// 没有命中词条时默认不穿透；有词条时由词条返回值决定去留。
		if (!hasHitModifier || !keepFlying)
			Despawn(DespawnReason.Hit);
	}

	static Vector2 GetReceiverPosition(IHitReceiver receiver, Node target)
	{
		foreach (var receiverInfo in receiver.GetHitReceiverInfo().GetComponents())
		{
			if (receiverInfo is PositionInfo positionInfo)
				return new Vector2(positionInfo.X, positionInfo.Y);
		}

		return target is Node2D node2D ? node2D.GlobalPosition : Vector2.Zero;
	}

	/// <summary>
	/// 统一的销毁入口：先让 <see cref="IBulletDespawn"/> 词条处理「消失时」效果，再释放节点。
	/// </summary>
	public void Despawn(DespawnReason reason)
	{
		if (IsQueuedForDeletion())
			return;

		// 先快照：词条可能在 OnDespawn 里增删容器内的其它词条。
		var despawns = ((IModifierContainer)this).GetModifiers<IBulletDespawn>().ToArray();
		foreach (var despawn in despawns)
			despawn.OnDespawn(this, reason);

		hitTargets.Clear();
		QueueFree();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}
}
