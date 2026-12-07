using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WalkerEnemy : Enemy
{
    [SerializeField] private float _speed = 2f;
    [Tooltip("How far it walks left AND right of where you placed it")]
    [SerializeField] private float _patrolDistance = 2f;
    [SerializeField] private Transform _art;
    [Tooltip("Tick if your sprite was drawn facing LEFT")]
    [SerializeField] private bool _artFacesLeft = false;

    private Rigidbody _rb;
    private Vector3 _startPos;
    private int _direction = -1; // start walking left, toward the player

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _startPos = transform.position;
        UpdateFacing();
    }

    private void FixedUpdate()
    {
        Vector3 next = _rb.position + Vector3.right * _direction * _speed * Time.fixedDeltaTime;

        // Turn around at either end of the patrol
        if (next.x <= _startPos.x - _patrolDistance)
        {
            next.x = _startPos.x - _patrolDistance;
            _direction = 1;
            UpdateFacing();
        }
        else if (next.x >= _startPos.x + _patrolDistance)
        {
            next.x = _startPos.x + _patrolDistance;
            _direction = -1;
            UpdateFacing();
        }

        _rb.MovePosition(next);
    }

    private void UpdateFacing()
    {
        if (_art == null) return;
        int facing = _artFacesLeft ? -_direction : _direction;
        Vector3 scale = _art.localScale;
        scale.x = Mathf.Abs(scale.x) * facing;
        _art.localScale = scale;
    }

    // Yellow line in the Scene view showing the patrol range
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? _startPos : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(center + Vector3.left * _patrolDistance,
                        center + Vector3.right * _patrolDistance);
    }
}