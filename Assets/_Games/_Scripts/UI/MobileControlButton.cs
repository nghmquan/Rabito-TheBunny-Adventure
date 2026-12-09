using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Button button;
    private Action<bool> onPressedChanged;
    private bool isPressed;

    public void Bind(Action<bool> _onPressedChanged)
    {
        button = GetComponent<Button>();
        onPressedChanged = _onPressedChanged;
    }

    public void OnPointerDown(PointerEventData _eventData)
    {
        if (button != null && !button.interactable)
        {
            return;
        }

        if (isPressed)
        {
            return;
        }

        isPressed = true;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.PlayButtonSFX();
        }

        onPressedChanged?.Invoke(true);
    }

    public void OnPointerUp(PointerEventData _eventData)
    {
        Release();
    }

    private void OnDisable()
    {
        Release();
    }

    public void Release()
    {
        if (!isPressed)
        {
            return;
        }

        isPressed = false;
        onPressedChanged?.Invoke(false);
    }
}
