using Unity.Netcode;
using Unity.NetCode;
using UnityEngine;


public class KnightHealth : NetworkBehaviour
{
    [Header("Down State")]
    public float downDuration = 5f; //how long down lasts
    public bool reviveAfterTimer = true; //getting back up after set timer
    public float reviveHealth = 50f;//currently when a knight is brought back up they are half health, not a permanent feature 
    private float downTimer;//the same stopwatch that we are using for reload mechanic just brought to this
    [SerializeField] private float maxHealth = 100f;

    public NetworkVariable<float> CurrentHealth = new NetworkVariable<float>(100f);
    public NetworkVariable<bool> IsDown = new NetworkVariable<bool>(false);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            CurrentHealth.Value = maxHealth;//set to max health on spawn
            IsDown.Value = false;//no knight is down off spawn
        }
    }

    public void TakeDamage(float amount)
    {
        if (!IsServer || IsDown.Value) return;

        CurrentHealth.Value = Mathf.Max(0f, CurrentHealth.Value - amount);
        Debug.Log("Player" + OwnerClientId + "health" + CurrentHealth.Value);

        if (CurrentHealth.Value <= 0f)
        {
            IsDown.Value = true;
            downTimer = downDuration;//lines 36 and 37 start the stopwatch internally so the server knows when to hit revive
            Debug.Log("Player" + OwnerClientId + "is DOWN");
        }

    }

    private void Update()
    {
        if (!IsServer || !IsDown.Value || !reviveAfterTimer) return;//guardrails, only the host keeps time so the client and host dont disagree, can untick reviveaftertimer to remove feature for testing
        downTimer -= Time.deltaTime;//subtracting the downtimer from the actual game timer

        if (downTimer <= 0f)//when the timer reaches zero or less than zero the revive mechanic is called and used
        {
            Revive();
        }
            }

    private void Revive()//private because this should only remain in this script
    {
        CurrentHealth.Value = reviveHealth;
        IsDown.Value = false;
        Debug.Log("Player" + OwnerClientId + "got back up");
    }

    public void ResetHealth()//we keep this public so it may be called upon by other scripts for any health resets
    {
        if (!IsServer) return;
        CurrentHealth.Value = maxHealth;//sharing the revive health amnount between host and client 
        IsDown.Value = false;
        Debug.Log("Player" + OwnerClientId + "revived");//just console debugging 
    }
}
