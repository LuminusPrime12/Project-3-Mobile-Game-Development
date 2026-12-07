using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    [Tooltip("On = gives a random power-up. Off = always gives the Type below (useful for testing).")]
    [SerializeField] private bool _random = true;
    [SerializeField] private PowerUpType _type = PowerUpType.Shield;
    [Tooltip("Avoid re-rolling the power-up you already have")]
    [SerializeField] private bool _avoidCurrent = true;
    [SerializeField] private AudioClip _pickupSound;

    private static readonly PowerUpType[] Choices =
        { PowerUpType.Fire, PowerUpType.Teleport, PowerUpType.Shield };

    private void OnTriggerEnter(Collider other)
    {
        PlayerPowerUps powerUps = other.GetComponentInParent<PlayerPowerUps>();
        if (powerUps == null) return;
        AudioHelper.PlayClip2D(_pickupSound);
        PowerUpType chosen = _random ? RollRandom(powerUps.Current) : _type;
        powerUps.Activate(chosen);
        Debug.Log("Picked up: " + chosen);

        Destroy(gameObject);
    }

    private PowerUpType RollRandom(PowerUpType current)
    {
        PowerUpType roll = Choices[Random.Range(0, Choices.Length)];

        if (_avoidCurrent && roll == current)
        {
            int index = System.Array.IndexOf(Choices, roll);
            roll = Choices[(index + Random.Range(1, Choices.Length)) % Choices.Length];
        }
        return roll;
    }
}