using UnityEngine;

[CreateAssetMenu(menuName = "Game/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float damage;
    public float fireRate;
    public int magazineSize;
    public GameObject bulletPrefab;
    public ParticleSystem muzzleFlashPrefab;
    public AudioClip fireSound;
    public float recoilAmount;
}
