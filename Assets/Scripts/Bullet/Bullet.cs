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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Enemy"))
        {
            var bCharacter = collision.gameObject.GetComponent<BaseCharacter>();
            
            if (bCharacter != null) return;
            
            bCharacter.TakeDamage(1);
        }
    }
}
