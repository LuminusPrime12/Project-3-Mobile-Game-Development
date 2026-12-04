using UnityEngine;

public class GameEndedState : State
{
    private const float InputDelay = 0.75f;

    private GameFSM _stateMachine;
    private GameController _controller;

    public GameEndedState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log(_controller.PlayerWon ? "STATE: Game Ended - WIN" : "STATE: Game Ended - LOSE");
        _controller.HUD.DisplayGameEndedMenu(_controller.PlayerWon);
    }

    public override void Tick()
    {
        base.Tick();
        // tap anywhere to try again
        if (StateDuration >= InputDelay && _controller.Input.TapStartedThisFrame)
            _controller.ReloadLevel();
    }
}
