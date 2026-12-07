[GlobalClass]
public abstract partial class Hitbox : Area2D
{
    IHitSender? hitSender;
    IModifierContainer? container;
    public IHitSender HitSender => hitSender!;
    public IModifierContainer Container => container!;
    public virtual void Setup(IHitSender _hitSender, IModifierContainer? _container = null)
    {
        hitSender = _hitSender;
        container = _container;

        BodyEntered += OnCollisionEntered;
        BodyExited += OnCollisionExited;
        AreaEntered += OnCollisionEntered;
        AreaExited += OnCollisionExited;
    }

    public virtual void OnCollisionEntered(Node node)
    {
    }

    public virtual void OnCollisionExited(Node node)
    {
    }
}
