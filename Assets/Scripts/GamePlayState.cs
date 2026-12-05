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
        _controller.Player.CanMove = true;
    }

    public override void Exit()
    {
        base.Exit();
        _controller.Player.CanMove = false;
        _controller.Player.OnDied -= HandlePlayerDied;
        _controller.Player.OnReachedGoal -= HandleReachedGoal;
    }

    public override void Tick()
    {
        base.Tick();
        _controller.HUD.SetTimer(StateDuration);
    }
    private void HandlePlayerDied()
    {
        _controller.PlayerWon = false;
        _stateMachine.ChangeState(_stateMachine.EndedState);
    }

    private void HandleReachedGoal()
    {
        _controller.PlayerWon = true;
        _controller.RunTime = StateDuration;
        _stateMachine.ChangeState(_stateMachine.EndedState);
    }
}