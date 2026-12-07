using Core.AttributeSet;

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

	#endregion

	#region 对外输出参数

	public BulletHitbox Hitbox => hitbox!;

	public ModifierContainer ModifierContainer { get; init; }

	public ModifierContainerSet ModifierContainerSet { get; init; }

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

		modConfigs!.AddRangeTo(ModifierContainer);
		hitbox = GetNode<BulletHitbox>("Area2D");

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

	public void OnHitSend(IHitReceiver receiver)
	{
		throw new NotImplementedException();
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
		QueueFree();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}
}
