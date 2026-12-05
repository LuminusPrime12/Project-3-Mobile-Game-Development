using UnityEngine;

public class GameSetupState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;

    public GameSetupState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("STATE: Game Setup");
        SaveData save = SaveManager.Instance.ActiveSaveData;
        save.Attempts++;
        SaveManager.Instance.Save();
        _controller.HUD.SetDeaths(save.Deaths);
        Debug.Log("Attempt #" + save.Attempts + " | Best time: " + save.BestTime);
        Debug.Log("Load save data, spawn the robot, build the level");
    }

    public override void Tick()
    {
        base.Tick();
        _stateMachine.ChangeState(_stateMachine.PlayState);
    }
}