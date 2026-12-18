using UnityEngine;
using UnityEngine.Pool;

public class BulletObjectPool : MonoBehaviour
{
    public int maxPoolSize = 100;
    public int stackDefaultCapacity = 100;
    
    [SerializeField] private GameObject bulletPreFab;

    public IObjectPool<GameObject> Pool 
    {
        get 
        {
            if (_pool == null)
                _pool = 
                    new ObjectPool<GameObject>(
                        CreatedPooledItem, 
                        OnTakeFromPool, 
                        OnReturnedToPool, 
                        OnDestroyPoolObject, 
                        true, 
                        stackDefaultCapacity,
                        maxPoolSize);
            return _pool;
        }
    }

    private IObjectPool<GameObject> _pool;

    private GameObject CreatedPooledItem() 
    {
        /*var go = 
            GameObject.CreatePrimitive(PrimitiveType.Cube);
            
        Drone drone = go.AddComponent<Drone>();
            
        go.name = "Drone";
        drone.Pool = Pool;*/

        var bullet = Instantiate(bulletPreFab);
        
        return bullet;
    }

    private void OnReturnedToPool(GameObject bullet) 
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnTakeFromPool(GameObject bullet) 
    {
        bullet.gameObject.SetActive(true);
    }

    private void OnDestroyPoolObject(GameObject bullet) 
    {
        Destroy(bullet.gameObject);
    }
    
    public void Spawn(Vector2 position) 
    {
        var bullet = Pool.Get();
        
        bullet.transform.position = position;

    }
}
