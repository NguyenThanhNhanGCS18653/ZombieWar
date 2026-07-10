namespace ZombieWar.Weapons
{
    public interface IWeapon
    {
        void Fire();
        void Reload();
        WeaponData Data { get; }
        bool IsReloading { get; }
        int CurrentAmmo { get; }
    }
}

