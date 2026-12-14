using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.VersionControl.Asset;

public class EnemyTankAI : MonoBehaviour
{

    [SerializeField] private EnemyStateBase[] states;
    [Space]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField, Min(0f)] private float destroyDelay = 0.1f;
    [SerializeField] private HealthModule health;

    private EnemyStateBase currentState;

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void Start()
    {
        currentState = states[0];
        currentState.Launch();
    }

    private void Update()
    {

        foreach (var state in states)
        {
            if (state == currentState)
                continue;

            if (state.CanLaunch() && currentState.CanByStoped())
            {
                currentState = state;
                currentState.Launch();
                break;
            }
        }

        
        currentState.OnUpdate();
    }

    private void OnDrawGizmosSelected()
    {
        foreach (var state in states)
        {
            state.DrawGizmos();
        }
    }

    private void HandleDeath()
    {
        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        DisableTank();
        Destroy(gameObject, destroyDelay);
    }

    private void DisableTank()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();

        foreach (Collider tankCollider in colliders)
            tankCollider.enabled = false;

        // в уроці тут GetComponent<TankShooter>(), але в нашому проєкті
        // TankShooter висить на дочірньому TurrelPivod, тому шукаємо в дочірніх
        TankShooter shooter = GetComponentInChildren<TankShooter>();

        if (shooter != null)
            shooter.enabled = false;
    }
}
