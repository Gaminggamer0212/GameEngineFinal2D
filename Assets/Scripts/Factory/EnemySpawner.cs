using UnityEngine;

public abstract class EnemySpawner : MonoBehaviour
{
    public abstract EnemyCharacter SpawnEnemy(Transform spawnPoint);
}
