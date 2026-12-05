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

        SaveData save = SaveManager.Instance.ActiveSaveData;

        if (_controller.PlayerWon)
        {
            save.Wins++;

            if (save.BestTime <= 0f || _controller.RunTime < save.BestTime)
            {
                save.BestTime = _controller.RunTime;
                Debug.Log("NEW BEST TIME: " + save.BestTime.ToString("0.00") + "s");
            }
        }
        else
        {
            save.Deaths++;
            _controller.HUD.SetDeaths(save.Deaths); // skull number ticks up the moment you die
        }

        SaveManager.Instance.Save();
    }

    public override void Tick()
    {
        base.Tick();
        // tap anywhere to try again
        if (StateDuration >= InputDelay && _controller.Input.TapStartedThisFrame)
            _controller.ReloadLevel();
    }
}
