using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "GameLevel";

    private Button _playButton;
    private Button _resetButton;
    private Button _quitButton;
    private Label _bestTimeLabel;
    private Label _attemptsLabel;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _playButton = root.Q<Button>("PlayButton");
        _resetButton = root.Q<Button>("ResetButton");
        _quitButton = root.Q<Button>("QuitButton");
        _bestTimeLabel = root.Q<Label>("BestTimeLabel");
        _attemptsLabel = root.Q<Label>("DeathsLabel");

        _playButton.clicked += OnPlayClicked;
        _resetButton.clicked += OnResetClicked;
        _quitButton.clicked += OnQuitClicked;

        RefreshStats(); // load save data
    }

    private void OnDisable()
    {
        _playButton.clicked -= OnPlayClicked;
        _resetButton.clicked -= OnResetClicked;
        _quitButton.clicked -= OnQuitClicked;
    }

    private void RefreshStats()
    {
        // First use of SaveManager.Instance creates it and loads the file
        SaveData save = SaveManager.Instance.ActiveSaveData;

        _bestTimeLabel.text = save.BestTime > 0f
            ? "Best Escape: " + save.BestTime.ToString("0.00") + "s"
            : "Best Escape: --";

        _attemptsLabel.text = "Deaths: " + save.Deaths;
    }

    private void OnPlayClicked()
    {
        GameController.ResetRun();
        SceneManager.LoadScene(_gameSceneName);
    }

    private void OnResetClicked()
    {
        SaveManager.Instance.ResetSave();
        RefreshStats(); // update the labels so I can see it worked
    }

    private void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stop Play mode in the editor
#endif
    }
}