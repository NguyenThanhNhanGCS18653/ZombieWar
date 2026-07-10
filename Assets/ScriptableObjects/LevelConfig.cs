using UnityEngine;
using ZombieWar.Enemy;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    public List<WaveData> waves;
    public float levelDuration = 180f; // 3 phút
}

[System.Serializable]
public class WaveData
{
    public float startTime;
    public ZombieData zombieType;
    public int spawnCount;
    public float spawnInterval;
}