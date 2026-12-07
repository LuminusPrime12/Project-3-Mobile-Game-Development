using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("Death Burst")]
    [SerializeField] private ParticleSystem _deathEffect;
    [SerializeField] private Color _burstColorA = Color.white;
    [SerializeField] private Color _burstColorB = Color.gray;
    [SerializeField] private AudioClip _deathSound;
    public bool IsDead { get; private set; }

    public virtual void Kill()
    {
        if (IsDead) return;
        IsDead = true;

        if (_deathEffect != null)
        {
            ParticleSystem burst = Instantiate(_deathEffect, transform.position, Quaternion.identity);

            ParticleSystem.MainModule main = burst.main;
            main.startColor = new ParticleSystem.MinMaxGradient(_burstColorA, _burstColorB);

            burst.Play();
        }

        AudioHelper.PlayClip2D(_deathSound, 0.8f);
        Destroy(gameObject);
    }
}