using System;
using UnityEngine;

public enum PowerUpType { None, Fire, Teleport, Shield }

public class PlayerPowerUps : MonoBehaviour
{
    [SerializeField] private float _duration = 10f;
    [Tooltip("Seconds of invulnerability after a hit removes your power-up")]
    [SerializeField] private float _hitGracePeriod = 1f;

    [Header("Look")]
    [SerializeField] private SpriteRenderer _artRenderer;
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Sprite _fireSprite;
    [SerializeField] private Sprite _teleportSprite;
    [SerializeField] private GameObject _shieldVisual;

    [Header("Fire")]
    [SerializeField] private PlayerProjectile _fireballPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _fireInterval = 0.6f;
    [SerializeField] private float _fireballSpeed = 10f;

    [Header("Audio")]
    [SerializeField] private AudioClip _fireballSound;
    [SerializeField] private AudioClip _powerUpLostSound;

    public PowerUpType Current { get; private set; } = PowerUpType.None;
    public float TimeLeft { get; private set; }
    public bool IsInvulnerable => _graceTimer > 0f;

    public event Action<PowerUpType> OnPowerUpChanged;

    private PlayerRunner _runner;
    private float _graceTimer;
    private float _fireTimer;

    private void Awake()
    {
        _runner = GetComponent<PlayerRunner>();
        ApplyLook();
    }

    private void Update()
    {
        if (_graceTimer > 0f) _graceTimer -= Time.deltaTime;

        if (Current == PowerUpType.None) return;
        if (_runner != null && !_runner.CanMove) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            Deactivate();
            return;
        }

        if (Current == PowerUpType.Fire)
        {
            _fireTimer -= Time.deltaTime;
            if (_fireTimer <= 0f)
            {
                ShootFireball();
                _fireTimer = _fireInterval;
            }
        }
    }

    public void Activate(PowerUpType type)
    {
        Current = type;
        TimeLeft = _duration;
        _fireTimer = 0f;
        ApplyLook();
        OnPowerUpChanged?.Invoke(Current);
    }

    public void Deactivate()
    {
        Current = PowerUpType.None;
        TimeLeft = 0f;
        ApplyLook();
        OnPowerUpChanged?.Invoke(Current);
    }

    public bool TryAbsorbHit(Collider hazard)
    {
        if (IsInvulnerable) return true;
        if (Current == PowerUpType.None) return false;

        Enemy enemy = hazard.GetComponentInParent<Enemy>();
        EnemyProjectile bullet = hazard.GetComponent<EnemyProjectile>();

        if (Current == PowerUpType.Shield && (enemy != null || bullet != null))
        {
            if (enemy != null) enemy.Kill();
            if (bullet != null) Destroy(bullet.gameObject);
            return true;
        }

        if (bullet != null) Destroy(bullet.gameObject);
        AudioHelper.PlayClip2D(_powerUpLostSound);
        Deactivate();
        _graceTimer = _hitGracePeriod;
        return true;
    }

    private void ApplyLook()
    {
        if (_artRenderer != null)
        {
            Sprite sprite = Current switch
            {
                PowerUpType.Fire => _fireSprite,
                PowerUpType.Teleport => _teleportSprite,
                _ => _normalSprite
            };
            if (sprite != null) _artRenderer.sprite = sprite;
        }

        if (_shieldVisual != null)
            _shieldVisual.SetActive(Current == PowerUpType.Shield);
    }

    private void ShootFireball()
    {
        Debug.Log("Fireball shot at " + Time.time.ToString("0.0"));
        if (_fireballPrefab == null) return;

        Vector3 spawn = _firePoint != null
            ? _firePoint.position
            : transform.position + Vector3.right * 0.5f;

        PlayerProjectile fireball = Instantiate(_fireballPrefab, spawn, Quaternion.identity);
        fireball.Launch(Vector3.right, _fireballSpeed);
        AudioHelper.PlayClip2D(_fireballSound, 0.5f);
    }
}