using UnityEngine;
using ZombieWar.Core;

namespace ZombieWar.Enemy
{
    public class ZombieHealth : MonoBehaviour, IDamageable, IPoolable
    {
        [SerializeField] private ZombieData zombieData;

        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        // Event cho ZombieAI (dừng di chuyển), ZombieBase (trigger animation), ZombieDissolveFX (hiệu ứng)
        public System.Action<float, Vector3, Vector3> OnDamaged; // amount, hitPoint, hitNormal
        public System.Action OnDeath;

        private void Awake()
        {
            InitHealth();
        }

        private void InitHealth()
        {
            if (zombieData != null)
            {
                CurrentHealth = zombieData.maxHealth;
            }
            IsDead = false;
        }

        public void SetData(ZombieData data)
        {
            zombieData = data;
            InitHealth();
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (IsDead) return;

            CurrentHealth -= amount;
            OnDamaged?.Invoke(amount, hitPoint, hitNormal);

            if (CurrentHealth <= 0f)
            {
                Die();
            }
        }

        private void Die()
        {
            if (IsDead) return;
            IsDead = true;
            OnDeath?.Invoke();
        }

        // IPoolable - reset máu mỗi lần Zombie được lấy ra từ Pool để dùng lại
        public void OnSpawn()
        {
            InitHealth();
        }

        public void OnDespawn()
        {
            // Không cần làm gì thêm - InitHealth() sẽ chạy lại ở OnSpawn() lần sau
        }
    }
}