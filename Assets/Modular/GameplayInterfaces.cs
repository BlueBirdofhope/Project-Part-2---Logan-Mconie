using UnityEngine;

public interface IDamageable
{
    void TakeDamage();
}

public interface IInteractable
{
    bool Interact(GameObject actor);
}
