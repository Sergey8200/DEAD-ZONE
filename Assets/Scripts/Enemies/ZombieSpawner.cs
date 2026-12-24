using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public int count = 5;

    void Start()
    {
        if (zombiePrefab == null || spawnPoints == null || spawnPoints.Length == 0) return;
        for (int i = 0; i < count; i++)
        {
            Transform p = spawnPoints[i % spawnPoints.Length];
            Instantiate(zombiePrefab, p.position, p.rotation);
        }
    }
}
