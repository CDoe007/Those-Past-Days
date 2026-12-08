using System.Diagnostics;
using Core.ComponentModel;

/// <summary>
/// 敌人的接触攻击盒：把固定伤害与随时间衰减的击退交给玩家受击盒。
/// </summary>
[GlobalClass]
public partial class EnemyHitbox : Hitbox, IHitSender
{
    [Export] double damage = 1.0;
    [Export] Vector2 knockbackForce = new(220f, -120f);
    [Export] float knockbackDuration = 0.3f;

    Node2D? owner;
    readonly HashSet<ulong> hitTargets = new();

    public override void _Ready()
    {
        owner = GetParent<Node2D>();
        Setup(this);
    }

    public override void OnCollisionEntered(Node node)
    {
        if (node is not Hurtbox hurtbox || hurtbox.HitReceiver is not { } receiver)
            return;

        OnHitSend(receiver);
    }

    public override void OnCollisionExited(Node node)
    {
        if (node is Hurtbox hurtbox && hurtbox.HitReceiver is Node receiver && GodotObject.IsInstanceValid(receiver))
            hitTargets.Remove(receiver.GetInstanceId());
    }

    /// <summary>
    /// 接触攻击只造成玩家侧伤害：与玩家的 <see cref="PlayerTakeDamageManager"/> 成对。
    /// </summary>
    public void OnHitSend(IHitReceiver receiver)
    {
        if (receiver is not Node target || !GodotObject.IsInstanceValid(target) || !hitTargets.Add(target.GetInstanceId()))
            return;

        var hitInfo = new ComponentContainer<IHitInfo>();
        hitInfo.AddComponent(new DamageInfoForPlayer(damage));
        hitInfo.AddComponent(CreateKnockbackInfo(GetReceiverPosition(receiver, target)));
        receiver.OnHitReceive(hitInfo);
    }

    KnockbackInfoForPlayer CreateKnockbackInfo(Vector2 receiverPosition)
    {
        var ownerPosition = owner?.GlobalPosition ?? GlobalPosition;
        float direction = Mathf.Sign(receiverPosition.X - ownerPosition.X);
        if (Mathf.IsZeroApprox(direction))
            direction = 1.0f;

        var force = direction * knockbackForce;
        var duration = Mathf.Max(0.0f, knockbackDuration);

        return new KnockbackInfoForPlayer(
            duration,
            elapsed => !force.IsZeroApprox() && elapsed < duration,
            elapsed =>
            {
                if (force.IsZeroApprox() || elapsed >= duration)
                    return Vector2.Zero;

                var progress = Mathf.Clamp((float)(elapsed / duration), 0.0f, 1.0f);
                return force * (1.0f - progress);
            });
    }

    static Vector2 GetReceiverPosition(IHitReceiver receiver, Node target)
    {
        foreach (var receiverInfo in receiver.GetHitReceiverInfo().GetComponents())
        {
            if (receiverInfo is PositionInfo positionInfo)
                return new Vector2(positionInfo.X, positionInfo.Y);
        }

        return target is Node2D node2D ? node2D.GlobalPosition : Vector2.Zero;
    }
}
