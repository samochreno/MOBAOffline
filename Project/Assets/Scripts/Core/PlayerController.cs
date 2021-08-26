using UnityEngine;
using UnityEngine.AI;
using MLAPI;

public class PlayerController : NetworkBehaviour
{
    [HideInInspector] public NavMeshAgent agent;
    [SerializeField] private float rotateSpeedMovement = 0.75f;
    private float rotateVelocity;
    [SerializeField] private Animator anim;
    private float motionSmoothTime = 0.1f;
    [SerializeField] private GameObject championPrefab;
    [HideInInspector] public Champion champion;
    [SerializeField] private GameObject walkParticle;
    public static GameObject Instance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        var champInstance = Instantiate(championPrefab, gameObject.transform);
        champion = champInstance.GetComponent<Champion>();

        if(IsLocalPlayer == true)
        {
            Instance = gameObject;
            print(Instance);
        }

        print(IsLocalPlayer);
    }

    private void Update()
    {
        if(Input.GetMouseButton(1))
        {
            if(agent.enabled == false) return;

            RaycastHit hit;

            if(Physics.Raycast(Global.mainCamera.ScreenPointToRay(Input.mousePosition), out hit, Mathf.Infinity, Global.groundLayer))
            {
                agent.SetDestination(hit.point);
                Quaternion rotationToLookAt = Quaternion.LookRotation(hit.point - transform.position);
                var rotationY = Mathf.SmoothDampAngle(transform.eulerAngles.y, rotationToLookAt.eulerAngles.y, ref rotateVelocity, rotateSpeedMovement * Time.deltaTime * 5);
                transform.eulerAngles = new Vector3(0, rotationY, 0);

                if(Input.GetMouseButtonDown(1))
                {
                    var spawnPos = new Vector3(hit.point.x, hit.point.y + 0.5f, hit.point.z);
                    var instance = Instantiate(walkParticle, spawnPos, Quaternion.identity);
                    instance.transform.Rotate(-90, 0, 0);
                }
            }
        }

        anim.SetFloat("Speed", agent.velocity.magnitude / agent.speed, motionSmoothTime, Time.deltaTime);
    }
}
