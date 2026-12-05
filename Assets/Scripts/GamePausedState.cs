using UnityEngine;

public class GamePausedState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;

    public GamePausedState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("STATE: Game Paused");

        Time.timeScale = 0f;
        _controller.HUD.DisplayPauseMenu(true);

        _controller.HUD.ResumeClicked += HandleResume;
        _controller.HUD.RestartClicked += HandleRestart;
        _controller.HUD.MainMenuClicked += HandleMainMenu;
    }

    public override void Exit()
    {
        base.Exit();

        Time.timeScale = 1f;
        _controller.HUD.DisplayPauseMenu(false);

        _controller.HUD.ResumeClicked -= HandleResume;
        _controller.HUD.RestartClicked -= HandleRestart;
        _controller.HUD.MainMenuClicked -= HandleMainMenu;
    }

    private void HandleResume()
    {
        _stateMachine.ChangeState(_stateMachine.PlayState);
    }

    private void HandleRestart()
    {
        _controller.ReloadLevel();
    }

    private void HandleMainMenu()
    {
        _controller.LoadMainMenu();
    }
}