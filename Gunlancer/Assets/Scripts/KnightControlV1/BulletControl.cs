using Unity.Netcode;
using UnityEngine;

public class NetworkBullet : NetworkBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float despawnDelayAfterHit = 0.25f;

    private Rigidbody2D rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        rb.linearVelocity = transform.right * speed;
        Invoke(nameof(DespawnBullet), lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer || hasHit) return;

        // GetComponentInParent also catches colliders that sit on a child object
        NetworkObject hitObject = other.GetComponentInParent<NetworkObject>();
        if (hitObject != null && hitObject.OwnerClientId == OwnerClientId) return;

        hasHit = true;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;

        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
        {
            sr.enabled = false;
        }

        CancelInvoke(nameof(DespawnBullet));
        Invoke(nameof(DespawnBullet), despawnDelayAfterHit);
    }

    private void DespawnBullet()
    {
        if (IsServer && NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}