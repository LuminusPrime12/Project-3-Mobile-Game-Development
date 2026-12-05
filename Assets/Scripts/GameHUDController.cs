using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    public event Action PauseClicked;
    public event Action ResumeClicked;
    public event Action RestartClicked;
    public event Action MainMenuClicked;

    private VisualElement _gameEndedMenu;
    private VisualElement _pauseMenu;
    private Label _resultLabel;
    private Label _timerLabel;
    private Label _attemptsLabel;
    private Button _pauseButton;
    private Button _resumeButton;
    private Button _restartButton;
    private Button _mainMenuButton;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _gameEndedMenu = root.Q("GameEndedMenuVisualTree");
        _pauseMenu = root.Q("PauseMenuVisualTree");
        _resultLabel = root.Q<Label>("ResultLabel");
        _timerLabel = root.Q<Label>("TimerLabel");
        _attemptsLabel = root.Q<Label>("AttemptsLabel");
        _pauseButton = root.Q<Button>("PauseButton");
        _resumeButton = root.Q<Button>("ResumeButton");
        _restartButton = root.Q<Button>("RestartButton");
        _mainMenuButton = root.Q<Button>("MainMenuButton");

        _pauseButton.clicked += OnPauseButton;
        _resumeButton.clicked += OnResumeButton;
        _restartButton.clicked += OnRestartButton;
        _mainMenuButton.clicked += OnMainMenuButton;
    }

    private void OnDisable()
    {
        _pauseButton.clicked -= OnPauseButton;
        _resumeButton.clicked -= OnResumeButton;
        _restartButton.clicked -= OnRestartButton;
        _mainMenuButton.clicked -= OnMainMenuButton;
    }

    private void Start()
    {
        HideAllMenus();
        SetPauseButtonVisible(false); // only shown during Play
    }

    private void OnPauseButton() => PauseClicked?.Invoke();
    private void OnResumeButton() => ResumeClicked?.Invoke();
    private void OnRestartButton() => RestartClicked?.Invoke();
    private void OnMainMenuButton() => MainMenuClicked?.Invoke();

    public void HideAllMenus()
    {
        _gameEndedMenu.style.display = DisplayStyle.None;
        _pauseMenu.style.display = DisplayStyle.None;
    }

    public void DisplayGameEndedMenu(string message)
    {
        _resultLabel.text = message;
        _gameEndedMenu.style.display = DisplayStyle.Flex;
    }

    public void DisplayPauseMenu(bool show)
    {
        _pauseMenu.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void SetPauseButtonVisible(bool visible)
    {
        _pauseButton.style.visibility = visible ? Visibility.Visible : Visibility.Hidden;
    }

    public void SetTimer(float seconds)
    {
        _timerLabel.text = seconds.ToString("0.00");
    }

    public void SetDeaths(int deaths)
    {
        _attemptsLabel.text = deaths.ToString();
    }
}