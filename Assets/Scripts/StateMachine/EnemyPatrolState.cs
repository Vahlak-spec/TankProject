using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState : EnemyStateBase
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField, Min(0f)] private float pointReachDistance = 1f;

    private int patrolPointIndex = 0;
    private NavMeshAgent agent;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    public override void Launch()
    {
        agent.isStopped = false;
        SetPatrolDestination();
    }

    public override void OnUpdate()
    {
        if (!agent.pathPending && agent.remainingDistance <= pointReachDistance)
        {
            patrolPointIndex = (patrolPointIndex + 1) % patrolPoints.Length;

            SetPatrolDestination();
        }
    }

    private void SetPatrolDestination()
    {
        Transform point = patrolPoints[patrolPointIndex];

        if (point != null)
            agent.SetDestination(point.position);
    }

    public override bool CanLaunch()
    {
        return true;
    }
    public override bool CanByStoped()
    {
        return true;
    }

    public override void DrawGizmos() { }
}
