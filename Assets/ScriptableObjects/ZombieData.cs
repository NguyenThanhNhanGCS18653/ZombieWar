using UnityEngine;

[CreateAssetMenu(menuName = "Game/ZombieData")]
public class ZombieData : ScriptableObject
{
    public float speed;
    public float health;
    public float damage;
    public bool isGiant;
}
