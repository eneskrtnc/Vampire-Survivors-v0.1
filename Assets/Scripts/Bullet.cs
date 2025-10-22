using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float bulletRange = 10;
    [SerializeField] private float bulletSpeed = 10;
    Rigidbody2D rb;
    Vector2 startpos;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        startpos = rb.position;
    }
    void Launch(Vector2 dir, float _bulletRange, float _bulletSpeed, int _damage)
    {
        bulletRange = _bulletRange;
        bulletSpeed = _bulletSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
        }
        Destroy(gameObject);
    }

    void Update()
    {

    }
}
