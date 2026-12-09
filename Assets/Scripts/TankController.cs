using UnityEngine;

public class TankController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("Acceleration")]
    [SerializeField] private float acceleration = 3f;
    [SerializeField] private float deceleration = 5f;
    [SerializeField] private float turnAcceleration = 6f;

    [Header("Turret")]
    [SerializeField] private TankShooter tankShooter;
    [SerializeField] private Transform turretPivot;
    [SerializeField] private float turretKeyboardRotationSpeed = 75f;
    [SerializeField, Min(0f)] private float turretMouseSensitivity = 0.15f;
    public Transform TurretPivot => turretPivot;

    private Rigidbody tankRigidbody;

    private float targetMoveInput;
    private float targetTurnInput;
    private float currentMoveInput;
    private float currentTurnInput;
    private Vector3 previousMousePosition;

    private void Awake()
    {
        tankRigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        targetMoveInput = Input.GetAxisRaw("Vertical");
        targetTurnInput = Input.GetAxisRaw("Horizontal");
        AimTurret();

        if (Input.GetKey(KeyCode.Space))
            tankShooter.TryShoot();
    }
    private void FixedUpdate()
    {
        SmoothInput();
        MoveTank();
    }
    private void SmoothInput()
    {
        float moveChangeSpeed;
        if (targetMoveInput == 0f)
        {
            moveChangeSpeed = deceleration;
        }
        else
        {
            moveChangeSpeed = acceleration;
        }

        currentMoveInput = Mathf.MoveTowards(
            currentMoveInput,
            targetMoveInput,
            moveChangeSpeed * Time.fixedDeltaTime
        );

        currentTurnInput = Mathf.MoveTowards(
            currentTurnInput,
            targetTurnInput,
            turnAcceleration * Time.fixedDeltaTime
        );
    }

    private void MoveTank()
    {
        float turn =
            currentTurnInput *
            rotationSpeed *
            Time.fixedDeltaTime;

        Quaternion rotationDelta =
            Quaternion.Euler(0f, turn, 0f);

        Quaternion nextRotation =
            tankRigidbody.rotation * rotationDelta;

        Vector3 moveDirection =
            nextRotation * Vector3.forward;

        Vector3 nextPosition =
            tankRigidbody.position +
            moveDirection *
            currentMoveInput *
            moveSpeed *
            Time.fixedDeltaTime;

        tankRigidbody.MoveRotation(nextRotation);
        //tankRigidbody.MovePosition(nextPosition);

        tankRigidbody.linearVelocity = moveDirection * currentMoveInput * moveSpeed;
    }

    private void AimTurret()
    {

        if (turretPivot == null)
            return;

        float keyboardInput = GetButtonAxis(KeyCode.Z, KeyCode.X);

        float rotationAmount = keyboardInput * turretKeyboardRotationSpeed * Time.deltaTime;

        turretPivot.Rotate(0f, rotationAmount, 0f, Space.Self);
    }
    private static float GetButtonAxis(KeyCode negativeKey, KeyCode positiveKey)
    {
        float result = 0f;

        if(Input.GetKey(negativeKey))
            result -= 1f;
        if(Input.GetKey(positiveKey))
            result += 1f;

        return result;
    }
}
