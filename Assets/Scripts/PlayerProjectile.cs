using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float _lifetime = 2f;

    private Rigidbody _rb;
    private Vector3 _velocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction, float speed)
    {
        direction.z = 0f;
        _velocity = direction.normalized * speed;
        Destroy(gameObject, _lifetime);
    }

    private void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _velocity * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Fireball hit " + other.name + " (tag " + other.tag + ", layer " + LayerMask.LayerToName(other.gameObject.layer) + ")");
        // Hit an enemy: kill it
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.Kill();
            Destroy(gameObject);
            return;
        }

        // Hit an enemy bullet: both disappear
        if (other.GetComponent<EnemyProjectile>() != null)
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            return;
        }

        // Hit the floor or an obstacle: fizzle out
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.CompareTag("Hazard"))
            Destroy(gameObject);
    }
}