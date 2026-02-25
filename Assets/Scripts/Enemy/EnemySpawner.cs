using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner")]
    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private float minSpawnDelay;
    [SerializeField] private float maxSpawnDelay;
    [SerializeField] private int minEnemyCount;
    [SerializeField] private int maxEnemyCount;
    [SerializeField] private Transform[] spawnPoints;
    

    private void Awake()
    {
        StartCoroutine(SpawnHandler());
    }

    private IEnumerator SpawnHandler()
    {
        while(true)
        {
            int count = Random.Range(minEnemyCount, maxEnemyCount + 1);
            for(int i=0; i<count; i++)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                EnemyObject enemy = enemyFactory.Create();
                enemy.transform.position = spawnPoint.position;
            }

            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);
        }
    }
}
