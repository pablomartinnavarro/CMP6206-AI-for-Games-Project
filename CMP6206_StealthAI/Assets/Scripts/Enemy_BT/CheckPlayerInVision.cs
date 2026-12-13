using UnityEngine;

public class CheckPlayerInVision : BTNode
{
    private Transform enemyTransform;
    private Transform playerTransform;
    private PlayerController playerController;
    private LayerMask obstacleMask;
    private float viewRadius;
    private float viewAngle;
    private float closeContactRadius = 2.0f; // Immediate 360-degree proximity detection

    public CheckPlayerInVision(Transform enemyTransform, LayerMask obstacleMask, float viewRadius, float viewAngle, float closeContactRadius = 2.0f)
    {
        this.enemyTransform = enemyTransform;
        this.obstacleMask = obstacleMask;
        this.viewRadius = viewRadius;
        this.viewAngle = viewAngle;
        this.closeContactRadius = closeContactRadius;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }

    public override NodeState Evaluate()
    {
        if (playerTransform == null)
        {
            state = NodeState.FAILURE;
            return state;
        }

        Vector3 eyePos = enemyTransform.position + Vector3.up * 0.5f;
        Vector3 targetPos = playerTransform.position + Vector3.up * 0.5f;
        Vector3 dirToTarget = (targetPos - eyePos).normalized;
        float dstToTarget = Vector3.Distance(eyePos, targetPos);

        // 1. Close-range proximity: detect in 360 degrees within 2 metres if unobstructed
        if (dstToTarget <= closeContactRadius)
        {
            if (!Physics.Raycast(eyePos, dirToTarget, dstToTarget, obstacleMask))
            {
                parent.SetData("target", playerTransform);
                state = NodeState.SUCCESS;
                return state;
            }
        }

        // 2. Acoustic detection: detect if the player moves within their current noise radius
        if (playerController != null && dstToTarget <= playerController.currentNoiseRadius)
        {
            parent.SetData("target", playerTransform);
            state = NodeState.SUCCESS;
            return state;
        }

        // 3. Frontal angular vision cone
        if (dstToTarget <= viewRadius)
        {
            if (Vector3.Angle(enemyTransform.forward, dirToTarget) < viewAngle / 2f)
            {
                if (!Physics.Raycast(eyePos, dirToTarget, dstToTarget, obstacleMask))
                {
                    parent.SetData("target", playerTransform);
                    state = NodeState.SUCCESS;
                    return state;
                }
            }
        }

        parent.ClearData("target");
        state = NodeState.FAILURE;
        return state;
    }
}