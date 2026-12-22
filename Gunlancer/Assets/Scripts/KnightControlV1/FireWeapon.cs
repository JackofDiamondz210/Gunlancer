using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private GameObject gun;

    private void Update()
    {
        // IsOwner again is to make sure the correct player shoots their gun
        if (!IsOwner) return;

        // left mouse to shoot
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ShootServerRpc(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 spawnPosition, Quaternion spawnRotation)
    {
        // spawn on host server and relay info to the others 
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, gun.transform.rotation);
        bullet.GetComponent<NetworkObject>().Spawn(true);
    }
}