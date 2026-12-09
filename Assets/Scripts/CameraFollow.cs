using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform rotationTarget;
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -8f);
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Smoothing")]
    [SerializeField, Min(0.01f)] private float rotationSmoothTime = 0.15f;
    [SerializeField] private float lookAtHeight = 0.8f;

    private float smoothedYaw;
    private float yawVelocity;
    private bool isInitialized;

    private void FixedUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.fixedDeltaTime
        );
    }

    private void Start()
    {
        FindRotationTarget();
        InitializeCamera();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        float targetYaw = rotationTarget.eulerAngles.y;

        smoothedYaw = Mathf.SmoothDampAngle(
            smoothedYaw,
            targetYaw,
            ref yawVelocity,
            rotationSmoothTime,
            Mathf.Infinity,
            Time.deltaTime
        );

        UpdateCameraTransform();
    }

    private void FindRotationTarget()
    {
        if (rotationTarget != null || target == null)
            return;

        TankController tankController = target.GetComponent<TankController>();

        if (tankController != null)
        {
            rotationTarget = tankController.TurretPivot;
        }
        else
        {
            rotationTarget = target;
        }
    }
    private void InitializeCamera()
    {
        if (target == null)
            return;

        smoothedYaw = rotationTarget != null
            ? rotationTarget.eulerAngles.y
            : target.eulerAngles.y;

        yawVelocity = 0f;
        isInitialized = true;

        UpdateCameraTransform();
    }

    private void UpdateCameraTransform()
    {
        Quaternion orbitRotation = Quaternion.Euler(0f, smoothedYaw, 0f);

        Vector3 cameraPosition = target.position + orbitRotation * offset;
        Vector3 lookPosition = target.position + Vector3.up * lookAtHeight;

        transform.SetPositionAndRotation(
            cameraPosition,
            Quaternion.LookRotation(lookPosition - cameraPosition, Vector3.up)
        );
    }
}
