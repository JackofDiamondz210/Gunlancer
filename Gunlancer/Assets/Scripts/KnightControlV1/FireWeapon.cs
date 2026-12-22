using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private GameObject gun;

    private Camera mainCamera;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        // IsOwner again is to make sure the correct player shoots their gun
        if (!IsOwner) return;

        AimAtMouse();

        // left mouse to shoot
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ShootServerRpc(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }
    }

    private void AimAtMouse()
    {
        if (mainCamera == null) return;

       
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, -mainCamera.transform.position.z));
        mouseWorldPos.z = 0f;

       
        Vector2 aimDirection = (mouseWorldPos - aimPivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

       
        aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        // Mirror everything under the pivot when aiming left, so the muzzle stays on the barrel
        bool facingLeft = Mathf.Abs(angle) > 90f;
        aimPivot.localScale = new Vector3(1f, facingLeft ? -1f : 1f, 1f);

    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 spawnPosition, Quaternion spawnRotation, ServerRpcParams rpcParams = default)
    {
        // spawn on host server and relay info to the others 
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, gun.transform.rotation);
        bullet.GetComponent<NetworkObject>().SpawnWithOwnership(rpcParams.Receive.SenderClientId, true);
    }
}