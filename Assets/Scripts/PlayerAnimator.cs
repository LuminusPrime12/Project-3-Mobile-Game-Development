using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerRunner _runner;
    [SerializeField] private PlayerPowerUps _powerUps;

    private string _currentState;

    private void Update()
    {
        if (_animator == null || _runner == null || !_animator.gameObject.activeInHierarchy) return;

        _animator.speed = _runner.CanMove ? 1f : 0f;

        string next = ChooseState();
        if (next != _currentState)
        {
            _animator.CrossFade(next, 0f, 0);
            _currentState = next;
        }
    }

    private string ChooseState()
    {
        PowerUpType power = _powerUps != null ? _powerUps.Current : PowerUpType.None;

        if (power == PowerUpType.Teleport) return "Run_Teleport";

        string action = _runner.IsOnGround ? "Run" : "Jump";
        string look = power == PowerUpType.Fire ? "_Fire" : "_Normal";
        return action + look;
    }
}