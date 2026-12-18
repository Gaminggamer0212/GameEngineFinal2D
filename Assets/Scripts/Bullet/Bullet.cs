using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Collider2D collider;
    [SerializeField] float bulletSpeed = 6.7f;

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

    /*void OnTriggerEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Enemy"))
        {
            var bCharacter = collision.gameObject.GetComponent<BaseCharacter>();
            
            if (bCharacter != null) return;
            
            bCharacter.TakeDamage(1);
        }
    }*/
}
