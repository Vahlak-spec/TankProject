using UnityEngine;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private Rigidbody projectileRigidbody;
    private int damage;
    private float lifetime;
    private Collider ownerCollider;
    [SerializeField] private GameObject impactEffectPrefab;

    private void Awake()
    {
        if (projectileRigidbody == null)
        {
            projectileRigidbody = GetComponent<Rigidbody>();
        }
    }

    public void Launch(
        int damage,
        float speed,
        float lifetime,
        Vector3 direction,
        Collider ownerCollider
    )
    {
        this.damage = damage;
        this.lifetime = lifetime;
        this.ownerCollider = ownerCollider;

        transform.rotation = Quaternion.LookRotation(direction);

        projectileRigidbody.linearVelocity = direction * speed;

        Destroy(gameObject, this.lifetime);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider == ownerCollider)
            return;

        IDamageable damageable = collision.collider.GetComponentInParent<IDamageable>();

        if (damageable != null)
            damageable.TakeDamage(damage);

        ContactPoint contact = collision.GetContact(0);

        Instantiate(
        impactEffectPrefab,
        contact.point,
        Quaternion.LookRotation(contact.normal)
    );

        Destroy(gameObject);
    }
}
