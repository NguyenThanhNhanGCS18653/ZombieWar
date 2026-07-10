using UnityEngine;
using ZombieWar.Core;

namespace ZombieWar.Enemy
{
    /// <summary>
    /// Class điều phối trung tâm của 1 con Zombie: gắn kết ZombieHealth + ZombieAI + ZombieDissolveFX
    /// + Animator lại với nhau, và là nơi duy nhất quyết định lúc nào trả xác zombie về Pool.
    /// Các script con (Health/AI/FX) không biết gì về nhau trực tiếp, chỉ giao tiếp qua ZombieBase
    /// bằng event -> dễ test riêng từng phần, dễ thay thế 1 phần mà không vỡ phần khác.
    ///
    /// MỞ RỘNG THÊM LOẠI ZOMBIE MỚI (ví dụ ZombieGiant khổng lồ ở Level 2):
    ///   Cách 1 (khuyên dùng cho bài test - đơn giản, đủ dùng): tạo prefab Zombie mới,
    ///     chỉ đổi ZombieData (HP/speed/damage cao hơn) + đổi model, dùng chung toàn bộ script
    ///     bên dưới. zombieData.scaleMultiplier tự áp dụng trong Awake().
    ///   Cách 2 (khi cần hành vi đặc biệt, ví dụ zombie khổng lồ có đòn AOE khi tấn công):
    ///     tạo "ZombieGiant : ZombieBase", override HandleAttackPerformed() để thêm damage AOE,
    ///     không cần sửa ZombieBase gốc.
    /// </summary>
    [RequireComponent(typeof(ZombieHealth))]
    [RequireComponent(typeof(ZombieAI))]
    [RequireComponent(typeof(ZombieDissolveFX))]
    public class ZombieBase : MonoBehaviour, IPoolable
    {
        [SerializeField] protected ZombieData zombieData;
        [SerializeField] protected Animator animator;

        protected ZombieHealth health;
        protected ZombieAI ai;
        protected ZombieDissolveFX dissolveFX;

        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int HitTrigger = Animator.StringToHash("Hit");
        private static readonly int DeathTrigger = Animator.StringToHash("Death");
        private static readonly int MoveSpeedParam = Animator.StringToHash("MoveSpeed");

        protected virtual void Awake()
        {
            health = GetComponent<ZombieHealth>();
            ai = GetComponent<ZombieAI>();
            dissolveFX = GetComponent<ZombieDissolveFX>();
            if (animator == null) animator = GetComponentInChildren<Animator>();

            ApplyScale();
        }

        protected virtual void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
            health.OnDeath += HandleDeath;
            ai.OnAttackPerformed += HandleAttackPerformed;
            dissolveFX.OnDeathFXComplete += HandleDeathFXComplete;
        }

        protected virtual void OnDisable()
        {
            health.OnDamaged -= HandleDamaged;
            health.OnDeath -= HandleDeath;
            ai.OnAttackPerformed -= HandleAttackPerformed;
            dissolveFX.OnDeathFXComplete -= HandleDeathFXComplete;
        }

        private void Update()
        {
            if (animator == null) return;
            var agent = ai.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null && agent.enabled)
            {
                animator.SetFloat(MoveSpeedParam, agent.velocity.magnitude);
            }
        }

        /// <summary>Gọi từ WaveSpawner lúc spawn để cấu hình loại zombie + target ngay từ đầu.</summary>
        public virtual void Setup(ZombieData data, Transform target)
        {
            zombieData = data;
            health.SetData(data);
            ai.SetData(data);
            ai.SetTarget(target);
            dissolveFX.SetData(data);
            ApplyScale();
        }

        private void ApplyScale()
        {
            if (zombieData != null && zombieData.scaleMultiplier > 0f)
            {
                transform.localScale = Vector3.one * zombieData.scaleMultiplier;
            }
        }

        protected virtual void HandleDamaged(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            animator?.SetTrigger(HitTrigger);
        }

        protected virtual void HandleAttackPerformed()
        {
            animator?.SetTrigger(AttackTrigger);
        }

        protected virtual void HandleDeath()
        {
            animator?.SetTrigger(DeathTrigger);
            // Không trả về Pool ngay - chờ ZombieDissolveFX chạy xong hiệu ứng (HandleDeathFXComplete)
        }

        private void HandleDeathFXComplete()
        {
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Release(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // IPoolable - được PoolManager gọi khi lấy/trả zombie này
        public virtual void OnSpawn()
        {
            ai.ResetState();
            dissolveFX.ResetVisual();
            animator?.Rebind(); // reset toàn bộ animator về trạng thái mặc định, tránh dính pose "Death" từ lần dùng trước
        }

        public virtual void OnDespawn()
        {
            // Health tự reset ở IPoolable.OnSpawn của chính nó (được PoolManager gọi cùng lúc)
        }
    }
}