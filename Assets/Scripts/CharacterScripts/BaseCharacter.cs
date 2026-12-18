using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour
{
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int currentHealth;
    protected bool isInvincible = false;
    protected bool isDead = false;
    
    //[SerializeField]private GameObject bulletPrefab;
    [SerializeField]private Transform bulletSpawnPoint;
    private BulletObjectPool _pool;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        
        _pool = GameObject.FindGameObjectWithTag("ObjectPool").GetComponent<BulletObjectPool>();
    }
    
    public virtual void TakeDamage(int damage)
    {
        if (isInvincible) return;
        
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Death();
        }
    }
    
    protected virtual void Death()
    {
        isDead = true;
        Debug.Log(gameObject.name + " died");
    }
    
    public virtual void Shoot()
    {
        Debug.Log("Shoot");
        
        _pool.Spawn(bulletSpawnPoint.position);
    }
}
