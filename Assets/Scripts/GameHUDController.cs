using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    private VisualElement _gameEndedMenu;
    private Label _resultLabel;

    private void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _gameEndedMenu = root.Q("GameEndedMenuVisualTree");
        _resultLabel = _gameEndedMenu.Q<Label>("ResultLabel");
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
}