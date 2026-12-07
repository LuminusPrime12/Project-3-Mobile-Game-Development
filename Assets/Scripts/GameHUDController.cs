using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    [Header("Power-up icons")]
    [SerializeField] private Sprite _fireIcon;
    [SerializeField] private Sprite _teleportIcon;
    [SerializeField] private Sprite _shieldIcon;

    [Header("Audio")]
    [SerializeField] private AudioClip _clickSound;

    private VisualElement _powerUpGroup;
    private VisualElement _powerUpIcon;

    private Label _powerUpTimeLabel;

    private PowerUpType _shownPowerUp = (PowerUpType)(-1);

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
        _powerUpGroup = root.Q("PowerUpGroup");
        _powerUpIcon = root.Q("PowerUpIcon");
        _powerUpTimeLabel = root.Q<Label>("PowerUpTimeLabel");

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
        SetPauseButtonVisible(false);
        SetPowerUp(PowerUpType.None, 0f);
    }
    public void SetPowerUp(PowerUpType type, float timeLeft)
    {
        if (type != _shownPowerUp)
        {
            _shownPowerUp = type;
            _powerUpGroup.style.display = type == PowerUpType.None ? DisplayStyle.None : DisplayStyle.Flex;

            Sprite icon = type switch
            {
                PowerUpType.Fire => _fireIcon,
                PowerUpType.Teleport => _teleportIcon,
                PowerUpType.Shield => _shieldIcon,
                _ => null
            };
            if (icon != null) _powerUpIcon.style.backgroundImage = new StyleBackground(icon);
        }

        if (type != PowerUpType.None)
            _powerUpTimeLabel.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    private void OnPauseButton() { AudioHelper.PlayClip2D(_clickSound); PauseClicked?.Invoke(); }
    private void OnResumeButton() { AudioHelper.PlayClip2D(_clickSound); ResumeClicked?.Invoke(); }
    private void OnRestartButton() { AudioHelper.PlayClip2D(_clickSound); RestartClicked?.Invoke(); }
    private void OnMainMenuButton() { AudioHelper.PlayClip2D(_clickSound); MainMenuClicked?.Invoke(); }

    public void HideAllMenus()
    {
        _gameEndedMenu.style.display = DisplayStyle.None;
        _pauseMenu.style.display = DisplayStyle.None;
    }

    private void ShowWithFade(VisualElement menu)
    {
        menu.style.opacity = 0f;
        menu.style.display = DisplayStyle.Flex;
                                                  // Next UI update, go to fully visible - the transition animates 0 -> 1
        menu.schedule.Execute(() => menu.style.opacity = 1f).StartingIn(1);
    }

    public void DisplayGameEndedMenu(string message)
    {
        _resultLabel.text = message;
        ShowWithFade(_gameEndedMenu);
    }

    public void DisplayPauseMenu(bool show)
    {
        if (show) ShowWithFade(_pauseMenu);
        else _pauseMenu.style.display = DisplayStyle.None;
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