using Unity.Netcode;
using Unity.NetCode;
using UnityEngine;

public class KnightHealth : NetworkBehaviour
{
    [SerializeField] private float maxHealth = 100f;

    public NetworkVariable<float> CurrentHealth = new NetworkVariable<float>(100f);
    public NetworkVariable<bool> IsDown = new NetworkVariable<bool>(false);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            CurrentHealth.Value = maxHealth;
            IsDown.Value = false;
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
            Debug.Log("Player" + OwnerClientId + "is DOWN");
        }

    }

    public void ResetHealth()
    {
        if (!IsServer) return;
        CurrentHealth.Value = maxHealth;
        IsDown.Value = false;
    }
}
