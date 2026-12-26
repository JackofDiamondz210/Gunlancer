using Unity.Netcode;
using UnityEngine;

public class NetworkBullet : NetworkBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float damage = 25f;

    private Rigidbody2D rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public override void OnNetworkSpawn()
    {
        // now host AND client are making their own copy of the bullet, not just if(IsServer)
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = transform.right * speed;

        // now we have only the server deciding if the hit was real or not based on info transmitted above 
        if (IsServer)
        {
            Invoke(nameof(DespawnBullet), lifetime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer || hasHit) return;

        // bullets no longer collide with one another
        if (other.GetComponentInParent<NetworkBullet>() != null) return;

        // this allows ignoring the hitbox of the player who fired the bullet so they can avoid self damage/collision
        NetworkObject hitObject = other.GetComponentInParent<NetworkObject>();
        if (hitObject != null && hitObject.OwnerClientId == OwnerClientId) return;

        KnightHealth targetHealth = other.GetComponentInParent<KnightHealth>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
        }

        hasHit = true;
        DespawnBullet();
    }

    private void DespawnBullet()
    {
        if (IsServer && NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}