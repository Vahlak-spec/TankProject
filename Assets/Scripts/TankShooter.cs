using UnityEngine;

public class TankShooter : MonoBehaviour
{
    [SerializeField] private GunConfig config;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Collider ownerCollider;
    [SerializeField] private ParticleSystem gunParticle;
    [SerializeField] private AudioSource gunAudioSource;

    private float nextFireTime;

    public void TryShoot()
    {
        if (config == null ||
            config.ProjectilePrefab == null ||
            firePoint == null)
        {
            Debug.LogWarning(
                "TankShooter налаштований не повністю."
            );
            return;
        }

        if (Time.time < nextFireTime)
            return;

        gunParticle.Play();
        gunAudioSource.PlayOneShot(config.GunSound);

        Projectile projectile = Instantiate
            (
            config.ProjectilePrefab,
            firePoint.position,
            firePoint.rotation
            );

        projectile.Launch(
            config.Damage,
            config.ProjectileSpeed,
            config.ProjectileLifetime,
            firePoint.forward,
            ownerCollider
        );

        nextFireTime = Time.time + config.FireCooldown;
    }
}
