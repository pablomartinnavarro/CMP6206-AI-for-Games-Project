using System.Collections.Generic;
using UnityEngine;

public class EnemyBT : MonoBehaviour
{
    [Header("Movement Speeds")]
    [SerializeField] private float patrolSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 4.2f;
    [SerializeField] private float rotationSpeed = 10.0f;
    [SerializeField] private float waypointTolerance = 1.0f;

    [Header("Vision Settings")]
    [SerializeField] private float viewRadius = 12.0f;
    [Range(0, 360)]
    [SerializeField] private float viewAngle = 90.0f;
    [SerializeField] private int rayCount = 30;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask targetMask;

    [Header("Patrol Circuit")]
    [SerializeField] private Transform[] patrolWaypoints;

    [Header("Pathfinding Reference")]
    [SerializeField] private Pathfinding pathfinding;

    // Root node and chase branch reference for runtime state tracking
    private BTNode rootNode;
    private Sequence chaseSequence;

    // Animation: referencia al Animator del hijo (Guard_Vanguard)
    private Animator animator;

    // Public read-only properties for runtime AI visualization
    public string CurrentStateName { get; private set; } = "Patrol";
    public float ViewRadius => viewRadius;
    public float ViewAngle => viewAngle;
    public LayerMask ObstacleMask => obstacleMask;

    private void Start()
    {
        // Animation: busca el Animator dentro de Guard_Vanguard
        animator = GetComponentInChildren<Animator>();

        if (pathfinding == null)
        {
            pathfinding = FindFirstObjectByType<Pathfinding>();
        }

        // Build the Behaviour Tree hierarchy in memory on start
        rootNode = SetupTree();
    }

    private void Update()
    {
        // Tick the Behaviour Tree from the root every frame
        if (rootNode != null)
        {
            rootNode.Evaluate();
            bool isChasing = chaseSequence != null && chaseSequence.GetData("target") != null;
            CurrentStateName = isChasing ? "Chase" : "Patrol";

            // Animation: envía la velocidad directamente según el estado (igual que en EnemyFSM)
            if (animator != null)
            {
                bool hasPatrolRoute = patrolWaypoints != null && patrolWaypoints.Length > 0;
                float animSpeed = isChasing ? chaseSpeed : (hasPatrolRoute ? patrolSpeed : 0f);
                animator.SetFloat("Speed", animSpeed);
            }
        }
    }

    /*
       BEHAVIOUR TREE STRUCTURE:
                   [ Selector (Root) ]
                      /          \
                     /            \
       [ Sequence (Chase) ]    [ TaskPatrol ]
          /            \
    [ CheckVision ]  [ TaskChase ]
    */
    private BTNode SetupTree()
    {
        // Branch 1: Chase (AND Sequence)
        chaseSequence = new Sequence(new List<BTNode>
        {
            new CheckPlayerInVision(transform, obstacleMask, viewRadius, viewAngle),
            new TaskChase(transform, pathfinding, chaseSpeed, rotationSpeed)
        });

        // Branch 2: Patrol (Leaf Action)
        TaskPatrol patrolTask = new TaskPatrol(transform, pathfinding, patrolWaypoints, patrolSpeed, rotationSpeed, waypointTolerance);

        // Root: Priority Selector (OR)
        Selector root = new Selector(new List<BTNode>
        {
            chaseSequence,
            patrolTask
        });

        return root;
    }

    // Draw the vision cone fan as Scene view Gizmos
    private void OnDrawGizmos()
    {
        Vector3 eyePos = transform.position + Vector3.up * 0.5f;
        float startAngle = -viewAngle / 2f;
        float angleStep = viewAngle / rayCount;

        for (int i = 0; i <= rayCount; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            Vector3 rayDir = DirFromAngle(currentAngle, false);

            int combinedMask = obstacleMask;
            if (targetMask.value != 0) combinedMask |= targetMask.value;

            RaycastHit hit;
            if (Physics.Raycast(eyePos, rayDir, out hit, viewRadius, combinedMask))
            {
                Gizmos.color = hit.collider.CompareTag("Player") ? Color.magenta : new Color(0.2f, 0.6f, 1f, 0.45f);
                Gizmos.DrawLine(eyePos, hit.point);
                Gizmos.DrawSphere(hit.point, 0.05f);
            }
            else
            {
                Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.2f);
                Gizmos.DrawLine(eyePos, eyePos + rayDir * viewRadius);
            }
        }
    }

    private Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.y;
        }
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}