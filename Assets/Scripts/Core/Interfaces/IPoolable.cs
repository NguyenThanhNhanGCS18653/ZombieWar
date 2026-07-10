namespace ZombieWar.Core
{
    /// <summary>
    /// Object nào cần reset trạng thái khi được PoolManager tái sử dụng
    /// (ví dụ Bullet reset velocity, Zombie reset HP) thì implement interface này.
    /// PoolManager sẽ tự gọi OnSpawn()/OnDespawn() nếu object có component implement nó.
    /// </summary>
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }
}
