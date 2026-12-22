using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimandShoot : NetworkBehaviour
{
    [SerializeField] private GameObject gun;

    private readonly NetworkVariable<float> aimAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private SpriteRenderer gunRenderer;

    private void Update()
    {
        if (gun == null) return;
        if (gunRenderer == null) gunRenderer = gun.GetComponent<SpriteRenderer>();

        float angle = aimAngle.Value;

        // Only the player who owns this knight reads the mouse
        if (IsOwner && Camera.main != null && Mouse.current != null)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 direction = mouseWorld - (Vector2)gun.transform.position;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Share the angle, but only when it changes enough to matter
            if (Mathf.Abs(Mathf.DeltaAngle(aimAngle.Value, angle)) > 0.5f)
            {
                aimAngle.Value = angle;
            }
        }

        // Everyone, including the other player's screen, turns the gun to the shared angle
        gun.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Flip the sprite when aiming left so the gun doesn't look upside down
        if (gunRenderer != null)
        {
            gunRenderer.flipY = Mathf.Abs(angle) > 90f;
        }
    }
}