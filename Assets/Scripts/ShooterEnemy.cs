using UnityEngine;

public class ShooterEnemy : Enemy
{
    [SerializeField] private EnemyProjectile _projectilePrefab;
    [Tooltip("Sprite for this shooter's bullets. Leave empty to use the prefab's default sprite.")]
    [SerializeField] private Sprite _projectileSkin;
    [Tooltip("Empty child object where bullets spawn")]
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _fireInterval = 2f;
    [Tooltip("Delay before the FIRST shot once the player is in range")]
    [SerializeField] private float _firstShotDelay = 0.3f;
    [SerializeField] private float _projectileSpeed = 8f;
    [Tooltip("Only shoots when the player is closer than this")]
    [SerializeField] private float _range = 12f;
    [Tooltip("On = aims at the player. Off = always shoots straight left")]
    [SerializeField] private bool _aimAtPlayer = true;
    [SerializeField] private AudioClip _shootSound;

    private Transform _player;
    private float _timer;

    private void Start()
    {
        PlayerRunner runner = FindAnyObjectByType<PlayerRunner>();
        if (runner != null) _player = runner.transform;
        _timer = _firstShotDelay;
    }

    private void Update()
    {
        if (_player == null) return;

        bool inFront = _player.position.x < transform.position.x;
        bool inRange = Vector3.Distance(_player.position, transform.position) <= _range;
        if (!inFront || !inRange) return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            Shoot();
            _timer = _fireInterval;
        }
    }

    private void Shoot()
    {
        Vector3 spawn = _firePoint != null ? _firePoint.position : transform.position;
        Vector3 dir = _aimAtPlayer ? (_player.position - spawn) : Vector3.left;

        EnemyProjectile bullet = Instantiate(_projectilePrefab, spawn, Quaternion.identity);
        bullet.SetSkin(_projectileSkin);
        bullet.Launch(dir, _projectileSpeed);
        AudioHelper.PlayClip2D(_shootSound, 0.6f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }
}