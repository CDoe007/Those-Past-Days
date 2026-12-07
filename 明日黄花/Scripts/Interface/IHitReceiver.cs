using Core.ComponentModel;

public interface IHitReceiver
{
    ComponentContainer<IHitResult> OnHitReceive(ComponentContainer<IHitInfo> hitInfo);
    ComponentContainer<IHitReceiverInfo> GetHitReceiverInfo();
}
