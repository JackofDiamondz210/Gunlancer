using NUnit.Framework.Constraints;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

/// <summary>
/// Player 2 presses a key, lets say W
/// the UPDATE function runs on their client side, IsOwner comes back true which means inputs are read
/// due to the input change, SubmitInputRpc is now sent over to the host
/// that updates serverInput
/// host side FixedUpdate moves the red night (joiner) with physics, tether keeps the player on it so they cant just, leave the chain
/// NetworkTransform then relays the new postion to the joiner
/// Joiner knight moves accordingly
/// </summary>



//require rigid body makes it so unity forces there to be a rigidbody to exist, now we cant delete it on accident as it wont compile

[RequireComponent(typeof(Rigidbody2D))]
// using networkbehavior instead of the normal mono for single player, this lets the game know who owns the object, send messages across network
public class NetworkKnight : NetworkBehaviour
{
    // Movement section, public allows settings to be changed within the editor, not editing script exactly, nothing to do with network
  
    public KeyCode up = KeyCode.W;
    public KeyCode down = KeyCode.S;
    public KeyCode left = KeyCode.A;
    public KeyCode right = KeyCode.D;

    [SerializeField] public float moveSpeed;
    [SerializeField] public bool isDown;

    [SerializeField] public Sprite blueSprite;
    [SerializeField] public Sprite redSprite;

    [SerializeField] private float weight = 0f;
    [SerializeField] private float radius = 2f;

    private CinemachineTargetGroup targetGroup;

    /*
     * serverInput on vectors is the last direction that the host told the sprite to move, basically reads player input
     * lastSentInput is keeping track of the LAST direction input that was sent over,
     * this is preventig repeating the same message over and over again
     * rb means rigidbody
     */

    Rigidbody2D rb;
    Vector2 serverInput;
    Vector2 lastSentInput;


    // grabbing the rigidbody 2D
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    [System.Obsolete]
    public override void OnNetworkSpawn()
    {
        // this is making it so the main server is the one that runs the actual physics and others are simply recieving, that is what IsServer means. Kinematic prevents the server and networktransform for fighting over postition of the player
        if (!IsServer)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        // making player one blue and player 2 red, host ID will always be zero making it blue, whereas red (non host) will recieve an ID greater than 0 making it red
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        sr.sprite = OwnerClientId == 0 ? blueSprite : redSprite;

        // this chunk is the server picking the starting point of the match, rigidbody and network both set to start makes them the same position, then networktransform is what communicates to the other computer what their spawn will be
        if (IsServer)
        {
            Vector3 start = SpawnPoints.Instance != null ? SpawnPoints.Instance.GetSpawn(OwnerClientId) : Vector3.zero;
            transform.position = start;
            rb.position = start;
            rb.linearVelocity = Vector2.zero;
            Debug.Log("Knight " + OwnerClientId + " starts at " + start);
        }

        base.OnNetworkSpawn();

        // Find the scene's Target Group and add this spawned player
        targetGroup = FindFirstObjectByType<CinemachineTargetGroup>();

        if (targetGroup != null && targetGroup.FindMember(transform) == -1)
        {
            targetGroup.AddMember(transform, weight, radius);
        }

    }

    public override void OnNetworkDespawn()
    {
        // Cleanly remove the player when they disconnect or despawn
        if (targetGroup != null)
        {
            targetGroup.RemoveMember(transform);
        }

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// this chunk below is now movement communication,
    /// IsOwner just confirms who is who so host and joiner inputs are not confused,
    /// return is used as a hard stop to prevent one player from moving both as you cant be the owner of both knights due to the ID codes
    /// </summary>
    void Update()
    {
        if (!IsOwner) return;

        float x = 0f;
        float y = 0f;
        if (Input.GetKey(right)) x += 1f;
        if (Input.GetKey(left)) x -= 1f;
        if (Input.GetKey(up)) y += 0.5f;
        if (Input.GetKey(down)) y -= 0.5f;
        Vector2 input = new Vector2(x, y).normalized;

        // only sending code if key changes are detected, I hold w for a few seconds it only changes the message when w is RELEASED, reduce bandwith usage
        if (input != lastSentInput)
        {
            lastSentInput = input;
            SubmitInputRpc(input);
        }
    }

    // Rpc is "remote procedure call" telling netcode to run a function on the host THESE HAVE TO END IN .Rpc
    [Rpc(SendTo.Server)]
    void SubmitInputRpc(Vector2 input)
    {
        serverInput = input;
    }

    /// <summary>
    /// Changed the code so that the input key codes in update control the 1:2 ratio movement 
    /// that gives it the 2:1 iso view, then multiplies by speed and gives it to the rigidbody
    /// </summary>
    void FixedUpdate()
    {
        if (!IsServer) return;

        Vector2 velocity = new Vector2(serverInput.x, serverInput.y) * moveSpeed;
        rb.linearVelocity = isDown ? Vector2.zero : velocity;
    }
}