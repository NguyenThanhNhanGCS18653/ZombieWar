using UnityEngine;

public class GameplayInterface
{
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal);
        bool IsDead { get; }
    }

    public interface IWeapon
    {
        void Fire();
        void Reload();
        WeaponData Data { get; }
    }

    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }
}
