using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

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