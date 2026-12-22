using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class NetworkBullet : NetworkBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;

    public override void OnNetworkSpawn()
    {
        // server control of despawning and spawning
        if (!IsServer) return;

         GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;

        // gets rid of said bullet after x amount of time 
        Invoke(nameof(DespawnBullet), lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

              DespawnBullet();
    }

    private void DespawnBullet()
    {
        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}
