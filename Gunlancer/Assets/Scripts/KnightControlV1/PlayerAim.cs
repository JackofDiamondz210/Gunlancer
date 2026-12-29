using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimandShoot : NetworkBehaviour
{

    /// <summary>
    /// basic identification and movement to track the mouse
    /// </summary>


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

        // simialr to movement, makes it so only the owner can aim their gun
        if (IsOwner && Camera.main != null && Mouse.current != null)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 direction = mouseWorld - (Vector2)gun.transform.position;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // this shares the angle only when major changes are made to help with packets delivered/latency
            if (Mathf.Abs(Mathf.DeltaAngle(aimAngle.Value, angle)) > 0.5f)
            {
                aimAngle.Value = angle;
            }
        }

        // everyone moves guns to shared angles
        gun.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // flips the sprite so the gun doesnt go upside down when moving aim
        if (gunRenderer != null)
        {
            gunRenderer.flipY = Mathf.Abs(angle) > 90f;
        }
    }
}