using UnityEngine;

public class GamePlayState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;

    public GamePlayState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("STATE: Game Play");

        _controller.Player.OnDied += HandlePlayerDied;
        _controller.Player.OnReachedGoal += HandleReachedGoal;
        _controller.HUD.PauseClicked += HandlePauseClicked;

        _controller.HUD.SetPauseButtonVisible(true);
        _controller.Player.CanMove = true;
    }

    public override void Exit()
    {
        base.Exit();

        _controller.Player.CanMove = false;
        _controller.HUD.SetPauseButtonVisible(false);

        _controller.Player.OnDied -= HandlePlayerDied;
        _controller.Player.OnReachedGoal -= HandleReachedGoal;
        _controller.HUD.PauseClicked -= HandlePauseClicked;
        _controller.HUD.SetPowerUp(PowerUpType.None, 0f);
    }

    public override void Tick()
    {
        base.Tick();

        // Timer is on the controller, so pausing/resuming doesn't reset it
        _controller.RunTime += Time.deltaTime;
        _controller.HUD.SetTimer(_controller.RunTime);
        PlayerPowerUps powerUps = _controller.Player.PowerUps;
        if (powerUps != null)
            _controller.HUD.SetPowerUp(powerUps.Current, powerUps.TimeLeft);
    }

    private void HandlePlayerDied()
    {
        _controller.PlayerWon = false;
        _stateMachine.ChangeState(_stateMachine.EndedState);
    }

    private void HandleReachedGoal()
    {
        _controller.PlayerWon = true;
        _stateMachine.ChangeState(_stateMachine.EndedState);
    }

    private void HandlePauseClicked()
    {
        _stateMachine.ChangeState(_stateMachine.PausedState);
    }
}