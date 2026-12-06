using Core.ComponentModel.Modifier;

public partial class NormalBullet : RigidBody2D, IModifierContainerNode, IBullet
{
	#region Exports

	[Export] ModifierContainerConfig? modConfigs;

	#endregion


	#region Nodes

	Area2D? area;

	#endregion

	#region 其他Ready初始化参数

	#endregion

	#region 运行时参数



	#endregion

	#region 对外输出参数

	public Area2D Area => area!;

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
		modConfigs!.AddRangeTo(ModifierContainer);
		area = GetNode<Area2D>("Area2D");
		Area.BodyEntered += OnCollisionEntered;
		Area.AreaEntered += OnCollisionEntered;
		BodyEntered += OnCollisionEntered;
		Area.BodyExited += OnCollisionExited;
		Area.AreaExited += OnCollisionExited;
		BodyExited += OnCollisionExited;

		foreach (var init in ((IModifierContainer)this).GetModifiers<IBulletInit>())
			init.OnInit(this);
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (IsQueuedForDeletion())
			return;

		var updates = ((IModifierContainer)this).GetModifiers<IBulletUpdate>();
		foreach (var update in updates)
			update.OnUpdate(this, delta);

		// 限时词条可能已经让子弹消失了，本轮不再处理碰撞。
		if (IsQueuedForDeletion())
			return;

		IEnumerable<Node> collisions = [.. Area.GetOverlappingBodies(), .. Area.GetOverlappingAreas(), .. GetCollidingBodies()];
		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var collision in collisions.Distinct())
			foreach (var response in responses)
				response.OnCollisionUpdate(this, collision, delta);
	}

	public void OnCollisionEntered(Node node)
	{
		if (IsQueuedForDeletion())
			return;

		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionEntered(this, node);
	}

	public void OnCollisionExited(Node node)
	{
		if (IsQueuedForDeletion())
			return;

		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionExited(this, node);
	}
}
