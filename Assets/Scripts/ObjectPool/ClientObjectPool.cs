using UnityEngine;

public class ClientObjectPool : MonoBehaviour
{
    private BulletObjectPool _pool;
        
    void Start()
    {
        _pool = gameObject.GetComponent<BulletObjectPool>();
    }

    public void SpawnBullet(Vector2 position)
    { 
        _pool.Spawn(position);
    }
}
