using System.Threading.Tasks;
using Core.Modifier;
using GdUnit4;
using static GdUnit4.Assertions;

namespace ThosePastDays.Tests;

/// <summary>
/// 首批战斗词条在真实玩家、子弹、敌人场景中的接线与回归测试。
/// </summary>
[TestSuite]
[RequireGodotRuntime]
public class BulletModifierRuntimeTest
{
	const string PlayerPath = "res://Scenes/Player.tscn";
	const string NormalBulletPath = "res://Scenes/NormalBullet.tscn";
	const string SplitBulletPath = "res://Scenes/SplitBullet.tscn";
	const string EnemyPath = "res://Scenes/Enemy.tscn";
	const string GalePresetPath = "res://Assets/Modifiers/Gale.tres";
	const string HeavyPresetPath = "res://Assets/Modifiers/Heavy.tres";
	const string KnockbackPresetPath = "res://Assets/Modifiers/Knockback.tres";

	[TestCase]
	public void PlayerEmit_UsesBulletSpeedScale_AndAppliesAllThreeStatEntries()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var parent = new Node2D();
		var player = GD.Load<PackedScene>(PlayerPath).Instantiate<Player>();
		tree.Root.AddChild(parent);
		tree.Root.AddChild(player);

		try
		{
			var emits = ((IModifierContainerNode)player).GetModifiers<Emit>().ToArray();
			var bulletsInfo = ((IModifierContainerNode)player).GetModifiers<BulletEmitInfo>().ToArray();
			AssertThat(emits.Length).IsEqual(1);
			AssertThat(bulletsInfo.Length).IsEqual(1);

			var emitInfo = new PlayerEmitInfo(parent, player);
			emits[0].OnEmit(bulletsInfo[0], emitInfo);
			var baseline = parent.GetChildren().OfType<NormalBullet>().Single();

			AssertThat(baseline.Velocity.X).IsEqualApprox(500f, 0.01f);
			AssertThat(baseline.Attributes.GetValue<Damage>().CurrentValue.Value).IsEqualApprox(10f, 0.001f);
			AssertThat(baseline.Attributes.GetValue<Knockback>().CurrentValue.Value).IsEqualApprox(180f, 0.001f);

			AddPreset(player.ModifierContainer, GalePresetPath);
			AddPreset(player.ModifierContainer, HeavyPresetPath);
			AddPreset(player.ModifierContainer, KnockbackPresetPath);

			emits[0].OnEmit(bulletsInfo[0], emitInfo);
			var boosted = parent.GetChildren().OfType<NormalBullet>().Last();

			// 500 × 1.15（疾风弹）× 0.90（重弹）= 517.5；重弹另有伤害 +25%。
			AssertThat(boosted.Velocity.X).IsEqualApprox(517.5f, 0.01f);
			AssertThat(boosted.Attributes.GetValue<Damage>().CurrentValue.Value).IsEqualApprox(12.5f, 0.001f);
			AssertThat(boosted.Attributes.GetValue<Knockback>().CurrentValue.Value).IsEqualApprox(360f, 0.001f);
		}
		finally
		{
			parent.Free();
			player.Free();
		}
	}

	[TestCase]
	public async Task Pierce_DamagesTwoTargets_ThenStopsBeforeThird_AndSplitsOnce()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);

		try
		{
			var enemies = SpawnEnemies(arena, 3);
			var hurtboxes = enemies.Select(enemy => enemy.GetNode<EnemyHurtbox>("Hurtbox")).ToArray();
			var bulletScene = GD.Load<PackedScene>(NormalBulletPath);
			var splitBulletPrefab = GD.Load<PackedScene>(SplitBulletPath);

			var firstBullet = SpawnPiercingBullet(arena, bulletScene, splitBulletPrefab);
			firstBullet.Hitbox.OnCollisionEntered(hurtboxes[0]);
			AssertThat(enemies[0].HealthManager.HP.CurrentHP).IsEqualApprox(90.0, 0.0001);
			AssertThat(firstBullet.IsDespawning).IsFalse();

			// 宿主不按目标去重：每次命中报告都是一次新的穿透命中，第二发按衰减造成 7.5。
			firstBullet.Hitbox.OnCollisionEntered(hurtboxes[1]);
			AssertThat(enemies[1].HealthManager.HP.CurrentHP).IsEqualApprox(92.5, 0.0001);
			AssertThat(firstBullet.IsDespawning).IsTrue();

			// 最后一次命中后已销毁；第三个目标即使同帧再次报告也不会受伤。
			firstBullet.Hitbox.OnCollisionEntered(hurtboxes[2]);
			AssertThat(enemies[2].HealthManager.HP.CurrentHP).IsEqualApprox(100.0, 0.0001);

			await WaitForDeferredWork(tree);
			AssertThat(arena.GetChildren().OfType<NormalBullet>().Count()).IsEqual(3);

			// 下一颗子弹使用自己的账本，不继承上一颗的已命中数。
			var secondBullet = SpawnPiercingBullet(arena, bulletScene, splitBulletPrefab);
			secondBullet.Hitbox.OnCollisionEntered(hurtboxes[0]);
			secondBullet.Hitbox.OnCollisionEntered(hurtboxes[1]);
			secondBullet.Hitbox.OnCollisionEntered(hurtboxes[2]);
			await WaitForDeferredWork(tree);

			AssertThat(enemies[0].HealthManager.HP.CurrentHP).IsEqualApprox(80.0, 0.0001);
			AssertThat(enemies[1].HealthManager.HP.CurrentHP).IsEqualApprox(85.0, 0.0001);
			AssertThat(enemies[2].HealthManager.HP.CurrentHP).IsEqualApprox(100.0, 0.0001);
		}
		finally
		{
			arena.Free();
		}
	}

	[TestCase]
	public async Task NormalBulletWithoutHitModifiers_StillDamagesSplitsAndDespawns()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);

		try
		{
			var enemy = SpawnEnemies(arena, 1)[0];
			var hurtbox = enemy.GetNode<EnemyHurtbox>("Hurtbox");
			var bullet = GD.Load<PackedScene>(NormalBulletPath).Instantiate<NormalBullet>();
			bullet.Position = new Vector2(0f, 500f);
			arena.AddChild(bullet);

			// 直接实例化不经过玩家容器继承；补上命中派发，验证没有 BulletHit 词条时的默认命中销毁与分裂。
			new BulletHitResponseConfig().AddTo(bullet.ModifierContainer);
			foreach (var hit in bullet.ModifierContainer.GetComponents<BulletHit>().ToArray())
				bullet.ModifierContainer.RemoveModifier<BulletHit>(hit);
			AssertThat(bullet.ModifierContainer.GetComponents<BulletHit>().Count()).IsEqual(0);
			ReplaceSplit(bullet, GD.Load<PackedScene>(SplitBulletPath), count: 3, speedScale: 1f);

			bullet.Hitbox.OnCollisionEntered(hurtbox);

			AssertThat(enemy.HealthManager.HP.CurrentHP).IsEqualApprox(90.0, 0.0001);
			AssertThat(bullet.IsDespawning).IsTrue();

			await WaitForDeferredWork(tree);
			AssertThat(arena.GetChildren().OfType<NormalBullet>().Count()).IsEqual(3);
		}
		finally
		{
			arena.Free();
		}
	}

	[TestCase]
	public void PierceAndDespawnOnCollision_AreCompatibleThroughRule()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);

		try
		{
			var enemies = SpawnEnemies(arena, 3);
			var hurtboxes = enemies.Select(enemy => enemy.GetNode<EnemyHurtbox>("Hurtbox")).ToArray();

			// 使用 Player.tscn 的真实发射与继承：命中派发、计数、穿透和碰撞销毁都挂在玩家容器上。
			// 场景当前把 pierceCount 配为 10；这里改为 2，单独验证两次命中后的兼容规则。
			var player = GD.Load<PackedScene>(PlayerPath).Instantiate<Player>();
			arena.AddChild(player);
			var configuredPierce = ((IModifierContainerNode)player).GetModifiers<BulletHit>().OfType<BulletPierce>().Single();
			player.ModifierContainer.RemoveModifier<BulletHit>(configuredPierce);
			player.ModifierContainer.AddModifier<BulletHit>(new BulletPierce(2, 0.25f));
			var emit = ((IModifierContainerNode)player).GetModifiers<Emit>().Single();
			var bulletEmitInfo = ((IModifierContainerNode)player).GetModifiers<BulletEmitInfo>().Single();
			var emitInfo = new PlayerEmitInfo(arena, player);

			emit.OnEmit(bulletEmitInfo, emitInfo);
			var piercingBullet = arena.GetChildren().OfType<NormalBullet>().Single();
			RemoveSplits(piercingBullet);

			AssertThat(piercingBullet.ModifierContainerSet.HasComponent<ModifierRule<BulletCollisionResponse>>()).IsTrue();

			piercingBullet.Hitbox.OnCollisionEntered(hurtboxes[0]);
			AssertThat(enemies[0].HealthManager.HP.CurrentHP).IsEqualApprox(90.0, 0.0001);
			AssertThat(piercingBullet.IsDespawning).IsFalse();

			piercingBullet.Hitbox.OnCollisionEntered(hurtboxes[1]);
			AssertThat(enemies[1].HealthManager.HP.CurrentHP).IsEqualApprox(92.5, 0.0001);
			AssertThat(piercingBullet.IsDespawning).IsTrue();

			piercingBullet.Hitbox.OnCollisionEntered(hurtboxes[2]);
			AssertThat(enemies[2].HealthManager.HP.CurrentHP).IsEqualApprox(100.0, 0.0001);

			// 另一发子弹验证墙体碰撞：没有受击盒上下文时仍由 BulletDespawnOnCollision 销毁。
			emit.OnEmit(bulletEmitInfo, emitInfo);
			var wallBullet = arena.GetChildren().OfType<NormalBullet>().Last();
			RemoveSplits(wallBullet);
			var wall = new StaticBody2D();
			arena.AddChild(wall);
			wallBullet.OnCollisionEntered(wall);
			AssertThat(wallBullet.IsDespawning).IsTrue();

			// 没有穿透时，碰撞销毁仍对受击盒命中生效（兼容规则不应吞掉原有语义）。
			var plainBullet = GD.Load<PackedScene>(NormalBulletPath).Instantiate<NormalBullet>();
			plainBullet.Position = new Vector2(0f, 500f);
			arena.AddChild(plainBullet);
			new BulletHitResponseConfig().AddTo(plainBullet.ModifierContainer);
			new BulletDespawnOnCollisionConfig().AddTo(plainBullet.ModifierContainer);
			RemoveSplits(plainBullet);
			plainBullet.Hitbox.OnCollisionEntered(hurtboxes[2]);
			AssertThat(enemies[2].HealthManager.HP.CurrentHP).IsEqualApprox(90.0, 0.0001);
			AssertThat(plainBullet.IsDespawning).IsTrue();
		}
		finally
		{
			arena.Free();
		}
	}

	[TestCase]
	public async Task BulletSplit_PassesBulletCountToEmitContext()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var arena = new Node2D();
		tree.Root.AddChild(arena);

		try
		{
			var prefab = GD.Load<PackedScene>(NormalBulletPath);
			var splitBulletPrefab = GD.Load<PackedScene>(SplitBulletPath);
			var recorder = new RecordingEmit();
			var split = new BulletSplit(3, recorder, new NormalBulletEmitInfo(splitBulletPrefab, 0.5f));
			var bullet = prefab.Instantiate<NormalBullet>();
			bullet.Position = new Vector2(12f, 34f);
			arena.AddChild(bullet);
			bullet.Velocity = new Vector2(400f, 0f);

			split.OnCollisionEntered(bullet, bullet, arena);
			// 同一枚子弹只安排一次分裂。
			split.OnCollisionEntered(bullet, bullet, arena);

			// 物理回调期间不能入树：分裂弹的 Emit 延迟到帧末才调用。
			AssertThat(recorder.Calls.Count).IsEqual(0);

			await WaitForDeferredWork(tree);

			// 一次 Emit 调用传入数量与基准状态，不在 BulletSplit 里逐发算方向。
			AssertThat(recorder.Calls.Count).IsEqual(1);
			var splitBulletInfo = recorder.Calls[0].BulletEmitInfo;
			AssertThat(ReferenceEquals(splitBulletInfo.BulletPrefab, splitBulletPrefab)).IsTrue();
			AssertThat(splitBulletInfo.SpeedScale).IsEqualApprox(0.5f, 0.001f);

			var emitInfo = recorder.Calls[0].EmitInfo;
			AssertThat(emitInfo is BulletSplitEmitInfo).IsTrue();
			AssertThat(emitInfo.BulletCount).IsEqual(3);
			AssertThat(ReferenceEquals(emitInfo.Parent, arena)).IsTrue();
			AssertThat(emitInfo.Position.X).IsEqualApprox(12f, 0.001f);
			AssertThat(emitInfo.Position.Y).IsEqualApprox(34f, 0.001f);
			AssertThat(emitInfo.Speed.X).IsEqualApprox(400f, 0.01f);
			AssertThat(emitInfo.Speed.Y).IsEqualApprox(0f, 0.01f);
			// 子弹没有外部容器，因此不继承原子弹自身的容器。
			AssertThat(emitInfo.InheritedContainers.Length).IsEqual(0);
		}
		finally
		{
			arena.Free();
		}
	}

	[TestCase]
	public void NormalEmit_ControlsShapeFromBulletCount()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var parent = new Node2D();
		tree.Root.AddChild(parent);

		try
		{
			var prefab = GD.Load<PackedScene>(NormalBulletPath);
			var bulletEmitInfo = new NormalBulletEmitInfo(prefab, 0.5f);
			var emitInfo = new BulletSplitEmitInfo(
				parent,
				new Vector2(12f, 34f),
				new Vector2(400f, 0f),
				Array.Empty<IModifierContainer>(),
				3);

			// 形状由 Emit 决定：NormalEmit 按 BulletCount 与自身张角生成对称扇形。
			new NormalEmit(60f).OnEmit(bulletEmitInfo, emitInfo);

			var bullets = parent.GetChildren().OfType<NormalBullet>().ToArray();
			AssertThat(bullets.Length).IsEqual(3);
			for (var i = 0; i < bullets.Length; i++)
			{
				// 400 × 0.5 = 200；方向绕 +X 轴 -30° / 0° / +30°。
				var expectedDirection = Vector2.Right.Rotated(Mathf.DegToRad(-30f + 30f * i));
				AssertThat(bullets[i].Velocity.X).IsEqualApprox(expectedDirection.X * 200f, 0.001f);
				AssertThat(bullets[i].Velocity.Y).IsEqualApprox(expectedDirection.Y * 200f, 0.001f);
				AssertThat(bullets[i].GlobalPosition.X).IsEqualApprox(12f, 0.001f);
				AssertThat(bullets[i].GlobalPosition.Y).IsEqualApprox(34f, 0.001f);
			}
		}
		finally
		{
			parent.Free();
		}
	}

	[TestCase]
	public void NormalEmit_AppliesGenericEmitContext_AndInheritsContainers()
	{
		var tree = (SceneTree)Engine.GetMainLoop();
		var parent = new Node2D();
		parent.Position = new Vector2(100f, 50f);
		tree.Root.AddChild(parent);
		var inherited = new ModifierContainer();

		try
		{
			var prefab = GD.Load<PackedScene>(NormalBulletPath);
			var bulletEmitInfo = new NormalBulletEmitInfo(prefab, 0.5f);
			var emitInfo = new BulletSplitEmitInfo(
				parent,
				new Vector2(12f, 34f),
				new Vector2(400f, 0f),
				[inherited]);

			new NormalEmit().OnEmit(bulletEmitInfo, emitInfo);

			var spawned = parent.GetChildren().OfType<NormalBullet>().Single();
			// 400 × 0.5 = 200；位置用世界坐标，不随父节点偏移。
			AssertThat(spawned.Velocity.X).IsEqualApprox(200f, 0.001f);
			AssertThat(spawned.Velocity.Y).IsEqualApprox(0f, 0.001f);
			AssertThat(spawned.GlobalPosition.X).IsEqualApprox(12f, 0.001f);
			AssertThat(spawned.GlobalPosition.Y).IsEqualApprox(34f, 0.001f);
			AssertThat(spawned.ModifierContainerSet.GetModifierContainers().Contains(inherited)).IsTrue();
		}
		finally
		{
			parent.Free();
		}
	}

	static EnemyBase[] SpawnEnemies(Node arena, int count)
	{
		var scene = GD.Load<PackedScene>(EnemyPath);
		var enemies = new EnemyBase[count];
		for (var i = 0; i < count; i++)
		{
			enemies[i] = scene.Instantiate<EnemyBase>();
			enemies[i].Position = new Vector2(i * 80f, 0f);
			arena.AddChild(enemies[i]);
		}

		return enemies;
	}

	static NormalBullet SpawnPiercingBullet(Node arena, PackedScene bulletScene, PackedScene splitBulletPrefab)
	{
		var bullet = bulletScene.Instantiate<NormalBullet>();
		// 避开敌人受击盒，防止真实物理步进把测试生成的分裂弹提前命中销毁。
		bullet.Position = new Vector2(0f, 500f);
		arena.AddChild(bullet);
		// 直接实例化子弹不经过玩家容器继承；计数与比较必须成对补齐，避免重复计数。
		bullet.ModifierContainer.AddModifier<BulletCollisionResponse>(new BulletHitResponse());
		bullet.ModifierContainer.AddModifier<BulletHit>(new BulletHitCounter());
		bullet.ModifierContainer.AddModifier<BulletHit>(new BulletPierce(2, 0.25f));
		ReplaceSplit(bullet, splitBulletPrefab, count: 3, speedScale: 1f);
		return bullet;
	}

	static void ReplaceSplit(NormalBullet bullet, PackedScene splitBulletPrefab, int count, float speedScale)
	{
		RemoveSplits(bullet);

		bullet.ModifierContainer.AddModifier<BulletCollisionResponse>(
			new BulletSplit(count, new NormalEmit(60f), new NormalBulletEmitInfo(splitBulletPrefab, speedScale)));
	}

	static void RemoveSplits(NormalBullet bullet)
	{
		foreach (var existing in bullet.ModifierContainer.GetComponents<BulletCollisionResponse>().OfType<BulletSplit>().ToArray())
			bullet.ModifierContainer.RemoveModifier<BulletCollisionResponse>(existing);
	}

	static async Task WaitForDeferredWork(SceneTree tree)
	{
		// ProcessFrame 在帧开始前发出；等到下一帧才能确保 QueueFree 与 CallDeferred 已处理。
		await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
		await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
	}

	static void AddPreset(ModifierContainer container, string path)
	{
		var preset = GD.Load<ModifierContainerConfig>(path)
			?? throw new InvalidOperationException($"无法加载词条预设：{path}");
		preset.AddRangeTo(container);
	}

	sealed class RecordingEmit : Emit
	{
		public List<(BulletEmitInfo BulletEmitInfo, EmitInfo EmitInfo)> Calls { get; } = new();

		public override void OnEmit(BulletEmitInfo bulletEmitInfo, EmitInfo emitInfo)
		{
			Calls.Add((bulletEmitInfo, emitInfo));
		}
	}
}
