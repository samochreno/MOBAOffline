using UnityEngine;

public class Flash : Ability
{
    private readonly float maxFlashLength = 6f;

    public override void Use(GameObject player)
    {
        var playerController = player.GetComponent<PlayerController>();
        var agent = playerController.agent;
        var flashLength = 0f;
        var keepOldDestination = true;
        var oldDestination = agent.destination;
        var oldPos = player.transform.position;
        var oldForwardDir = player.transform.forward;
        RaycastHit mouseHit;

        if(Physics.Raycast(Global.mainCamera.ScreenPointToRay(Input.mousePosition), out mouseHit, Mathf.Infinity, Global.groundLayer))
        {
            flashLength = Vector3.Distance(mouseHit.point, player.transform.position);
            flashLength = Mathf.Clamp(flashLength, 0, maxFlashLength);
            player.transform.LookAt(mouseHit.point);
        }

        var tryNewPos = player.transform.position + player.transform.forward * flashLength;

        var rayPos = new Vector3(player.transform.position.x, player.transform.position.y + 1, player.transform.position.z);
        var ray = new Ray(rayPos, player.transform.forward);
        var newLength = flashLength;
        RaycastHit wallHit;

        if(Physics.Raycast(ray, out wallHit, flashLength, Global.wallLayer))
        {
            newLength = wallHit.distance - 0.25f;
            Collider[] insideHitboxes = Physics.OverlapSphere(tryNewPos, 1f, Global.wallLayer);

            if(insideHitboxes.Length == 0) newLength = flashLength;
        }

        if(Global.GetPathRemainingDistance(agent) < newLength) keepOldDestination = false;

        agent.enabled = false;

        var newPos = player.transform.position + player.transform.forward * newLength;
        player.transform.position = newPos;

        agent.enabled = true;

        var targetDir = newPos - oldPos;
        var flashAngle = Vector3.Angle(targetDir, oldForwardDir);

        if(flashAngle > 45) keepOldDestination = false;

        if(keepOldDestination == false)
        {
            agent.destination = newPos;
        }
        else if(keepOldDestination == true) 
        {
            agent.destination = oldDestination;
        }
    }
}
