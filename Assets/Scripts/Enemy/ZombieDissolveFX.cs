using System.Collections;
using UnityEngine;
using ZombieWar.Core;

namespace ZombieWar.Enemy
{
    [RequireComponent(typeof(ZombieHealth))]
    public class ZombieDissolveFX : MonoBehaviour
    {
        [SerializeField] private ZombieData zombieData;
        [SerializeField] private Renderer[] renderers; // kéo hết renderer của model vào (thường có nhiều submesh)
        [SerializeField] private AudioSource audioSource;

        private static readonly int DissolveAmountProp = Shader.PropertyToID("_DissolveAmount");
        private static readonly int HitFlashProp = Shader.PropertyToID("_HitFlash"); // tùy chọn, nếu shader hỗ trợ flash trắng lúc trúng đạn

        private ZombieHealth _health;
        private MaterialPropertyBlock _propBlock;
        private Coroutine _dissolveCoroutine;
        private Coroutine _hitFlashCoroutine;

        // Báo cho ZombieBase biết lúc nào hiệu ứng chết xong -> có thể trả về Pool
        public System.Action OnDeathFXComplete;

        private void Awake()
        {
            _health = GetComponent<ZombieHealth>();
            _propBlock = new MaterialPropertyBlock();

            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>();
            }
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleDamaged;
            _health.OnDeath += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDamaged -= HandleDamaged;
            _health.OnDeath -= HandleDeath;
        }

        public void SetData(ZombieData data) => zombieData = data;

        private void HandleDamaged(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            SpawnHitEffect(hitPoint, hitNormal);
            PlayHitSound();

            if (_hitFlashCoroutine != null) StopCoroutine(_hitFlashCoroutine);
            _hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        private void HandleDeath()
        {
            PlayDeathSound();

            if (_dissolveCoroutine != null) StopCoroutine(_dissolveCoroutine);
            _dissolveCoroutine = StartCoroutine(DissolveRoutine());
        }

        private void SpawnHitEffect(Vector3 hitPoint, Vector3 hitNormal)
        {
            if (zombieData == null || zombieData.hitEffectPrefab == null) return;

            Quaternion rot = Quaternion.LookRotation(hitNormal.sqrMagnitude > 0.01f ? hitNormal : Vector3.up);

            if (PoolManager.Instance != null)
            {
                GameObject fx = PoolManager.Instance.Get(zombieData.hitEffectPrefab, hitPoint, rot);
                StartCoroutine(ReleaseHitEffectAfterDelay(fx, 1.5f));
            }
            else
            {
                Instantiate(zombieData.hitEffectPrefab, hitPoint, rot);
            }
        }

        private IEnumerator ReleaseHitEffectAfterDelay(GameObject fx, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (PoolManager.Instance != null) PoolManager.Instance.Release(fx);
        }

        private void PlayHitSound()
        {
            if (audioSource != null && zombieData != null && zombieData.hitSound != null)
            {
                audioSource.PlayOneShot(zombieData.hitSound);
            }
        }

        private void PlayDeathSound()
        {
            if (audioSource != null && zombieData != null && zombieData.deathSound != null)
            {
                audioSource.PlayOneShot(zombieData.deathSound);
            }
        }

        /// <summary>Nháy trắng nhanh lúc trúng đạn (nếu shader hỗ trợ _HitFlash), báo hiệu rõ ràng bị bắn trúng.</summary>
        private IEnumerator HitFlashRoutine()
        {
            SetFloatOnAllRenderers(HitFlashProp, 1f);
            yield return new WaitForSeconds(0.08f);
            SetFloatOnAllRenderers(HitFlashProp, 0f);
        }

        /// <summary>Tăng dần _DissolveAmount 0->1 để zombie "tan biến" theo shader, sau đó báo hoàn tất.</summary>
        private IEnumerator DissolveRoutine()
        {
            float duration = zombieData != null ? zombieData.deathDissolveDuration : 1.5f;
            float elapsed = 0f;

            // Có thể delay 1 chút trước khi bắt đầu dissolve nếu muốn chờ animation "chết ngã xuống" trước
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                SetFloatOnAllRenderers(DissolveAmountProp, t);
                yield return null;
            }

            OnDeathFXComplete?.Invoke();
        }

        private void SetFloatOnAllRenderers(int propId, float value)
        {
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_propBlock);
                _propBlock.SetFloat(propId, value);
                r.SetPropertyBlock(_propBlock);
            }
        }

        /// <summary>Reset visual về trạng thái ban đầu khi zombie được Pool tái sử dụng.</summary>
        public void ResetVisual()
        {
            SetFloatOnAllRenderers(DissolveAmountProp, 0f);
            SetFloatOnAllRenderers(HitFlashProp, 0f);
        }
    }
}
