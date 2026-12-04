using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class InputBroadcaster : MonoBehaviour
{
    [Tooltip("Width of the left/right edge zones, as a fraction of the screen (0.25 = a quarter each)")]
    [Range(0f, 0.5f)]
    [SerializeField] private float _sideZoneWidth = 0.25f;

    public bool IsTapPressed { get; private set; }        // finger is down
    public bool TapStartedThisFrame { get; private set; } // finger just touched down
    public bool IsHoldingLeft { get; private set; }
    public bool IsHoldingRight { get; private set; }
    public bool IsHoldingCenter { get; private set; }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        bool pressed = pointer != null && pointer.press.isPressed;

        TapStartedThisFrame = pressed && !IsTapPressed;
        IsTapPressed = pressed;

        IsHoldingLeft = IsHoldingRight = IsHoldingCenter = false;
        if (!pressed) return;

        float x = pointer.position.ReadValue().x / Screen.width;
        if (x < _sideZoneWidth) IsHoldingLeft = true;
        else if (x > 1f - _sideZoneWidth) IsHoldingRight = true;
        else IsHoldingCenter = true;
    }
}