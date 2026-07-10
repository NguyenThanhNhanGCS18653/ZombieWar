using UnityEngine;
using ZombieWar.Core;

namespace ZombieWar.Weapons
{
    // <summary>
    /// Gắn vào prefab đạn. Bullet không tự biết mình bắn trúng Zombie hay vật gì -
    /// chỉ cần đối tượng va chạm có component implement IDamageable là gây sát thương.
    /// Cấu hình Rigidbody (Is Kinematic = true, Use Gravity = false) + Collider (Is Trigger = true) trên prefab.
    /// </summary>

    [RequireComponent(typeof(Collider))]
    public class Bullet : MonoBehaviour, IPoolable
    {
        [SerializeField] private float lifeTimeIfNoHit = 3f;
        [SerializeField] private LayerMask hittableLayers = ~0; // mặc định va chạm mọi layer, có thể giới hạn lại trong Inspector

        private float _damage;
        private float _speed;
        private float _traveledDistance;
        private float _maxRange;
        private float _timer;
        private bool _isActive;

        public void Init(float damage, float speed, float maxRange)
        {
            _damage = damage;
            _speed = speed;
            _maxRange = maxRange;
            _traveledDistance = 0f;
            _timer = 0f;
            _isActive = true;
        }

        private void Update()
        {
            if (!_isActive) return;

            float step = _speed * Time.deltaTime;
            transform.position += transform.forward * step;
            _traveledDistance += step;

            _timer += Time.deltaTime;

            if (_traveledDistance >= _maxRange || _timer >= lifeTimeIfNoHit)
            {
                ReturnToPool();
            }
        }

        private void HandleHit(Collider other, Vector3 hitPoint, Vector3 hitNormal)
        {
            Debug.Log($"Bullet hit: {other.name}, IDamageable = {other.GetComponentInParent<IDamageable>() != null}");
            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null && !damageable.IsDead)
            {
                damageable.TakeDamage(_damage, hitPoint, hitNormal);
            }

            // Va vào bất cứ thứ gì có collider (kể cả tường, vật cản) đều dừng đạn lại
            ReturnToPool();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isActive) return;
            if ((hittableLayers.value & (1 << other.gameObject.layer)) == 0) return;

            Vector3 hitPoint = other.ClosestPoint(transform.position);
            Vector3 hitNormal = (transform.position - hitPoint).normalized;
            HandleHit(other, hitPoint, hitNormal);
        }

        private void ReturnToPool()
        {
            _isActive = false;
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Release(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // IPoolable
        public void OnSpawn()
        {
            _isActive = true;
        }

        public void OnDespawn()
        {
            _isActive = false;
        }
    }
}