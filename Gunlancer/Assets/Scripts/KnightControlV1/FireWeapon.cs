using System.Security.Cryptography;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private GameObject gun;
    // gunlance identifcation
    [Header("GunLance")]
    // float variable so we can adjust the reload timing, slower or faster in the inspector 
    [SerializeField] private float reloadTime = 1.0f;
    private KnightHealth KnightHealth;

    private Camera mainCamera;
    // this can be replaced or made into tandem with animation later
    private SpriteRenderer gunRenderer;
    // who fires the gun, their reload time 
    private float nextShotTime;
    // the server side OFFICIAL reload timer, we pray there is no latency 
    private float serverNextShotTime;
    //the time.time is tracking the number of seconds since the game has started, then nextShotTime is holding the moment the gun is ready to fire again
    public bool IsReloading => Time.time < nextShotTime;
    //here we giving the reload process a number, 0 to 1, this lets us know how far we are into the reload
    //nextShotTIme - time.time is the seconds left, then dividing by reloadTime which turns the 0 to 1 into a fraction
    //mathf.Clamp01 keeps our number positive, never letting it flip or turn to the negatives
    public float ReloadProgress => Mathf.Clamp01(1f - (nextShotTime - Time.time) / reloadTime);
    //adding a shared variable so that it may be, well, shared between client and host
    private readonly NetworkVariable<bool> reloadingShared = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);


    public override void OnNetworkSpawn()
    {
        //this is just grabing the sprite renderer and any children attatched to it for the weapon
        gunRenderer = gun.GetComponentInChildren<SpriteRenderer>();
        //moved gun renderer out of ifIsOwner ^^^
        KnightHealth = GetComponent<KnightHealth>();
        if (IsOwner)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        //moved out of IsOwner so it runs for every knight that is on screen
        UpdateReloadViual();

        // IsOwner again is to make sure the correct player shoots their gun
        if (!IsOwner) return;

        AimAtMouse();
        bool canFire = KnightHealth == null || !KnightHealth.IsDown.Value;
        bool firePressed = Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
        //the if statement prevents from firing in the reload, it reads as "fire was pressed AND we are not reloading" then allows a fire, if reloading nothing returns
        if (firePressed && !IsReloading && canFire)
        {
            //line 53 adds the stopwatch, it was fired at this time, reload started at this time
            nextShotTime = Time.time + reloadTime;
            Debug.Log("PlayerShoot fired at " + Time.time + " | reload time = " + reloadTime);
            //requesting shot from host, as well as pulling barrel position
            ShootServerRpc(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
                    }
        //tell everything when a reload is happening, host and client, im worried about network packages 
        if(reloadingShared.Value != IsReloading)
        {
            reloadingShared.Value = IsReloading;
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

    private void UpdateReloadViual()
    {
        //preventing the game from blowing up, if for some reason there is no gun picture, it will stop instead of crash, ask me how I figured this out
        if (gunRenderer == null) return;
        //this is taking place of animation for now, it makes the gun opaque so there is a visual que right now
        Color c = gunRenderer.color;
        c.a = reloadingShared.Value ? 0.45f : 1f;
        //changed line 103 to a shared value instead of private or client vs hsot only 
        gunRenderer.color = c;
     }

    [ServerRpc]
    //I still do not completley understand this but here is my best explanation
    //this only runs host side (ShootServerRpc) when a shot request arrives it reads it, and checks if it is too soon for the player to actually shoot again
    //hence (-0.1f) is a buffer for the network messages to be sent, IF a shot is fired EXACTLY within the .10 seconds, it will look a little weird OR shoot early
    //but the margin is crucial since the network messages do not arrive at the same time every time, so if it was constantly not recieving in time, the shot would dissapear
    private void ShootServerRpc(Vector3 spawnPosition, Quaternion spawnRotation, ServerRpcParams rpcParams = default)
    {
      if(KnightHealth != null && KnightHealth.IsDown.Value) return;
        // spawn on host server and relay info to the others 
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, gun.transform.rotation);
        bullet.GetComponent<NetworkObject>().SpawnWithOwnership(rpcParams.Receive.SenderClientId, true);
    }
}