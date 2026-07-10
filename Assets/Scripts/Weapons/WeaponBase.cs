using UnityEngine;
using ZombieWar.Core;

namespace ZombieWar.Weapons
{
    /// <summary>
    /// Logic bắn súng dùng chung cho mọi loại súng (súng thứ 2 sau này chỉ cần đổi WeaponData,
    /// không cần viết class riêng, trừ khi có hành vi đặc biệt như shotgun bắn nhiều tia).
    /// Gắn vào 1 điểm bắn (thường là empty GameObject "FirePoint" đặt ở đầu nòng súng, con của Player).
    /// </summary>
    
    public class WeaponBase : MonoBehaviour, IWeapon
    {
        [Header("Config")]
        [SerializeField] private WeaponData weaponData;
        [SerializeField] private Transform firePoint;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;

        public WeaponData Data => weaponData;
        public bool IsReloading { get; private set; }
        public int CurrentAmmo { get; private set; }

        // Event để PlayerAnimatorController / UI HUD lắng nghe mà không cần reference cứng ngược lại
        public System.Action OnFired;
        public System.Action OnReloadStart;
        public System.Action OnReloadEnd;

        private float _fireCooldown;
        private float _reloadTimer;
        private Quaternion _initialLocalRotation;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (firePoint == null) firePoint = transform;

            CurrentAmmo = weaponData.magazineSize;
            _initialLocalRotation = firePoint.localRotation;
        }

        private void Update()
        {
            if (_fireCooldown > 0f) _fireCooldown -= Time.deltaTime;

            HandleReloadTimer();
            RecoverRecoil();
        }

        public void Fire()
        {
            if (IsReloading) return;

            if (CurrentAmmo <= 0)
            {
                Reload();
                return;
            }

            if (_fireCooldown > 0f) return;

            _fireCooldown = 1f / weaponData.fireRate;
            CurrentAmmo--;

            SpawnBullet();
            PlayMuzzleFlash();
            PlayFireSound();
            ApplyRecoil();

            OnFired?.Invoke();
        }

        public void Reload()
        {
            if (IsReloading || CurrentAmmo >= weaponData.magazineSize) return;

            IsReloading = true;
            _reloadTimer = weaponData.reloadTime;

            if (weaponData.reloadSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(weaponData.reloadSound);
            }

            OnReloadStart?.Invoke();
        }

        private void HandleReloadTimer()
        {
            if (!IsReloading) return;

            _reloadTimer -= Time.deltaTime;
            if (_reloadTimer <= 0f)
            {
                CurrentAmmo = weaponData.magazineSize;
                IsReloading = false;
                OnReloadEnd?.Invoke();
            }
        }

        private void SpawnBullet()
        {
            if (weaponData.bulletPrefab == null || PoolManager.Instance == null) return;

            GameObject bulletObj = PoolManager.Instance.Get(
                weaponData.bulletPrefab,
                firePoint.position,
                firePoint.rotation);

            Bullet bullet = bulletObj.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.Init(weaponData.damage, weaponData.bulletSpeed, weaponData.range);
            }
        }

        private void PlayMuzzleFlash()
        {
            if (weaponData.muzzleFlashPrefab == null) return;

            // Muzzle flash cũng nên pool nếu bắn liên tục (rate cao) - dùng chung PoolManager
            if (PoolManager.Instance != null)
            {
                GameObject fx = PoolManager.Instance.Get(
                    weaponData.muzzleFlashPrefab.gameObject,
                    firePoint.position,
                    firePoint.rotation);

                if (fx.TryGetComponent(out ParticleSystem ps))
                {
                    ps.Play();
                    StartCoroutine(ReleaseAfterDuration(fx, ps.main.duration));
                }
            }
        }

        private System.Collections.IEnumerator ReleaseAfterDuration(GameObject fx, float duration)
        {
            yield return new WaitForSeconds(duration);
            PoolManager.Instance.Release(fx);
        }

        private void PlayFireSound()
        {
            if (weaponData.fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(weaponData.fireSound);
            }
        }

        private void ApplyRecoil()
        {
            // Hiệu ứng giật đơn giản: xoay firePoint lên một chút, tự hồi phục ở Update qua RecoverRecoil()
            firePoint.localRotation *= Quaternion.Euler(-weaponData.recoilAngle, 0f, 0f);
        }

        private void RecoverRecoil()
        {
            firePoint.localRotation = Quaternion.Slerp(
                firePoint.localRotation,
                _initialLocalRotation,
                weaponData.recoilRecoverySpeed * Time.deltaTime);
        }
    }
}