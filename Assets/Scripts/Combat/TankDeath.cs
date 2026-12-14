using UnityEngine;

[RequireComponent(typeof(HealthModule))]
public class TankDeath : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField, Min(0f)] private float destroyDelay = 0.1f;
    [SerializeField] private HealthModule health;

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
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
        Collider[] colliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider tankCollider in colliders)
            tankCollider.enabled = false;

        // в уроці тут GetComponent<TankShooter>(), але в нашому проєкті
        // TankShooter висить на дочірньому TurrelPivod, тому шукаємо в дочірніх
        TankShooter shooter = GetComponentInChildren<TankShooter>();

        if (shooter != null)
            shooter.enabled = false;
    }
}
