using System.Threading.Tasks;
using GdUnit4;
using static GdUnit4.Assertions;

namespace ThosePastDays.Tests;

/// <summary>
/// 玩家状态机切换时进入回调的回归测试：
/// 状态节点只能覆盖无参 Enter/Exit 时，工厂仍必须调用到它们。
/// </summary>
[TestSuite]
[RequireGodotRuntime]
public class PlayerStateMachineRuntimeTest
{
	const string PlayerPath = "res://Scenes/Player.tscn";
	const string MainPath = "res://Scenes/Main.tscn";

	[TestCase]
	public void JumpTransition_CallsJumpEnter_AndAppliesJumpVelocity()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var player = GD.Load<PackedScene>(PlayerPath).Instantiate<Player>();
		tree.Root.AddChild(player);

		try
		{
			AssertThat(player.StateMachine.CurrentState).IsEqual(PlayerState.Idle);
			AssertThat(player.Speed.Y).IsEqualApprox(0.0f, 0.0001f);

			var fired = player.StateMachine.TryFire(PlayerTrigger.Jump);

			AssertThat(fired).IsTrue();
			AssertThat(player.StateMachine.CurrentState).IsEqual(PlayerState.Jump);
			AssertThat(player.Speed.Y).IsEqualApprox(-player.JumpVelocity, 0.0001f);
		}
		finally
		{
			player.Free();
		}
	}

	[TestCase]
	public async Task JumpInput_OnMainScene_StartsJumpAndPlayerRises()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var main = GD.Load<PackedScene>(MainPath).Instantiate();
		tree.Root.AddChild(main);
		var player = main.GetNode<Player>("Player");
		var pressed = false;
		var pressJump = Callable.From(() =>
		{
			if (pressed)
				return;
			pressed = true;
			Input.ActionPress("Jump");
		});

		try
		{
			// 等待玩家落地并回到地面状态，确保跳跃是从可起跳状态触发。
			for (var i = 0; i < 180 && !IsGrounded(player); i++)
				await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);

			AssertThat(IsGrounded(player)).IsTrue();
			var startY = player.GlobalPosition.Y;

			// 在 physics_frame 信号中按下，确保同一物理帧里节点的 _PhysicsProcess 能看到 JustPressed。
			tree.Connect(SceneTree.SignalName.PhysicsFrame, pressJump);
			for (var i = 0; i < 10 && player.StateMachine.CurrentState != PlayerState.Jump; i++)
				await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
			tree.Disconnect(SceneTree.SignalName.PhysicsFrame, pressJump);
			Input.ActionRelease("Jump");

			AssertThat(pressed).IsTrue();
			AssertThat(player.StateMachine.CurrentState).IsEqual(PlayerState.Jump);
			AssertThat(player.Speed.Y).IsLess(-1.0f);
			AssertThat(player.GlobalPosition.Y).IsLess(startY);

			await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
			AssertThat(player.StateMachine.CurrentState).IsEqual(PlayerState.Jump);
			AssertThat(player.GlobalPosition.Y).IsLess(startY);
		}
		finally
		{
			if (tree.IsConnected(SceneTree.SignalName.PhysicsFrame, pressJump))
				tree.Disconnect(SceneTree.SignalName.PhysicsFrame, pressJump);
			Input.ActionRelease("Jump");
			main.Free();
		}
	}

	static bool IsGrounded(Player player) =>
		player.IsOnFloor() && player.StateMachine.CurrentState == PlayerState.Idle;
}
