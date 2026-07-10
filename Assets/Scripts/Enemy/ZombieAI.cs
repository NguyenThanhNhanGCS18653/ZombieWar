using UnityEngine;
using UnityEngine.AI;
using ZombieWar.Core;

namespace ZombieWar.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(ZombieHealth))]
    public class ZombieAI : MonoBehaviour
    {
        public enum ZombieState { Chase, Attack, Dead }

        [SerializeField] private ZombieData zombieData;
        [SerializeField] private Transform target; // thường là Player, có thể set tay hoặc tự tìm theo Tag

        public ZombieState CurrentState { get; private set; } = ZombieState.Chase;

        // Event cho ZombieBase lắng nghe để trigger animation tương ứng
        public System.Action OnAttackPerformed;

        private NavMeshAgent _agent;
        private ZombieHealth _health;
        private float _attackTimer;
        private IDamageable _targetDamageable;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<ZombieHealth>();
        }

        private void OnEnable()
        {
            _health.OnDeath += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDeath -= HandleDeath;
        }

        private void Start()
        {
            ApplyDataToAgent();
            AcquireTargetIfNeeded();
        }

        public void SetData(ZombieData data)
        {
            zombieData = data;
            ApplyDataToAgent();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            _targetDamageable = target != null ? target.GetComponentInParent<IDamageable>() : null;
        }

        private void ApplyDataToAgent()
        {
            if (zombieData == null || _agent == null) return;
            _agent.speed = zombieData.moveSpeed;
        }

        private void AcquireTargetIfNeeded()
        {
            if (target != null)
            {
                _targetDamageable = target.GetComponentInParent<IDamageable>();
                return;
            }

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                SetTarget(playerObj.transform);
            }
        }

        private void Update()
        {
            if (CurrentState == ZombieState.Dead) return;
            if (target == null) return;

            switch (CurrentState)
            {
                case ZombieState.Chase:
                    HandleChase();
                    break;
                case ZombieState.Attack:
                    HandleAttack();
                    break;
            }
        }

        private void HandleChase()
        {
            if (!_agent.enabled) return;

            _agent.isStopped = false;
            _agent.SetDestination(target.position);

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance <= zombieData.attackRange)
            {
                CurrentState = ZombieState.Attack;
            }
        }

        private void HandleAttack()
        {
            if (_agent.enabled) _agent.isStopped = true;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > zombieData.attackRange)
            {
                CurrentState = ZombieState.Chase;
                return;
            }

            // Quay mặt về phía player khi tấn công
            Vector3 lookDir = (target.position - transform.position);
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), 10f * Time.deltaTime);
            }

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                PerformAttack();
                _attackTimer = zombieData.attackCooldown;
            }
        }

        private void PerformAttack()
        {
            _targetDamageable?.TakeDamage(zombieData.attackDamage, transform.position, transform.forward);
            OnAttackPerformed?.Invoke();
        }

        private void HandleDeath()
        {
            CurrentState = ZombieState.Dead;
            if (_agent != null && _agent.enabled)
            {
                _agent.isStopped = true;
                _agent.enabled = false; // tắt hẳn agent để xác zombie không bị NavMesh đẩy khi nằm chồng lên nhau
            }
        }

        /// <summary>Gọi lại khi Zombie được Pool tái sử dụng (từ ZombieBase.OnSpawn).</summary>
        public void ResetState()
        {
            CurrentState = ZombieState.Chase;
            _attackTimer = 0f;
            if (_agent != null)
            {
                _agent.enabled = true;
                _agent.isStopped = false;
            }
            AcquireTargetIfNeeded();
        }
    }
}