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

	AttributeInfo<Damage>? damageAttribute;
	AttributeInfo<Knockback>? knockbackAttribute;

	// Despawn 只允许执行一次：进入流程前先置位，重复调用直接返回。
	bool despawning = false;

	// 同一目标每颗子弹只结算一次：BulletHitbox 与其它碰撞路径可能先后报告同一个受击者。
	readonly HashSet<ulong> hitTargetIds = new();

	#endregion

	#region 对外输出参数

	public BulletHitbox Hitbox => hitbox!;

	public ModifierContainer ModifierContainer { get; init; }

	public ModifierContainerSet ModifierContainerSet { get; init; }

	public AttributeSet Attributes { get; init; }

	public bool IsDespawning => despawning;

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
		Attributes = new();
		((IModifierContainerNode)Attributes).AddChild(this);
	}

	public override void _Ready()
	{
		// 每个属性维度只能 AddValue 一次；伤害/击退的基础值来自预制体的导出字段。
		damageAttribute = Attributes.AddValue(new Damage(baseDamage));
		knockbackAttribute = Attributes.AddValue(new Knockback(baseKnockback));

		modConfigs!.AddRangeTo(ModifierContainer);

		if (!ModifierContainer.GetComponents<BulletCollisionResponse>().Any(modifier => modifier is BulletHitResponse))
			new BulletHitResponseConfig().AddTo(ModifierContainer);

		hitbox = GetNode<BulletHitbox>("BulletHitbox");

		BodyEntered += OnCollisionEntered;
		BodyExited += OnCollisionExited;

		Hitbox.Setup(this, this);

		foreach (var init in ((IModifierContainer)this).GetModifiers<BulletInit>())
			init.OnInit(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (IsDespawning)
			return;

		var updates = ((IModifierContainer)this).GetModifiers<BulletUpdate>();
		foreach (var update in updates)
			update.OnUpdate(this, delta);

		if (IsDespawning)
			return;

		var responses = ((IModifierContainer)this).GetModifiers<BulletCollisionResponse>();
		foreach (var response in responses)
			foreach (var collision in GetCollidingBodies())
				response.OnCollisionUpdate(this, this, collision, delta);
	}

	public void OnCollisionEntered(Node node)
	{
		if (IsDespawning)
			return;
		var responses = ((IModifierContainer)this).GetModifiers<BulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionEntered(this, this, node);
	}

	public void OnCollisionExited(Node node)
	{
		if (IsDespawning)
			return;

		var responses = ((IModifierContainer)this).GetModifiers<BulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionExited(this, this, node);
	}

	/// <summary>
	/// 把子弹的伤害/击退整理成受击方认识的组件，交给 <see cref="IHitReceiver"/> 解析。
	/// 命中词条只在这里改写 <see cref="DamageInfo"/>；需要停止飞行时由词条自己调用 <see cref="IBullet.Despawn"/>。
	/// </summary>
	public void OnHitSend(IHitReceiver receiver)
	{
		if (IsDespawning || receiver is not Node target || !IsInstanceValid(target))
			return;

		if (!hitTargetIds.Add(target.GetInstanceId()))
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

		var hasHitModifier = false;
		// 先快照：命中词条可能在 OnHit 里调用 Despawn，销毁词条可能增删容器内的其它词条。
		var hits = ((IModifierContainer)this).GetModifiers<BulletHit>().ToArray();
		foreach (var hit in hits)
		{
			hasHitModifier = true;
			hit.OnHit(this, target, ref damage);
		}

		var hitInfo = new ComponentContainer<IHitInfo>();
		hitInfo.AddComponent(new DamageInfoForEnemy(damage.Amount));
		hitInfo.AddComponent(new KnockbackInfoForEnemy(damage.Direction * (knockbackAttribute?.CurrentValue.Value ?? baseKnockback)));
		receiver.OnHitReceive(hitInfo);

		// 没有命中词条时默认不穿透；有词条时由词条在 OnHit 里调用 Despawn 决定去留。
		if (!hasHitModifier)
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
	/// 统一的销毁入口：先让 <see cref="BulletDespawn"/> 词条处理「消失时」效果，再释放节点。
	/// </summary>
	public void Despawn(DespawnReason reason)
	{
		// 先置位再派发：BulletDespawn 词条内部再次调用 Despawn 也会被忽略，
		// 保证销毁词条与 QueueFree 只执行一次。
		if (IsDespawning)
			return;

		despawning = true;

		var despawns = ((IModifierContainer)this).GetModifiers<BulletDespawn>();
		foreach (var despawn in despawns)
			despawn.OnDespawn(this, reason);

		QueueFree();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}
}
