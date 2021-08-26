using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [HideInInspector] public bool locked;
    [SerializeField] private Vector3 cameraOffset;
    private float camFOV;
    [SerializeField] private float minFOV;
    [SerializeField] private float maxFOV;
    [SerializeField] private float zoomSpeed;
    private float mouseScrollInnput;
    [SerializeField] private float camSpeed;
    private float screenSizeThickness = 10f;

    private void Awake()
    {
        Global.mainCamera.fieldOfView = maxFOV;
        camFOV = Global.mainCamera.fieldOfView;
        locked = true;
    }

    private void LateUpdate()
    {
        mouseScrollInnput = Input.GetAxis("Mouse ScrollWheel");

        camFOV -= mouseScrollInnput * zoomSpeed;
        camFOV = Mathf.Clamp(camFOV, minFOV, maxFOV);
        Global.mainCamera.fieldOfView = Mathf.Lerp(Global.mainCamera.fieldOfView, camFOV, zoomSpeed);

        if(Input.GetKeyDown(KeyCode.Space)) locked = !locked;

        if(locked == true)
        {
            SnapCamera();
        }
        else if(locked == false)
        {
            Vector3 pos = transform.position;

            if(Input.mousePosition.y >= Screen.height - screenSizeThickness) pos.x -= camSpeed * Time.deltaTime;

            if(Input.mousePosition.y <= screenSizeThickness) pos.x += camSpeed * Time.deltaTime;

            if(Input.mousePosition.x >= Screen.width - screenSizeThickness) pos.z += camSpeed * Time.deltaTime;

            if(Input.mousePosition.x <= screenSizeThickness) pos.z -= camSpeed * Time.deltaTime;

            transform.position = pos;
        }
    }

    public void SnapCamera()
    {
        Vector3 newPos = PlayerController.Instance.transform.position + cameraOffset;
        transform.position = newPos;
    }
}
