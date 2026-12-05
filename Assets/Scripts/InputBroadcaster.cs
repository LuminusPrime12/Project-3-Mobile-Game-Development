using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-100)]
public class InputBroadcaster : MonoBehaviour
{
    [Range(0f, 0.5f)]
    [SerializeField] private float _sideZoneWidth = 0.25f;

    [Tooltip("The HUD's UI Document. Presses that start on one of its buttons are ignored by gameplay.")]
    [SerializeField] private UIDocument _hudDocument;

    public bool IsTapPressed { get; private set; }
    public bool TapStartedThisFrame { get; private set; }
    public bool IsHoldingLeft { get; private set; }
    public bool IsHoldingRight { get; private set; }
    public bool IsHoldingCenter { get; private set; }

    private bool _pressBlocked;

    private void Update()
    {
        IsTapPressed = false;
        TapStartedThisFrame = false;
        IsHoldingLeft = false;
        IsHoldingRight = false;
        IsHoldingCenter = false;

        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        Vector2 screenPos = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
            _pressBlocked = IsOverButton(screenPos);

        if (_pressBlocked) return;

        IsTapPressed = pointer.press.isPressed;
        TapStartedThisFrame = pointer.press.wasPressedThisFrame;

        if (!IsTapPressed) return;

        float x = screenPos.x / Screen.width;
        IsHoldingLeft = x < _sideZoneWidth;
        IsHoldingRight = x > 1f - _sideZoneWidth;
        IsHoldingCenter = !IsHoldingLeft && !IsHoldingRight;
    }

    private bool IsOverButton(Vector2 screenPos)
    {
        if (_hudDocument == null) return false;

        IPanel panel = _hudDocument.rootVisualElement.panel;
        if (panel == null) return false;

        Vector2 flipped = new Vector2(screenPos.x, Screen.height - screenPos.y);
        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, flipped);

        VisualElement picked = panel.Pick(panelPos);
        if (picked == null) return false;

        return picked is Button || picked.GetFirstAncestorOfType<Button>() != null;
    }
}