using Core.AttributeSet;
using Core.Modifier;
using GdUnit4;
using static GdUnit4.Assertions;

#pragma warning disable GdUnit0501 // 只用到纯托管结构体 Vector2，不访问 Godot 运行时。

namespace ThosePastDays.Tests;

/// <summary>
/// 首批战斗词条的纯逻辑测试：属性计算、叠加与穿透账本的状态归属。
/// </summary>
[TestSuite]
public class BulletModifierTest
{
	[TestCase]
	public void BulletSpeedUp_ScalesPlayerBulletSpeed()
	{
		var player = new TestContainerNode();
		var attributes = new AttributeSet();
		((IModifierContainerNode)attributes).AddChild(player);
		var speed = attributes.AddValue(new BulletSpeed(500f));
		player.ModifierContainer.AddModifier<ModifierCalculate<BulletSpeed>>(new BulletSpeedUp(0.15f));

		AssertThat(speed.CurrentValue.Value).IsEqualApprox(575f, 0.001f);
	}

	[TestCase]
	public void HeavyAndGale_StackSpeedAndKeepDamageInItsOwnBucket()
	{
		var player = new TestContainerNode();
		var playerAttributes = new AttributeSet();
		((IModifierContainerNode)playerAttributes).AddChild(player);
		var speed = playerAttributes.AddValue(new BulletSpeed(500f));

		var bullet = new TestContainerNode();
		((IModifierContainerNode)bullet).AddChild(player);
		var bulletAttributes = new AttributeSet();
		((IModifierContainerNode)bulletAttributes).AddChild(bullet);
		var damage = bulletAttributes.AddValue(new Damage(10f));
		var knockback = bulletAttributes.AddValue(new Knockback(180f));

		// 重弹：同一玩家容器里放伤害与减速两条修饰；再叠疾风弹与击退。
		player.ModifierContainer.AddModifier<ModifierCalculate<Damage>>(new DamageUp(0.25f));
		player.ModifierContainer.AddModifier<ModifierCalculate<BulletSpeed>>(new BulletSpeedUp(-0.10f));
		player.ModifierContainer.AddModifier<ModifierCalculate<BulletSpeed>>(new BulletSpeedUp(0.15f));
		player.ModifierContainer.AddModifier<ModifierCalculate<Knockback>>(new KnockbackUp(180f));

		AssertThat(speed.CurrentValue.Value).IsEqualApprox(517.5f, 0.001f);
		AssertThat(damage.CurrentValue.Value).IsEqualApprox(12.5f, 0.001f);
		AssertThat(knockback.CurrentValue.Value).IsEqualApprox(360f, 0.001f);
	}

	[TestCase]
	public void HitCounter_CountsHitsPerBullet_AndRunsBeforePierceCompare()
	{
		var counter = new BulletHitCounter();
		var pierce = new BulletPierce(2, 0.25f);
		var bullet = new FakeBullet();
		var otherBullet = new FakeBullet();
		var damage = new DamageInfo(10f, Vector2.Zero, Vector2.Right, bullet);

		AssertThat(counter.Priority < pierce.Priority).IsTrue();
		AssertThat(bullet.Attributes.Contains<BulletHitCount>()).IsFalse();

		counter.OnHit(bullet, null!, ref damage);
		counter.OnHit(bullet, null!, ref damage);

		AssertThat(bullet.Attributes.GetValue<BulletHitCount>().BaseValue.Count).IsEqual(2);
		// 计数写在每颗子弹自己的黑板里，新子弹从零开始。
		AssertThat(otherBullet.Attributes.Contains<BulletHitCount>()).IsFalse();
	}

	[TestCase]
	public void Pierce_ComparesHitCount_AndDespawnsAfterLastAllowedHit()
	{
		var counter = new BulletHitCounter();
		var pierce = new BulletPierce(2, 0.25f);
		var otherPierce = new BulletPierce(1, 0.5f);
		var bullet = new FakeBullet();
		var damage = new DamageInfo(10f, Vector2.Zero, Vector2.Right, bullet);
		counter.OnHit(bullet, null!, ref damage);
		pierce.OnHit(bullet, null!, ref damage);

		// 第一次命中不衰减，也未到上限。
		AssertThat(damage.Amount).IsEqualApprox(10f, 0.001f);
		AssertThat(bullet.IsDespawning).IsFalse();

		damage = new DamageInfo(10f, Vector2.Zero, Vector2.Right, bullet);
		counter.OnHit(bullet, null!, ref damage);
		pierce.OnHit(bullet, null!, ref damage);

		AssertThat(damage.Amount).IsEqualApprox(7.5f, 0.001f);
		AssertThat(bullet.IsDespawning).IsTrue();
		AssertThat(bullet.Attributes.GetValue<BulletHitCount>().BaseValue.Count).IsEqual(2);

		// 换一颗子弹后从零开始；穿透次数为 1 时首击不衰减但立即销毁。
		var freshBullet = new FakeBullet();
		var otherDamage = new DamageInfo(10f, Vector2.Zero, Vector2.Right, freshBullet);
		counter.OnHit(freshBullet, null!, ref otherDamage);
		otherPierce.OnHit(freshBullet, null!, ref otherDamage);

		AssertThat(otherDamage.Amount).IsEqualApprox(10f, 0.001f);
		AssertThat(freshBullet.IsDespawning).IsTrue();
		AssertThat(freshBullet.Attributes.GetValue<BulletHitCount>().BaseValue.Count).IsEqual(1);
	}

	[TestCase]
	public void Pierce_WithoutHitCounter_DoesNothing()
	{
		var bullet = new FakeBullet();
		var pierce = new BulletPierce(1, 0.25f);
		var damage = new DamageInfo(10f, Vector2.Zero, Vector2.Right, bullet);

		pierce.OnHit(bullet, null!, ref damage);

		// 与 BulletLifetimeCompare 单独挂载不超时同理：没有计数词条写黑板时比较词条无从判断。
		AssertThat(damage.Amount).IsEqualApprox(10f, 0.001f);
		AssertThat(bullet.IsDespawning).IsFalse();
	}

	sealed class TestContainerNode : IModifierContainerNode
	{
		public ModifierContainer ModifierContainer { get; } = new();

		public ModifierContainerSet ModifierContainerSet { get; }

		public TestContainerNode()
		{
			ModifierContainerSet = new ModifierContainerSet(ModifierContainer);
		}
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
