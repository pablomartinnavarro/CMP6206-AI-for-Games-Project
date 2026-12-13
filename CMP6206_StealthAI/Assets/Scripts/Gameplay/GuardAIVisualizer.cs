using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class GuardAIVisualizer : MonoBehaviour
{
    [Header("Overlay Settings")]
    [SerializeField] private bool showVisionCone = true;
    [SerializeField] private bool showStateLabel = true;
    [SerializeField] private KeyCode toggleKey = KeyCode.V;

    [Header("Vision Cone Mesh")]
    [SerializeField] private int coneSegments = 40;
    [SerializeField] private float floorOffset = 0.12f;

    [Header("Floating Label")]
    [SerializeField] private float labelHeightOffset = 1.65f;
    [SerializeField] private float labelFontSize = 4.0f;

    [Header("State Colors")]
    [SerializeField] private Color patrolColor = new Color(0.1f, 0.45f, 1f, 1f);
    [SerializeField] private Color investigateColor = new Color(1f, 0.5f, 0f, 1f);
    [SerializeField] private Color chaseColor = new Color(0.95f, 0.15f, 0.15f, 1f);

    private EnemyFSM enemyFSM;
    private EnemyBT enemyBT;
    private Camera mainCamera;

    private GameObject coneObject;
    private Mesh coneMesh;
    private Material coneMaterial;

    private GameObject labelObject;
    private TextMeshPro stateLabel;

    private bool overlayEnabled = true;

    private void Start()
    {
        enemyFSM = GetComponent<EnemyFSM>();
        enemyBT = GetComponent<EnemyBT>();
        mainCamera = Camera.main;

        CreateVisionConeObject();
        CreateStateLabelObject();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            overlayEnabled = !overlayEnabled;
        }

        if (coneObject != null)
            coneObject.SetActive(overlayEnabled && showVisionCone);

        if (labelObject != null)
            labelObject.SetActive(overlayEnabled && showStateLabel);
    }

    private void LateUpdate()
    {
        if (!overlayEnabled) return;

        string aiType;
        string stateText;
        Color stateColor;
        float viewRadius;
        float viewAngle;
        LayerMask obstacleMask;

        if (enemyFSM != null)
        {
            aiType = "FSM";
            viewRadius = enemyFSM.ViewRadius;
            viewAngle = enemyFSM.ViewAngle;
            obstacleMask = enemyFSM.ObstacleMask;

            switch (enemyFSM.CurrentState)
            {
                case FSMState.Chase:
                    stateText = "CHASE";
                    stateColor = chaseColor;
                    break;
                case FSMState.Investigate:
                    stateText = "INVESTIGATE";
                    stateColor = investigateColor;
                    break;
                default:
                    stateText = "PATROL";
                    stateColor = patrolColor;
                    break;
            }
        }
        else if (enemyBT != null)
        {
            aiType = "BT";
            viewRadius = enemyBT.ViewRadius;
            viewAngle = enemyBT.ViewAngle;
            obstacleMask = enemyBT.ObstacleMask;

            bool isChasing = enemyBT.CurrentStateName == "Chase";
            stateText = isChasing ? "CHASE" : "PATROL";
            stateColor = isChasing ? chaseColor : patrolColor;
        }
        else
        {
            return;
        }

        if (showVisionCone && coneMesh != null)
        {
            UpdateVisionConeMesh(viewRadius, viewAngle, obstacleMask, stateColor);
        }

        if (showStateLabel && stateLabel != null)
        {
            stateLabel.text = $"{aiType}\n{stateText}";
            stateLabel.color = stateColor;

            if (mainCamera == null) mainCamera = Camera.main;
            if (mainCamera != null)
            {
                labelObject.transform.rotation = Quaternion.LookRotation(
                    labelObject.transform.position - mainCamera.transform.position
                );
            }
        }
    }

    private void CreateVisionConeObject()
    {
        coneObject = new GameObject("RuntimeVisionCone");
        coneObject.transform.SetParent(transform, false);

        // Place the cone just above the floor based on the enemy capsule height
        float localBottomY = -1.0f;
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule != null)
        {
            localBottomY = capsule.center.y - (capsule.height * 0.5f);
        }
        coneObject.transform.localPosition = new Vector3(0f, localBottomY + floorOffset, 0f);

        MeshFilter meshFilter = coneObject.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = coneObject.AddComponent<MeshRenderer>();

        coneMesh = new Mesh { name = "VisionConeMesh" };
        meshFilter.mesh = coneMesh;

        Shader coneShader = Shader.Find("Sprites/Default");
        if (coneShader == null)
            coneShader = Shader.Find("Unlit/Color");

        coneMaterial = new Material(coneShader);
        meshRenderer.material = coneMaterial;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    private void CreateStateLabelObject()
    {
        labelObject = new GameObject("AI_StateLabel");
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(0f, labelHeightOffset, 0f);

        stateLabel = labelObject.AddComponent<TextMeshPro>();
        stateLabel.alignment = TextAlignmentOptions.Center;
        stateLabel.fontSize = labelFontSize;
        stateLabel.fontStyle = FontStyles.Bold;
        stateLabel.rectTransform.sizeDelta = new Vector2(4.5f, 1.5f);
    }

    private void UpdateVisionConeMesh(float viewRadius, float viewAngle, LayerMask obstacleMask, Color stateColor)
    {
        int vertexCount = coneSegments + 2;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[coneSegments * 3];

        vertices[0] = Vector3.zero;
        Vector3 eyePos = transform.position + Vector3.up * 0.5f;

        for (int i = 0; i <= coneSegments; i++)
        {
            float angle = (-viewAngle * 0.5f) + (viewAngle * i / coneSegments);
            Vector3 localDir = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad));
            Vector3 worldDir = transform.TransformDirection(localDir);

            float hitDistance = viewRadius;
            if (Physics.Raycast(eyePos, worldDir, out RaycastHit hit, viewRadius, obstacleMask))
            {
                hitDistance = hit.distance;
            }

            vertices[i + 1] = localDir * hitDistance;

            if (i < coneSegments)
            {
                int triIndex = i * 3;
                triangles[triIndex] = 0;
                triangles[triIndex + 1] = i + 1;
                triangles[triIndex + 2] = i + 2;
            }
        }

        coneMesh.Clear();
        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        coneMesh.RecalculateNormals();
        coneMesh.RecalculateBounds();

        Color coneColor = stateColor;
        coneColor.a = (stateColor == chaseColor) ? 0.38f : 0.24f;
        coneMaterial.color = coneColor;
    }

    private void OnDestroy()
    {
        if (coneMesh != null) Destroy(coneMesh);
        if (coneMaterial != null) Destroy(coneMaterial);
    }
}
