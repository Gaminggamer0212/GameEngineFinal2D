using System;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Collider2D collider;
    [SerializeField] float bulletSpeed = 6.7f;
    private float timer, deadTime = 5f;
    
    public IObjectPool<Bullet> Pool { get; set; }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer > deadTime)
        {
            ReturnToPool();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = bulletSpeed * Vector2.up;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
        
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy"))
        {
            var bCharacter = other.gameObject.GetComponent<BaseCharacter>();
            
            bCharacter.TakeDamage(1);
        }
    }
    
    private void ReturnToPool()
    {
        timer = 0f;
        //Pool.Release(this);
    }
}
