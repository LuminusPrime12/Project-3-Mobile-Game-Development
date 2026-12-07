using Unity.VisualScripting;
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
    [Tooltip("Scene to load after escaping this one. Leave EMPTY on the final level.")]
    [SerializeField] private string _nextLevelSceneName = "";

    [Header("Audio")]
    [SerializeField] private AudioClip _levelWinSound;
    [SerializeField] private AudioClip _finalWinSound;
    public AudioClip LevelWinSound => _levelWinSound;
    public AudioClip FinalWinSound => _finalWinSound;
    public InputBroadcaster Input => _input;
    public PlayerRunner Player => _player;
    public GameHUDController HUD => _hud;

    public bool PlayerWon { get; set; }
    private static float s_runTime;
    public float RunTime { get => s_runTime; set => s_runTime = value; }
    public static void ResetRun() { s_runTime = 0f; }
    public void ReloadLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }
    public bool IsFinalLevel => string.IsNullOrEmpty(_nextLevelSceneName);

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_nextLevelSceneName);
    }
}