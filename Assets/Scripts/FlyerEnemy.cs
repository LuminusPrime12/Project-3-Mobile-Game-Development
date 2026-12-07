using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FlyerEnemy : Enemy
{
    [Tooltip("How far up AND down it bobs")]
    [SerializeField] private float _bobHeight = 1f;
    [SerializeField] private float _bobSpeed = 2f;
    [Tooltip("0 = hovers in place. Above 0 = slowly drifts left toward the player")]
    [SerializeField] private float _driftSpeed = 0f;

    private Rigidbody _rb;
    private Vector3 _startPos;
    private float _phase;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _startPos = transform.position;
        _phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void FixedUpdate()
    {
        float y = _startPos.y + Mathf.Sin(Time.time * _bobSpeed + _phase) * _bobHeight;
        float x = _rb.position.x - _driftSpeed * Time.fixedDeltaTime;
        _rb.MovePosition(new Vector3(x, y, 0f));
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? _startPos : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center + Vector3.down * _bobHeight, center + Vector3.up * _bobHeight);
    }
}