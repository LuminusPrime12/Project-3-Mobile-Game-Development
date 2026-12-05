using UnityEngine;
using UnityEngine.SceneManagement;
public class GameController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private InputBroadcaster _input;
    [SerializeField] private PlayerRunner _player;
    [SerializeField] private GameHUDController _hud;

    [Header("Scenes")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    public InputBroadcaster Input => _input;
    public PlayerRunner Player => _player;
    public GameHUDController HUD => _hud;

    // set by GamePlayState, read by GameEndedState
    public bool PlayerWon { get; set; }
    public float RunTime { get; set; }
    public void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(_mainMenuSceneName);
    }
}