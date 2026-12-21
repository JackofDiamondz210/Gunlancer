using Unity.Netcode;
using UnityEngine;

public class NetworkButtons : MonoBehaviour
{
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 250, 200));

        NetworkManager nm = NetworkManager.Singleton;

        if (nm == null)
        {
            GUILayout.Label("No NetworkManager found in the scene");
        }
        else if (!nm.IsClient && !nm.IsServer)
        {
            if (GUILayout.Button("Host")) nm.StartHost();
            if (GUILayout.Button("Join")) nm.StartClient();
        }
        else
        {
            GUILayout.Label(nm.IsHost ? "Hosting" : "Connected as client");
        }

        GUILayout.EndArea();
    }
}