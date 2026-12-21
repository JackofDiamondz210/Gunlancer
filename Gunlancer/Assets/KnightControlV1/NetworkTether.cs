using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Tether : MonoBehaviour
{
    public float chainLength = 4f;
    public float maxPullSpeed = 15f;
    public float chainHeight = 0.1f;

    NetworkKnight knightA;
    NetworkKnight knightB;
    Rigidbody2D rbA;
    Rigidbody2D rbB;
    LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
    }

    bool FindKnights()
    {
        if (knightA != null && knightB != null) return true;

        NetworkKnight[] knights = FindObjectsByType<NetworkKnight>(FindObjectsSortMode.None);
        if (knights.Length < 2) return false;

        bool firstIsA = knights[0].OwnerClientId <= knights[1].OwnerClientId;
        knightA = firstIsA ? knights[0] : knights[1];
        knightB = firstIsA ? knights[1] : knights[0];
        rbA = knightA.GetComponent<Rigidbody2D>();
        rbB = knightB.GetComponent<Rigidbody2D>();
        return true;
    }

    void FixedUpdate()
    {
        NetworkManager nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer) return;
        if (!FindKnights()) return;

        Vector2 a = rbA.position;
        Vector2 b = rbB.position;

        Vector2 offset = b - a;
        Vector2 ground = new Vector2(offset.x, offset.y * 2f);
        float distance = ground.magnitude;

        if (distance <= chainLength || distance < 0.0001f) return;

        Vector2 dirGround = ground / distance;
        Vector2 dirScreen = new Vector2(dirGround.x, dirGround.y * 0.5f);
        float excess = distance - chainLength;
        excess = Mathf.Min(excess, maxPullSpeed * Time.fixedDeltaTime);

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
        bool ready = FindKnights();
        line.enabled = ready;
        if (!ready) return;

        Vector3 offset = new Vector3(0f, chainHeight, 0f);
        line.positionCount = 2;
        line.SetPosition(0, knightA.transform.position + offset);
        line.SetPosition(1, knightB.transform.position + offset);
    }
}