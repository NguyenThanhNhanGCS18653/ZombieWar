using UnityEngine;

namespace ZombieWar.Enemy
{
    [CreateAssetMenu(menuName = "ZombieWar/Zombie Data", fileName = "ZombieData_")]
    public class ZombieData : ScriptableObject
    {
        [Header("Info")]
        public string zombieName = "Walker";

        [Header("Stats")]
        public float maxHealth = 100f;
        public float moveSpeed = 2.5f;
        public float attackDamage = 10f;
        public float attackRange = 1.5f;
        public float attackCooldown = 1.2f;
        public float detectionRange = 20f;

        [Header("Scale/Visual (dùng cho ZombieGiant sau này)")]
        public float scaleMultiplier = 1f;

        [Header("FX & Audio")]
        public GameObject hitEffectPrefab;
        public AudioClip hitSound;
        public AudioClip deathSound;
        public AudioClip growlSound;

        [Header("Death")]
        [Tooltip("Thời gian hiệu ứng dissolve trước khi trả xác zombie về Pool")]
        public float deathDissolveDuration = 1.5f;

        [Header("Reward (dùng cho sau này: điểm số, drop item...)")]
        public int scoreValue = 10;
    }
}