using UnityEngine;
using UnityEngine.AI;

public class EnemyChaseState : EnemyStateBase
{
    [SerializeField, Min(0.02f)] private float pathUpdateInterval = 0.25f;
    [SerializeField] private float aimHeight = 0.8f;
    [Space]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private float turretRotationSpeed = 90f;
    [Space]
    [SerializeField] private float minRange = 10;
    [SerializeField] private float maxRange = 18f;

    private Transform player;
    private NavMeshAgent agent;
    private float nextPathUpdateTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public override void Launch()
    {
        agent.isStopped = false;
        nextPathUpdateTime = 0f;
    }

    public override void OnUpdate()
    {
        ChasePlayer();
        AimAtPlayer();
    }

    private void ChasePlayer()
    {
        if (Time.time < nextPathUpdateTime)
            return;

        nextPathUpdateTime = Time.time + pathUpdateInterval;
        agent.SetDestination(player.position);
    }
    private void AimAtPlayer()
    {
        if (turretPivot == null)
            return;

        Vector3 targetPosition =
            player.position + Vector3.up * aimHeight;

        Vector3 direction =
            targetPosition - turretPivot.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        turretPivot.rotation = Quaternion.RotateTowards(
            turretPivot.rotation,
            targetRotation,
            turretRotationSpeed * Time.deltaTime
        );
    }

    public override bool CanLaunch()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );
        return distanceToPlayer <= maxRange;
    }
    public override bool CanByStoped()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );
        return distanceToPlayer > maxRange || distanceToPlayer < minRange;

    }

    public override void DrawGizmos()
    {
        Gizmos.color = Color.yellow;;
        Gizmos.DrawWireSphere(transform.position, maxRange);
    }
}
