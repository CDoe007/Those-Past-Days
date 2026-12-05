using Core.ComponentModel.Modifier;

public interface IBulletCollisionResponse : IModifier
{
    void OnCollisionEntered(Node node);
    void OnCollisionExited(Node node);
    void OnCollisionUpdate(Node node, double delta);
}