using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KnightController : MonoBehaviour
{
    public KeyCode up = KeyCode.W;
    public KeyCode down = KeyCode.S;
    public KeyCode left = KeyCode.A;
    public KeyCode right = KeyCode.D;

    public float moveSpeed = 3.5f;
    public bool isDown;

    Rigidbody2D rb;
    Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float x = 0f;
        float y = 0f;
        if (Input.GetKey(right)) x += 1f;
        if (Input.GetKey(left)) x -= 1f;
        if (Input.GetKey(up)) y += 1f;
        if (Input.GetKey(down)) y -= 1f;

        input = new Vector2(x, y).normalized;
    }

    private void FixedUpdate()
    {
        Vector2 velocity = new Vector2(input.x, input.y * 0.5f) * moveSpeed;
        rb.linearVelocity = isDown ? Vector2.zero : velocity;
    }
}