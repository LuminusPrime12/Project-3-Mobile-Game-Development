using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRunner : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private InputBroadcaster _input;
    [SerializeField] private PlayerPowerUps _powerUps;

    [Header("Running")]
    [SerializeField] private float _runSpeed = 6f;
    [SerializeField] private float _slowMultiplier = 0.5f;
    [SerializeField] private float _fastMultiplier = 1.5f;

    [Header("Jumping")]
    [SerializeField] private float _jumpVelocity = 9f;
    [SerializeField] private float _shortJumpMultiplier = 0.5f;
    [SerializeField] private float _groundCheckDistance = 0.6f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("Death")]
    [SerializeField] private GameObject _deathEffect;
    [SerializeField] private GameObject _art;

    [Header("Audio")]
    [SerializeField] private AudioClip _jumpSound;
    [SerializeField] private AudioClip _teleportSound;
    [SerializeField] private AudioClip _deathSound;

    public bool CanMove { get; set; }
    public PlayerPowerUps PowerUps => _powerUps;
    public bool IsOnGround => IsGrounded();

    public event Action OnDied;
    public event Action OnReachedGoal;
    public event Action OnTeleported;

    private Rigidbody _rb;
    private bool _jumpRequested;
    private bool _isRising;
    private float _halfHeight = 0.5f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule != null) _halfHeight = capsule.height * 0.5f;
    }

    private void Update()
    {
        if (!CanMove) return;

        if (_input.TapStartedThisFrame && _input.IsHoldingCenter && IsGrounded())
            _jumpRequested = true;
    }

    private void FixedUpdate()
    {
        if (!CanMove)
        {
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 v = _rb.linearVelocity;

        float speed = _runSpeed;
        if (_input.IsHoldingLeft) speed *= _slowMultiplier;
        else if (_input.IsHoldingRight) speed *= _fastMultiplier;
        v.x = speed;

        if (_jumpRequested)
        {
            _jumpRequested = false;

            if (_powerUps != null && _powerUps.Current == PowerUpType.Teleport)
            {
                Teleport();
                v.y = 0f;
            }
            else
            {
                v.y = _jumpVelocity;
                _isRising = true;
                AudioHelper.PlayClip2D(_jumpSound, 0.7f);
            }
        }

        if (_isRising)
        {
            if (v.y <= 0f) _isRising = false;
            else if (!_input.IsTapPressed)
            {
                v.y *= _shortJumpMultiplier;
                _isRising = false;
            }
        }

        _rb.linearVelocity = v;
    }

    private void Teleport()
    {
        float height = (_jumpVelocity * _jumpVelocity) / (2f * Mathf.Abs(Physics.gravity.y));

        if (Physics.Raycast(_rb.position, Vector3.up, out RaycastHit hit, height + _halfHeight, _groundLayer))
            height = Mathf.Max(0f, hit.distance - _halfHeight - 0.05f);

        Vector3 target = _rb.position + Vector3.up * height;
        _rb.position = target;
        transform.position = target;
        AudioHelper.PlayClip2D(_teleportSound, 0.8f);
        OnTeleported?.Invoke();
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance, _groundLayer);
    }

    private void OnTriggerEnter(Collider other) => HandleContact(other);
    private void OnCollisionEnter(Collision collision) => HandleContact(collision.collider);

    private void HandleContact(Collider other)
    {
        if (!CanMove) return;

        if (other.CompareTag("Goal"))
        {
            ReachGoal();
            return;
        }

        if (other.CompareTag("Pit"))
        {
            Debug.Log("Fell into " + other.name);
            Die();
            return;
        }

        if (!other.CompareTag("Hazard")) return;

        if (_powerUps != null && _powerUps.TryAbsorbHit(other)) return;

        Debug.Log("Killed by " + other.name);
        Die();
    }

    private void Die()
    {
        if (!CanMove) return;
        CanMove = false;
        AudioHelper.PlayClip2D(_deathSound);
        if (_deathEffect != null)
            Instantiate(_deathEffect, transform.position, Quaternion.identity);
        if (_art != null)
            _art.SetActive(false);

        OnDied?.Invoke();
    }

    private void ReachGoal()
    {
        if (!CanMove) return;
        CanMove = false;
        OnReachedGoal?.Invoke();
    }
}