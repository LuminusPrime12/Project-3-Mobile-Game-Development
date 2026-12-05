using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    private VisualElement _gameEndedMenu;
    private Label _resultLabel;
    private Label _timerLabel;
    private Label _attemptsLabel;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _gameEndedMenu = root.Q("GameEndedMenuVisualTree");
        _resultLabel = root.Q<Label>("ResultLabel");
        _timerLabel = root.Q<Label>("TimerLabel");
        _attemptsLabel = root.Q<Label>("AttemptsLabel");
    }

    private void Start()
    {
        HideAllMenus();
    }

    public void HideAllMenus()
    {
        _gameEndedMenu.style.display = DisplayStyle.None;
    }

    public void DisplayGameEndedMenu(bool won)
    {
        _resultLabel.text = won ? "Universe Escaped!" : "Game Over";
        _gameEndedMenu.style.display = DisplayStyle.Flex;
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