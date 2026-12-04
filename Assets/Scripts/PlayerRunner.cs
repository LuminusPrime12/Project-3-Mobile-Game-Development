using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRunner : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private InputBroadcaster _input;

    [Header("Running")]
    [SerializeField] private float _runSpeed = 6f;
    [SerializeField] private float _slowMultiplier = 0.5f;   // hold left edge
    [SerializeField] private float _fastMultiplier = 1.5f;   // hold right edge

    [Header("Jumping")]
    [SerializeField] private float _jumpVelocity = 9f;
    [SerializeField] private float _shortJumpMultiplier = 0.5f; // let go early = lower jump
    [SerializeField] private float _groundCheckDistance = 0.6f;
    [SerializeField] private LayerMask _groundLayer;

    public bool CanMove { get; set; } = false;   // the game states turn this on/off
    public event Action OnDied;
    public event Action OnReachedGoal;

    private Rigidbody _rb;
    private bool _jumpRequested;
    private bool _isRising;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!CanMove) return;
        // read the tap here (every frame) so it's never missed
        if (_input.TapStartedThisFrame && _input.IsHoldingCenter && IsGrounded())
            _jumpRequested = true;
    }

    private void FixedUpdate()
    {
        Vector3 v = _rb.linearVelocity;

        if (!CanMove)
        {
            v.x = 0;
            _rb.linearVelocity = v;
            return;
        }

        // auto-run, slower or faster from the edge zones
        float speed = _runSpeed;
        if (_input.IsHoldingLeft) speed *= _slowMultiplier;
        else if (_input.IsHoldingRight) speed *= _fastMultiplier;
        v.x = speed;

        // jump
        if (_jumpRequested)
        {
            v.y = _jumpVelocity;
            _jumpRequested = false;
            _isRising = true;
        }
        // finger lifted while still going up: cut the jump short
        else if (_isRising && v.y > 0 && !_input.IsTapPressed)
        {
            v.y *= _shortJumpMultiplier;
            _isRising = false;
        }
        if (v.y <= 0) _isRising = false;

        _rb.linearVelocity = v;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance, _groundLayer);
    }

    private void Die()
    {
        if (!CanMove) return;      // only once, and only while playing
        CanMove = false;
        OnDied?.Invoke();
    }

    private void ReachGoal()
    {
        if (!CanMove) return;
        CanMove = false;
        OnReachedGoal?.Invoke();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard")) { Debug.Log("Killed by " + other.name); Die(); }
        else if (other.CompareTag("Goal")) ReachGoal();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Hazard")) { Debug.Log("Killed by " + collision.collider.name); Die(); }
    }
}