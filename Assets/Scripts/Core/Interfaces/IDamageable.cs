using UnityEngine;

namespace ZombieWar.Core
{
    /// <summary>
    /// Bất kỳ đối tượng nào nhận sát thương (Zombie, thùng nổ, vật cản phá hủy được...)
    /// implement interface này. Bullet/Bomb chỉ cần gọi TakeDamage(), không cần biết
    /// đối tượng cụ thể là loại gì -> dễ mở rộng thêm loại enemy/vật thể mới sau này.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal);
        bool IsDead { get; }
    }
}

