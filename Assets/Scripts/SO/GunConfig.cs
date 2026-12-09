using UnityEngine;

[CreateAssetMenu(fileName = "GunConfig", menuName = "Scriptable Objects/GunConfig")]
public class GunConfig : ScriptableObject
{
    public int Damage => _damage;
    public float ProjectileSpeed => _projectileSpeed;
    public float ProjectileLifetime => _projectileLifetime;
    public float FireCooldown => fireCooldown;
    public Projectile ProjectilePrefab => _projectilePrefab;
    public AudioClip GunSound => _gunSound;

    [SerializeField] private int _damage = 25;
    [SerializeField] private float _projectileSpeed = 18;
    [SerializeField] private float _projectileLifetime = 5f;
    [SerializeField] private float fireCooldown = 0.7f;
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private AudioClip _gunSound;
}
