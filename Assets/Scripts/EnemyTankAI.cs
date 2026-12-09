using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.VersionControl.Asset;

public class EnemyTankAI : MonoBehaviour
{

    [SerializeField] private EnemyStateBase[] states;

    [Header("Links")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private TankShooter shooter;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Distances")]
    [SerializeField, Min(0f)] private float detectionRange = 18f;
    [SerializeField, Min(0f)] private float attackRange = 10f;
    [SerializeField, Min(0f)] private float loseRange = 24f;

    [Header("Patrol")]
    [SerializeField, Min(0f)] private float pointReachDistance = 1f;

    [Header("Aiming")]
    [SerializeField, Min(0f)] private float turretRotationSpeed = 90f;
    [SerializeField, Range(0f, 30f)] private float shootAngle = 5f;
    [SerializeField] private float aimHeight = 0.8f;

    [Header("Optimization")]
    [SerializeField, Min(0.02f)] private float pathUpdateInterval = 0.25f;

    private EnemyStateBase currentStateInstance;

    private void Start()
    {
        currentStateInstance = states[0];
        currentStateInstance.Launch();
    }

    private void Update()
    {

        foreach (var state in states)
        {
            if (state == currentStateInstance)
                continue;

            if (state.CanLaunch() && currentStateInstance.CanByStoped())
            {
                currentStateInstance = state;
                currentStateInstance.Launch();
                break;
            }
        }

        
        currentStateInstance.OnUpdate();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
