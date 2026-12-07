using Core.ComponentModel;

public partial class Player : CharacterBody2D, IModifierContainerNode, IHitReceiver
{
	#region Exports

	[Export] float jumpVelocity = 300f;
	[Export] float moveSpeed = 200f;
	[Export] ModifierContainerConfig? modsConfig;

	#endregion


	#region Nodes

	PlayerStateMachine? stateMachine;
	PlayerHealthManager? playerHealthManager;
	PlayerTakeDamageManager? playerTakeDamageManager;
	PlayerKnockbackManager? playerKnockbackManager;
	PlayerHurtBox? playerHurtBox;

	#endregion

	#region 其他Ready初始化参数

	#endregion

	#region 对外输出参数

	public PlayerStateMachine StateMachine => stateMachine!;
	public PlayerHealthManager PlayerHealthManager => playerHealthManager!;
	public PlayerTakeDamageManager TakeDamage => playerTakeDamageManager!;
	public PlayerKnockbackManager KnockbackManager => playerKnockbackManager!;
	public Vector2 Speed = Vector2.Zero;
	public Facings Facing = Facings.Right;
	public Vector2 KnockbackVelocity;
	public bool IsDead { get; private set; }
	public float MoveDirection => Input.GetAxis("RunLeft", "RunRight");
	public float JumpVelocity => jumpVelocity;
	public float MoveSpeed => moveSpeed;
	public ModifierContainer ModifierContainer { get; init; }
	public ModifierContainerSet ModifierContainerSet { get; init; }

	#endregion

	#region 生命周期

	public Player()
	{
		ModifierContainer = new();
		ModifierContainerSet = new(ModifierContainer);
	}

	public override void _Ready()
	{
		modsConfig!.AddRangeTo(ModifierContainer);


		stateMachine = GetNode<PlayerStateMachine>("StateMachine");
		playerHealthManager = GetNode<PlayerHealthManager>("PlayerHealthManager");
		playerTakeDamageManager = GetNode<PlayerTakeDamageManager>("PlayerTakeDamageManager");
		playerKnockbackManager = GetNode<PlayerKnockbackManager>("PlayerKnockbackManager");
		playerHurtBox = GetNode<PlayerHurtBox>("HurtBox");


		StateMachine.Setup(this);
		PlayerHealthManager.Setup(this);
		playerTakeDamageManager.Setup(PlayerHealthManager, this);
		playerKnockbackManager.Setup(this);
		playerHurtBox.Setup(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		StateMachine.Update(delta);
		Velocity = Speed + KnockbackVelocity;
		MoveAndSlide();
		Speed = Velocity - KnockbackVelocity;
	}

	public void ApplyKnockback(Vector2 velocity) => KnockbackVelocity = velocity;

	public void Die()
	{
		if (IsDead)
			return;

		IsDead = true;
		SetPhysicsProcess(false);
		QueueFree();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}

	/// <summary>
	/// 受击入口：把发送方装进容器的命中信息按组件类型解析，
	/// 再分派给受伤、击退等管理器，最后把各组件的结果收回给发送方。
	/// </summary>
	public ComponentContainer<IHitResult> OnHitReceive(ComponentContainer<IHitInfo> hitInfo)
	{
		var hitResults = new ComponentContainer<IHitResult>();
		if (hitInfo is null || IsQueuedForDeletion())
			return hitResults;

		// 先结算伤害：伤害被无敌窗口拒绝时，本次击退也一并忽略。
		var damageApplied = true;
		foreach (var component in hitInfo.GetComponents())
		{
			if (component is not DamageInfoForPlayer damageInfo)
				continue;

			if (playerTakeDamageManager is null)
			{
				damageApplied = false;
				continue;
			}

			var damageResult = playerTakeDamageManager.TakeDamage(damageInfo);
			hitResults.AddComponent(damageResult);
			damageApplied &= damageResult.IsDamageApplied;
		}

		if (!damageApplied)
			return hitResults;

		foreach (var component in hitInfo.GetComponents())
		{
			if (component is not KnockbackInfoForPlayer knockbackInfo || playerKnockbackManager is null)
				continue;

			IKnockback knockback = knockbackInfo;
			hitResults.AddComponent(playerKnockbackManager.ApplyKnockback(ref knockback));
		}

		return hitResults;
	}

	/// <summary>把自身位置作为受击信息暴露给发送方，供其计算击退方向。</summary>
	public ComponentContainer<IHitReceiverInfo> GetHitReceiverInfo()
	{
		var receiverInfo = new ComponentContainer<IHitReceiverInfo>();
		receiverInfo.AddComponent(new PositionInfo(GlobalPosition.X, GlobalPosition.Y));
		return receiverInfo;
	}

	#endregion
}
