using System.Threading.Tasks;
using Core.AttributeSet;
using Core.Modifier;
using GdUnit4;
using static GdUnit4.Assertions;

namespace ThosePastDays.Tests;

/// <summary>
/// 敌人注册表与追踪词条的运行时回归测试：验证最近目标查询、最大转向速度、
/// 速度大小保持、目标刷新/丢失以及子弹默认场景接线。
/// </summary>
[TestSuite]
[RequireGodotRuntime]
public class BulletHomingRuntimeTest
{
	const string NormalBulletPath = "res://Scenes/NormalBullet.tscn";
	const string EnemyPath = "res://Scenes/Enemy.tscn";
	const string PlayerPath = "res://Scenes/Player.tscn";
	const string HomingPresetPath = "res://Assets/Modifiers/Homing.tres";

	[TestCase]
	public void EnemyBase_RegistersOnReady_AndUnregistersOnExitTree()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var enemy = default(EnemyBase);

		try
		{
			enemy = GD.Load<PackedScene>(EnemyPath).Instantiate<EnemyBase>();
			arena.AddChild(enemy);

			AssertThat(EnemyRegistry.All.Contains(enemy)).IsTrue();
			AssertThat(EnemyRegistry.TryGetNearest(enemy.GlobalPosition, 1f, out var found)).IsTrue();
			AssertThat(ReferenceEquals(found, enemy)).IsTrue();

			arena.RemoveChild(enemy);
			AssertThat(EnemyRegistry.All.Contains(enemy)).IsFalse();
			AssertThat(EnemyRegistry.TryGetNearest(enemy.GlobalPosition, 1f, out _)).IsFalse();

			enemy.Free();
			enemy = null;
		}
		finally
		{
			enemy?.Free();
			arena.Free();
		}
	}

	[TestCase]
	public void EnemyRegistry_ReturnsNearestLivingTargetPosition_AndSkipsQueuedNodes()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var near = RegisterTarget(arena, new Vector2(50f, 0f));
		var far = RegisterTarget(arena, new Vector2(200f, 0f));
		var edge = RegisterTarget(arena, new Vector2(100f, 0f));

		try
		{
			AssertThat(EnemyRegistry.All.Contains(near)).IsTrue();
			AssertThat(EnemyRegistry.TryGetNearest(Vector2.Zero, 1000f, out var nearest)).IsTrue();
			AssertThat(ReferenceEquals(nearest, near)).IsTrue();

			AssertThat(EnemyRegistry.TryGetNearestPosition(Vector2.Zero, 1000f, out var nearestPosition)).IsTrue();
			AssertThat(nearestPosition.X).IsEqualApprox(50f, 0.001f);
			AssertThat(nearestPosition.Y).IsEqualApprox(0f, 0.001f);

			// 半径边界上的敌人算作可达，超出半径则查询失败。
			AssertThat(EnemyRegistry.TryGetNearest(Vector2.Zero, 100f, out var boundary)).IsTrue();
			AssertThat(ReferenceEquals(boundary, near)).IsTrue();
			AssertThat(EnemyRegistry.TryGetNearest(Vector2.Zero, 49f, out _)).IsFalse();
			AssertThat(EnemyRegistry.TryGetNearest(Vector2.Zero, -1f, out _)).IsFalse();

			// 已入队销毁的节点即使还没来得及触发 _ExitTree 也不能被选为目标。
			near.QueueFree();
			AssertThat(EnemyRegistry.TryGetNearest(Vector2.Zero, 1000f, out var next)).IsTrue();
			AssertThat(ReferenceEquals(next, edge)).IsTrue();
		}
		finally
		{
			EnemyRegistry.Unregister(near);
			EnemyRegistry.Unregister(far);
			EnemyRegistry.Unregister(edge);
			arena.Free();
		}
	}

	[TestCase]
	public void Homing_TurnsTowardNearestTarget_ClampsTurnRate_AndPreservesSpeed()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var target = RegisterTarget(arena, new Vector2(100f, 100f));

		try
		{
			var bullet = new FakeBullet
			{
				GlobalPosition = Vector2.Zero,
				Velocity = new Vector2(400f, 0f),
			};
			var homing = new BulletHoming(turnRate: 90f, lockRadius: 320f);

			// 目标方向为 45°；一帧 0.1 秒最多转 90°/s × 0.1s = 9°，不能直接对准。
			homing.OnUpdate(bullet, 0.1);
			var expectedDirection = Vector2.Right.Rotated(Mathf.DegToRad(9f));
			AssertThat(bullet.Velocity.X).IsEqualApprox(expectedDirection.X * 400f, 0.01f);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(expectedDirection.Y * 400f, 0.01f);
			AssertThat(bullet.Velocity.Length()).IsEqualApprox(400f, 0.01f);

			// 足够长的时间步内也只转到目标方向，不会越过目标继续旋转；速度大小不变。
			homing.OnUpdate(bullet, 10.0);
			var finalDirection = Vector2.Right.Rotated(Mathf.DegToRad(45f));
			AssertThat(bullet.Velocity.X).IsEqualApprox(finalDirection.X * 400f, 0.01f);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(finalDirection.Y * 400f, 0.01f);
			AssertThat(bullet.Velocity.Length()).IsEqualApprox(400f, 0.01f);
		}
		finally
		{
			EnemyRegistry.Unregister(target);
			arena.Free();
		}
	}

	[TestCase]
	public void Homing_IgnoresTargetsOutsideLockRadius_AndZeroVelocityStaysStill()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var target = RegisterTarget(arena, new Vector2(0f, 500f));

		try
		{
			var moving = new FakeBullet
			{
				GlobalPosition = Vector2.Zero,
				Velocity = new Vector2(400f, 0f),
			};
			var still = new FakeBullet
			{
				GlobalPosition = Vector2.Zero,
				Velocity = Vector2.Zero,
			};
			var homing = new BulletHoming(turnRate: 240f, lockRadius: 320f);

			homing.OnUpdate(moving, 0.1);
			homing.OnUpdate(still, 0.1);

			// 半径外的敌人不锁定，子弹保持直线；静止子弹没有方向可供旋转，也不应产生 NaN。
			AssertThat(moving.Velocity.X).IsEqualApprox(400f, 0.001f);
			AssertThat(moving.Velocity.Y).IsEqualApprox(0f, 0.001f);
			AssertThat(still.Velocity.X).IsEqualApprox(0f, 0.001f);
			AssertThat(still.Velocity.Y).IsEqualApprox(0f, 0.001f);

			// 敌人进入锁定半径后，下一次 0.2s 刷新会重新获取目标并开始转向 0.1s（24°）。
			target.GlobalPosition = new Vector2(0f, 100f);
			homing.OnUpdate(moving, 0.2);
			AssertThat(moving.Velocity.Y).IsGreater(0f);
			AssertThat(moving.Velocity.Length()).IsEqualApprox(400f, 0.01f);
		}
		finally
		{
			EnemyRegistry.Unregister(target);
			arena.Free();
		}
	}

	[TestCase]
	public void Homing_RefreshesTargetEveryPointTwoSeconds_AndAbandonsDeadOrOutOfRangeTarget()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var current = RegisterTarget(arena, new Vector2(100f, 0f));
		var other = RegisterTarget(arena, new Vector2(0f, 200f));

		try
		{
			var bullet = new FakeBullet
			{
				GlobalPosition = Vector2.Zero,
				Velocity = new Vector2(400f, 0f),
			};
			var homing = new BulletHoming(turnRate: 90f, lockRadius: 320f);

			// 初始最近目标在正右方，锁定后保持 0°。
			homing.OnUpdate(bullet, 0.1);
			AssertThat(bullet.Velocity.X).IsEqualApprox(400f, 0.01f);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(0f, 0.01f);

			// 让另一个敌人变为最近，但 0.2s 刷新时间未到：仍锁定旧目标，不每帧查询。
			current.GlobalPosition = new Vector2(250f, 0f);
			other.GlobalPosition = new Vector2(0f, 100f);
			homing.OnUpdate(bullet, 0.05);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(0f, 0.01f);

			// 距上次刷新满 0.2s 后切换到最近的上方敌人，这一帧至多转 90°/s × 0.15s = 13.5°。
			homing.OnUpdate(bullet, 0.15);
			var expectedDirection = Vector2.Right.Rotated(Mathf.DegToRad(13.5f));
			AssertThat(bullet.Velocity.X).IsEqualApprox(expectedDirection.X * 400f, 0.01f);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(expectedDirection.Y * 400f, 0.01f);

			// 目标死亡后立即放弃并保持当前方向，不等待下一次刷新，也不继续朝旧坐标转向。
			var velocityAtLoss = bullet.Velocity;
			EnemyRegistry.Unregister(other);
			arena.RemoveChild(other);
			other.Free();
			homing.OnUpdate(bullet, 0.05);
			AssertThat(bullet.Velocity.X).IsEqualApprox(velocityAtLoss.X, 0.001f);
			AssertThat(bullet.Velocity.Y).IsEqualApprox(velocityAtLoss.Y, 0.001f);

			// 当前锁定目标飞出半径时同样立即放弃，保持直线直到下一次刷新。
			var far = RegisterTarget(arena, new Vector2(0f, 100f));
			try
			{
				homing.OnUpdate(bullet, 0.2);
				var turned = bullet.Velocity;
				AssertThat(turned.Y).IsGreater(velocityAtLoss.Y);

				far.GlobalPosition = new Vector2(0f, 500f);
				homing.OnUpdate(bullet, 0.05);
				AssertThat(bullet.Velocity.X).IsEqualApprox(turned.X, 0.001f);
				AssertThat(bullet.Velocity.Y).IsEqualApprox(turned.Y, 0.001f);
			}
			finally
			{
				EnemyRegistry.Unregister(far);
			}
		}
		finally
		{
			EnemyRegistry.Unregister(current);
			EnemyRegistry.Unregister(other);
			arena.Free();
		}
	}

	[TestCase]
	public void Homing_SameModifierInstance_KeepsPerBulletTargetState()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var upperTarget = RegisterTarget(arena, new Vector2(0f, 100f));
		var lowerTarget = RegisterTarget(arena, new Vector2(1000f, -100f));

		try
		{
			var homing = new BulletHoming(turnRate: 90f, lockRadius: 320f);
			var upperBullet = new FakeBullet
			{
				GlobalPosition = Vector2.Zero,
				Velocity = new Vector2(400f, 0f),
			};
			var lowerBullet = new FakeBullet
			{
				GlobalPosition = new Vector2(1000f, 0f),
				Velocity = new Vector2(400f, 0f),
			};

			// 同一实例分别更新两颗子弹：各自锁定自己附近的目标，状态不能互相覆盖。
			homing.OnUpdate(upperBullet, 0.1);
			homing.OnUpdate(lowerBullet, 0.1);

			AssertThat(upperBullet.Velocity.Y).IsGreater(0f);
			AssertThat(lowerBullet.Velocity.Y).IsLess(0f);
			AssertThat(upperBullet.Attributes.Contains<BulletHomingState>()).IsTrue();
			AssertThat(lowerBullet.Attributes.Contains<BulletHomingState>()).IsTrue();
			AssertThat(ReferenceEquals(
				upperBullet.Attributes.GetValue<BulletHomingState>().BaseValue.Target, upperTarget)).IsTrue();
			AssertThat(ReferenceEquals(
				lowerBullet.Attributes.GetValue<BulletHomingState>().BaseValue.Target, lowerTarget)).IsTrue();

			var upperY = upperBullet.Velocity.Y;
			var lowerY = lowerBullet.Velocity.Y;
			homing.OnUpdate(upperBullet, 0.02);
			homing.OnUpdate(lowerBullet, 0.02);
			AssertThat(upperBullet.Velocity.Y).IsGreater(upperY);
			AssertThat(lowerBullet.Velocity.Y).IsLess(lowerY);
		}
		finally
		{
			EnemyRegistry.Unregister(upperTarget);
			EnemyRegistry.Unregister(lowerTarget);
			arena.Free();
		}
	}

	[TestCase]
	public void HomingPreset_LoadsAndCreatesHomingUpdate()
	{
		var preset = GD.Load<ModifierContainerConfig>(HomingPresetPath);
		AssertThat(preset).IsNotNull();

		var container = new ModifierContainer();
		preset.AddRangeTo(container);

		var homing = ((IModifierContainer)container).GetModifiers<BulletUpdate>().OfType<BulletHoming>().Single();
		AssertThat(homing).IsNotNull();
	}

	[TestCase]
	public async Task PlayerEmittedBullet_InheritsHoming_AndPhysicsSteersTowardTarget()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);
		var target = RegisterTarget(arena, new Vector2(0f, 200f));

		try
		{
			// 追踪配置挂在 Player.tscn 的容器上，玩家发射的子弹经容器集继承；
			// 用真实发射链验证接线，而不是假设 NormalBullet 预制体自带追踪。
			var player = GD.Load<PackedScene>(PlayerPath).Instantiate<Player>();
			arena.AddChild(player);
			var emit = ((IModifierContainerNode)player).GetModifiers<Emit>().Single();
			var bulletEmitInfo = ((IModifierContainerNode)player).GetModifiers<BulletEmitInfo>().Single();
			emit.OnEmit(bulletEmitInfo, new PlayerEmitInfo(arena, player));
			var bullet = arena.GetChildren().OfType<NormalBullet>().Single();

			// 关闭刚体默认线性阻尼，单独验证追踪词条不会改变速度大小。
			bullet.LinearDampMode = RigidBody2D.DampMode.Replace;
			bullet.LinearDamp = 0f;
			bullet.Position = Vector2.Zero;
			bullet.Velocity = new Vector2(300f, 0f);

			var homing = ((IModifierContainerNode)bullet).GetModifiers<BulletUpdate>().OfType<BulletHoming>().Single();
			AssertThat(homing).IsNotNull();
			AssertThat(bullet.Velocity.X).IsEqualApprox(300f, 0.01f);

			// 真实物理步进若干帧：默认配置应把向右的子弹逐渐转向正上方的目标。
			for (var frame = 0; frame < 20; frame++)
				await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);

			AssertThat(bullet.Velocity.Y).IsGreater(0f);
			AssertThat(bullet.Velocity.Length()).IsEqualApprox(300f, 1f);
		}
		finally
		{
			EnemyRegistry.Unregister(target);
			arena.Free();
		}
	}

	static Node2D RegisterTarget(Node arena, Vector2 position)
	{
		var target = new Node2D();
		arena.AddChild(target);
		target.GlobalPosition = position;
		EnemyRegistry.Register(target);
		return target;
	}

	sealed class FakeBullet : IBullet
	{
		public AttributeSet Attributes { get; } = new();

		public Vector2 GlobalPosition { get; set; }

		public Vector2 Velocity { get; set; }

		public bool IsDespawning { get; private set; }

		public void OnHitSend(IHitReceiver receiver)
		{
		}

		public void Despawn(DespawnReason reason)
		{
			IsDespawning = true;
		}
	}
}
