using UnityEngine;
using UnityEngine.AI;

public class EnemyAttackState : EnemyStateBase
{
    [SerializeField] private Transform turretPivot;
    [SerializeField] private TankShooter shooter;
    [Space]
    [SerializeField] private float aimHeight = 0.8f;
    [SerializeField] private float turretRotationSpeed = 90f;
    [SerializeField, Range(0f, 30f)] private float shootAngle = 5f;
    [Space]
    [SerializeField, Min(0f)] private float attackRange = 10f;

    private Transform player;
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    public override void Launch()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }

    public override void OnUpdate()
    {
        AimAtPlayer();

        if (IsAimedAtPlayer())
            shooter.TryShoot();
    }

    private void AimAtPlayer()
    {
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

    private bool IsAimedAtPlayer()
    {
        Vector3 directionToPlayer =
            player.position - turretPivot.position;

        directionToPlayer.y = 0f;

        if (directionToPlayer.sqrMagnitude < 0.001f)
            return false;

        float angle = Vector3.Angle(
            turretPivot.forward,
            directionToPlayer.normalized
        );

        if(angle <= shootAngle)
            return true;
        else
            return false;
    }

    public override bool CanLaunch()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );
        return distanceToPlayer <= attackRange;
    }
    public override bool CanByStoped()
    {
        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );
        return distanceToPlayer > attackRange;
    }

    public override void DrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
