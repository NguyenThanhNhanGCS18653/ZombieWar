using UnityEngine;
using ZombieWar.Core;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float _current;
    public bool IsDead { get; private set; }

    private void Awake() => _current = maxHealth;

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (IsDead) return;
        _current -= amount;
        Debug.Log($"Player nhận {amount} damage, còn {_current} HP");
        if (_current <= 0f) IsDead = true;
    }
}
