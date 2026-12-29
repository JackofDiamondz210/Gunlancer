using UnityEngine;
using Unity.Cinemachine;
using Unity.VisualScripting;

public class CineCamController : MonoBehaviour
{
    
    public static Transform LocalPlayer;
    CinemachineCamera Ccam;

    [SerializeField] public float depth;

    void Awake()
    {
        Ccam = GetComponent<CinemachineCamera>();
    }

    void Update()
    {
        if (LocalPlayer != null || Ccam.Follow == LocalPlayer) return;
        {
            Ccam.transform.position = new Vector3(LocalPlayer.position.x, LocalPlayer.position.y, depth);

            Ccam.Follow.transform.position = LocalPlayer.position;
        }
    }













    //[SerializeField] public int depth;

    ////Ccam = Cinemahcine Camera
    //[SerializeField] public float CcamSmoothTime;

    //// Update is called once per frame
    //void Update()
    //{
    //    if(playerTransform != null)
    //    {
    //        transform.position = playerTransform.position + new Vector3(0,0,depth);
    //    }
    //}

    ///// <summary>
    ///// finding a target for camera
    ///// </summary>
    ///// <param name="target"></param>
    //public void setTarget(Transform target)
    //{
    //    playerTransform = target;
    //}
}
