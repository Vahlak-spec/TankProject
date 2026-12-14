using UnityEngine;
using UnityEngine.AI;

public class EnemyAgreState : EnemyStateBase
{
    [SerializeField, Min(0.02f)] private float pathUpdateInterval = 0.25f;
    [SerializeField] private float aimHeight = 0.8f;
    [Space]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private float turretRotationSpeed = 90f;
    [Space]
    [SerializeField] private float minDistanceToPlayer = 18;
    [SerializeField] private float maxDistanceToPlayer = 25f;
    [Space]
    [SerializeField] private HealthModule healthModule;

    private NavMeshAgent agent;
    private Transform player;

    private float damageTime;
    private float nextPathUpdateTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        healthModule.OnTakeDamage += OnTakeDamage;

        damageTime = float.MinValue;
    }

    private void OnTakeDamage()
    {
        damageTime = Time.time + 1f;
    }

    public override bool CanByStoped()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );

        if(distanceToPlayer > maxDistanceToPlayer || distanceToPlayer < minDistanceToPlayer)
            return true;

        return false;
    }

    public override bool CanLaunch()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );

        if((distanceToPlayer <= maxDistanceToPlayer 
            && distanceToPlayer >= minDistanceToPlayer) 
            && (Time.time < damageTime)
            )
            return true;

        return false;
    }

    public override void DrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, maxDistanceToPlayer);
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
}
