using Core.ComponentModel.Modifier;

public partial class Player : Node2D
{
	#region Exports

	[Export] float jumpVelocity = 300f;
	[Export] float moveSpeed = 200f;
	[Export] ModifierContainerConfig? ModsConfig;

	#endregion


	#region Nodes

	PlayerStateMachine? stateMachine;
	CharacterBody2D? body;

	#endregion

	#region 其他Ready初始化参数

	ModifierContainerSet? modsSet;
	ModifierContainer? mods;

	#endregion

	#region 对外输出参数

	public PlayerStateMachine StateMachine => stateMachine!;
	public CharacterBody2D Body => body!;
	public Vector2 Speed;
	public Facings Facing;

	public float MoveDirection => Input.GetAxis("RunLeft", "RunRight");
	public float JumpVelocity => jumpVelocity;
	public float MoveSpeed => moveSpeed;
	public ModifierContainerSet ModsSet => modsSet!;
	public ModifierContainer Mods => mods!;

	#endregion

	#region 生命周期

	public override void _Ready()
	{
		mods = ModsConfig!.GetModifierContainer();
		modsSet = new ModifierContainerSet(mods);
		body = GetNode<CharacterBody2D>("CharacterBody2D");
		stateMachine = GetNode<PlayerStateMachine>("StateMachine");
		stateMachine.Setup(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		StateMachine.Update(delta);
		Body.Velocity = Speed;
		Body.MoveAndSlide();
		Speed = Body.Velocity;
	}

	#endregion
}