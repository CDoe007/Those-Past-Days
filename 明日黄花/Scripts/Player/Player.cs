using System.Diagnostics;
using Core.AttributeSet;
using Core.ComponentModel;

public partial class Player : CharacterBody2D, ICombatant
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
	PlayerHurtbox? playerHurtbox;

	#endregion

	#region 其他Ready初始化参数

	// 战斗单位黑板：无敌等一次性状态放这里，词条通过 IAttributeHolder 读写。
	readonly AttributeSet attributes = new();

	#endregion

	#region 对外输出参数

	public PlayerStateMachine StateMachine => stateMachine!;
	public PlayerHealthManager PlayerHealthManager => playerHealthManager!;
	public PlayerTakeDamageManager TakeDamage => playerTakeDamageManager!;
	public PlayerKnockbackManager KnockbackManager => playerKnockbackManager!;
	public Vector2 Speed { get; set; } = Vector2.Zero;
	public Facings Facing = Facings.Right;
	public bool IsDead { get; private set; }
	public float MoveDirection => Input.GetAxis("RunLeft", "RunRight");
	public float JumpVelocity => jumpVelocity;
	public float MoveSpeed => moveSpeed;
	public ModifierContainer ModifierContainer { get; init; }
	public ModifierContainerSet ModifierContainerSet { get; init; }
	public AttributeSet Attributes => attributes;

	#endregion

	#region 生命周期

	public Player()
	{
		ModifierContainer = new();
		ModifierContainerSet = new(ModifierContainer);
	}

	public override void _Ready()
	{
		// 先建战斗单位黑板：无敌开关与击退速度都由词条读写。
		attributes.AddValue(new Invincibility(false));
		attributes.AddValue(new KnockbackVelocity(Vector2.Zero));

		modsConfig!.AddRangeTo(ModifierContainer);


		stateMachine = GetNode<PlayerStateMachine>("StateMachine");
		playerHealthManager = GetNode<PlayerHealthManager>("PlayerHealthManager");
		playerTakeDamageManager = GetNode<PlayerTakeDamageManager>("PlayerTakeDamageManager");
		playerKnockbackManager = GetNode<PlayerKnockbackManager>("PlayerKnockbackManager");
		playerHurtbox = GetNode<PlayerHurtbox>("Hurtbox");

		StateMachine.Setup(this);
		PlayerHealthManager.Setup(this, this);
		playerTakeDamageManager.Setup(PlayerHealthManager, this);
		playerKnockbackManager.Setup(this);
		playerHurtbox.Setup(this);

		foreach (var init in ((IModifierContainer)this).GetModifiers<ICombatInit>())
			init.OnInit(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		StateMachine.Update(delta);

		foreach (var update in ((IModifierContainer)this).GetModifiers<ICombatUpdate>())
			update.OnUpdate(this, delta);

		// 击退走黑板：移动前加和、移动后减回，Speed 只表示自身运动。
		var knockback = Attributes.GetValue<KnockbackVelocity>().CurrentValue.Value;
		Velocity = Speed + knockback;
		MoveAndSlide();
		Speed = Velocity - knockback;
	}

	public void Die()
	{
		if (IsDead)
			return;

		IsDead = true;

		// 先快照：死亡词条可能在 OnDeath 里增删容器内的其它词条。
		foreach (var death in ((IModifierContainer)this).GetModifiers<ICombatDeath>().ToArray())
			death.OnDeath(this);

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
		if (hitInfo is null || IsDead || IsQueuedForDeletion())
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
