using UnityEngine;

public class OrtographicObject : MonoBehaviour
{
    [SerializeField] private Transform perspectivePointToLock;
    private Quaternion rotationLock;

    private void Awake()
    {
        gameObject.layer = Global.ortographicLayer;
        rotationLock = transform.rotation;
    }

    private void LateUpdate()
    {
        transform.position = Global.GetMainCamToOrtoCam(perspectivePointToLock.position);
        transform.rotation = rotationLock;
    }
}
