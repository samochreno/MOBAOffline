using UnityEngine;

public class CopyCamFOV : MonoBehaviour
{
    [SerializeField] private Camera cam;
    private Camera thisCam;

    private void Awake()
    {
        thisCam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        thisCam.fieldOfView = cam.fieldOfView;
    }
}
