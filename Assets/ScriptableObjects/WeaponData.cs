using UnityEngine;

namespace ZombieWar.Weapons
{
    [CreateAssetMenu(menuName = "ZombieWar/Weapon Data", fileName = "WeaponData_")]
    public class WeaponData : ScriptableObject
    {
        [Header("Info")]
        public string weaponName = "Rifle";

        [Header("Stats")]
        public float damage = 15f;
        [Tooltip("Số phát bắn mỗi giây")]
        public float fireRate = 6f;
        public float bulletSpeed = 40f;
        public float range = 50f;
        public int magazineSize = 30;
        public float reloadTime = 1.5f;

        [Header("Prefabs & FX")]
        public GameObject bulletPrefab;
        public ParticleSystem muzzleFlashPrefab;
        public AudioClip fireSound;
        public AudioClip reloadSound;

        [Header("Recoil (hiệu ứng súng giật)")]
        public float recoilAngle = 2f;
        public float recoilRecoverySpeed = 8f;
    }
}