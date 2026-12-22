using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public static SpawnPoints Instance;

    public Transform pointA;
    public Transform pointB;

    void Awake()
    {
        Instance = this;
    }

    public Vector3 GetSpawn(ulong ownerId)
    {
        Transform t = ownerId == 0 ? pointA : pointB;
        return t != null ? t.position : Vector3.zero;
    }
}