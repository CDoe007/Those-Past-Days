using Core.ComponentModel.Modifier;

public partial class Player : CharacterBody2D, IModifierContainerNode
{
	#region Exports

	[Export] float jumpVelocity = 300f;
	[Export] float moveSpeed = 200f;
	[Export] ModifierContainerConfig? modsConfig;

	#endregion


	#region Nodes

	PlayerStateMachine? stateMachine;

	#endregion

	#region 其他Ready初始化参数

	#endregion

	#region 对外输出参数

	public PlayerStateMachine StateMachine => stateMachine!;
	public Vector2 Speed = Vector2.Zero;
	public Facings Facing = Facings.Right;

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
		stateMachine.Setup(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		StateMachine.Update(delta);
		Velocity = Speed;
		MoveAndSlide();
		Speed = Velocity;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			ModifierContainer.Dispose();

		base._Notification(what);
	}

	#endregion
}