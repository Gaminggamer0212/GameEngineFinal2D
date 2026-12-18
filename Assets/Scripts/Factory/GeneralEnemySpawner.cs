using System.Collections.Generic;
using UnityEngine;

public class GeneralEnemySpawner : EnemySpawner
{
    public GameObject enemyPrefab;
    public List<GameObject> spawnPoints = new List<GameObject>();

    void Start()
    {
        foreach (var point in spawnPoints)
        {
            SpawnEnemy(point.transform);
        }
    }
    
    public override EnemyCharacter SpawnEnemy(Transform spawnPoint)
    {
        GameObject enemyGO = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        return enemyGO.GetComponent<EnemyCharacter>();
    }
}