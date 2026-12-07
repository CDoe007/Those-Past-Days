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

	#endregion

	#region 其他Ready初始化参数

	#endregion

	#region 对外输出参数

	public PlayerStateMachine StateMachine => stateMachine!;
	public PlayerHealthManager PlayerHealthManager => playerHealthManager!;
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


		StateMachine.Setup(this);
		PlayerHealthManager.Setup(this);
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

	public ComponentContainer<IHitResult> OnHitReceive(ComponentContainer<IHitInfo> hitInfo)
	{
		throw new NotImplementedException();
	}

	public ComponentContainer<IHitReceiverInfo> GetHitReceiverInfo()
	{
		throw new NotImplementedException();
	}

	#endregion
}