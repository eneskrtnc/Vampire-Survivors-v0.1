using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private float stopDistance = 1.0f;
    // [SerializeField] private float backOffDistance = 1.0f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
        GetComponent<Collider2D>().isTrigger = false;
    }
    public void SetTarget(Transform target)
    {
        playerTransform = target;
    }

    Vector2 CalculateDelta(Vector2 oldPosition)
    {
        Vector2 newPosition = Vector2.zero;
        Vector2 playerPosition = playerTransform.position;
        Vector2 toTarget = (playerPosition - oldPosition);
        float sqrDist = toTarget.sqrMagnitude;
        if (sqrDist <= stopDistance * stopDistance) return newPosition;
        Vector2 dir = toTarget.normalized;
        newPosition = dir * speed * Time.fixedDeltaTime;
        return newPosition;

        // ranged enemy için aşşağıdaki kod geri çekilmesini sağlıyor
        // if (backOffDistance * backOffDistance <= sqrDist && sqrDist <= (backOffDistance * backOffDistance) + stopDistance * stopDistance) return Vector2.zero;
        // else if (sqrDist >= (backOffDistance * backOffDistance) + 0.05) return newPosition;
        // else return -newPosition;
    }

    void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + CalculateDelta(rb.position));
    }
}
