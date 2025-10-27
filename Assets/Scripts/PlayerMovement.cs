using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 move;
    [SerializeField] private float moveSpeed = 5f;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
        moveAction = InputSystem.actions.FindAction("Move");
    }


    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 m = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) m.y += 1;
            if (Keyboard.current.sKey.isPressed) m.y -= 1;
            if (Keyboard.current.dKey.isPressed) m.x += 1;
            if (Keyboard.current.aKey.isPressed) m.x -= 1;
        }
        move = (moveValue + m).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + move * moveSpeed * Time.fixedDeltaTime);
    }
}
