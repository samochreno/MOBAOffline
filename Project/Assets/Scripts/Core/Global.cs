using UnityEngine;
using UnityEngine.AI;

public class Global : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Camera _mainOrtoCamera;
    [SerializeField] private CameraScript _cameraScript;
    [SerializeField] private LayerMask _wallLayer;
    [SerializeField] private LayerMask _groundLayer;

    private void Awake()
    {
        Global.mainCamera = _mainCamera;
        Global.mainOrtoCamera = _mainOrtoCamera;
        Global.cameraScript = _cameraScript;
        Global.wallLayer = _wallLayer;
        Global.groundLayer = _groundLayer;
    }

    public static Camera mainCamera;
    public static Camera mainOrtoCamera;
    public static PlayerController playerController;
    public static LayerMask wallLayer;
    public static LayerMask groundLayer;
    public static readonly int ortographicLayer = 7;

    public static Vector3 GetMainCamToOrtoCam(Vector3 worldPos) // Example - Player (Main camera) to player's hp canvas (Ortographic main camera)
    {
        var calculateScreenPos = Global.mainCamera.WorldToScreenPoint(worldPos);
        var calculateWorldPos = Global.mainOrtoCamera.ScreenToWorldPoint(calculateScreenPos);

        return calculateWorldPos;
    }

    public static CameraScript cameraScript;

    public static float GetPathRemainingDistance(NavMeshAgent navMeshAgent)
    {
        if(navMeshAgent.pathPending || navMeshAgent.pathStatus == NavMeshPathStatus.PathInvalid || navMeshAgent.path.corners.Length == 0) throw new System.Exception();

        float distance = 0.0f;

        for(int i = 0; i < navMeshAgent.path.corners.Length - 1; i += 1)
        {
            distance += Vector3.Distance(navMeshAgent.path.corners[i], navMeshAgent.path.corners[i + 1]);
        }

        return distance;
    }

    public static readonly float groundHeight = 55f;
}
