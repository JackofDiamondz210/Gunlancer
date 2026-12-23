using UnityEngine;
/// <summary>
/// remember, this script does not handle the spawning of the knights when the play button is pressed, this solely names spawnA and spawnB, knight network controller is what spawns Ifisserver
/// </summary>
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