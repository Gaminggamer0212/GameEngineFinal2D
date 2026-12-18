using UnityEngine;

public class GeneralEnemySpawner : EnemySpawner
{
    public GameObject EnemyPrefab;
    public override EnemyCharacter SpawnEnemy()
    {
        GameObject enemyGO = Instantiate(EnemyPrefab, transform.position, Quaternion.identity);
        return enemyGO.GetComponent<EnemyCharacter>();
    }
}