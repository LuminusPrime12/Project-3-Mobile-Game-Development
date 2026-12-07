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
        Debug.Log("STATE: Game Ended - " + (_controller.PlayerWon ? "WIN" : "LOSE"));

        SaveData save = SaveManager.Instance.ActiveSaveData;
        string message;

        if (!_controller.PlayerWon)
        {
            save.Deaths++;
            _controller.HUD.SetDeaths(save.Deaths);
            message = "Game Over";
        }
        else if (!_controller.IsFinalLevel)
        {
            AudioHelper.PlayClip2D(_controller.LevelWinSound);
            message = "Universe Escaped!";
        }
        else
        {
            LevelMusic.PlayTrack(_controller.FinalWinSound);
            save.Wins++;

            if (save.BestTime <= 0f || _controller.RunTime < save.BestTime)
            {
                save.BestTime = _controller.RunTime;
                Debug.Log("NEW BEST TIME: " + save.BestTime.ToString("0.00") + "s");
            }

            message = "All Universes Escaped!";
        }

        SaveManager.Instance.Save();
        _controller.HUD.DisplayGameEndedMenu(message);
    }

    public override void Tick()
    {
        base.Tick();

        if (StateDuration < InputDelay || !_controller.Input.TapStartedThisFrame)
            return;

        if (!_controller.PlayerWon)
        {
            _controller.ReloadLevel();
        }
        else if (!_controller.IsFinalLevel)
        {
            _controller.LoadNextLevel();
        }
        else
        {
            GameController.ResetRun();
            _controller.LoadMainMenu();
        }
    }
}