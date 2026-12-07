using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float _lifetime = 4f;
    [SerializeField] private SpriteRenderer _spriteRenderer;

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
    public void SetSkin(Sprite skin)
    {
        if (skin != null && _spriteRenderer != null)
            _spriteRenderer.sprite = skin;
    }
    private void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _velocity * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            Destroy(gameObject);
    }
}