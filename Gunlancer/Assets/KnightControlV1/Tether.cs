using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Chain : MonoBehaviour
{
    public KnightController knightA;
    public KnightController knightB;
    public float chainLength = 4f;
    public float chainHeight = 0.1f;

    Rigidbody2D rbA;
    Rigidbody2D rbB;
    LineRenderer line;

    void Awake()
    {
        rbA = knightA.GetComponent<Rigidbody2D>();
        rbB = knightB.GetComponent<Rigidbody2D>();
        line = GetComponent<LineRenderer>();
    }

    private void FixedUpdate()
    {
        Vector2 a = rbA.position;
        Vector2 b = rbB.position;

        Vector2 offset = b - a;
        Vector2 ground = new Vector2(offset.x, offset.y * 2f);
        float distance = ground.magnitude;

        if (distance <= chainLength || distance < 0.0001f) return;

        Vector2 dirGround = ground / distance;
        Vector2 dirScreen = new Vector2(dirGround.x, dirGround.y * 0.5f);
        float excess = distance - chainLength;

        if (knightA.isDown && !knightB.isDown)
        {
            rbA.position = a + dirScreen * excess;
        }
        else if (knightB.isDown && !knightA.isDown)
        {
            rbB.position = b - dirScreen * excess;
        }
        else
        {
            rbA.position = a + dirScreen * excess * 0.5f;
            rbB.position = b - dirScreen * excess * 0.5f;
        }
    }

    void LateUpdate()
    {
        Vector3 offset = new Vector3(0f, chainHeight, 0f);
        line.positionCount = 2;
        line.SetPosition(0, knightA.transform.position + offset);
        line.SetPosition(1, knightB.transform.position + offset);
    }
}