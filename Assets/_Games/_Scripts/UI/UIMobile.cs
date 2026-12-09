using UnityEngine;
using UnityEngine.UI;

public class UIMobile : UIScreen
{
    [Header("Test on Editor")]
    [SerializeField] private bool forceShowInEditor = false;

    [Header("Mobile Buttons")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private Button jumpButton;

    private MobileState mobileState;
    private MobileControlButton leftControl;
    private MobileControlButton rightControl;
    private MobileControlButton jumpControl;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (mobileState == null)
        {
            mobileState = new MobileState(this, forceShowInEditor);
        }

        DisableNonButtonRaycastTargets();
        ResolveButtons();
        leftControl = BindButton(leftButton, _pressed =>
        {
            if (PlayerControl.Instance != null)
            {
                PlayerControl.Instance.SetMobileLeft(_pressed);
            }
        });

        rightControl = BindButton(rightButton, _pressed =>
        {
            if (PlayerControl.Instance != null)
            {
                PlayerControl.Instance.SetMobileRight(_pressed);
            }
        });

        jumpControl = BindButton(jumpButton, _pressed =>
        {
            if (PlayerControl.Instance != null)
            {
                PlayerControl.Instance.SetMobileJump(_pressed);
            }
        });
    }

    private void ResolveButtons()
    {
        if (leftButton != null && rightButton != null && jumpButton != null)
        {
            return;
        }

        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (leftButton == null && button.gameObject.name == "Button Left")
            {
                leftButton = button;
            }
            else if (rightButton == null && button.gameObject.name == "Button Right")
            {
                rightButton = button;
            }
            else if (jumpButton == null && button.gameObject.name == "Button Jump")
            {
                jumpButton = button;
            }
        }
    }

    private static MobileControlButton BindButton(Button _button, System.Action<bool> _handler)
    {
        if (_button == null)
        {
            return null;
        }

        if (!_button.TryGetComponent(out MobileControlButton _control))
        {
            _control = _button.gameObject.AddComponent<MobileControlButton>();
        }

        _control.Bind(_handler);
        return _control;
    }

    public override bool MatchesState(GameState _state)
    {
        EnsureInitialized();
        return GameManager.Instance != null
            && GameManager.Instance.IsGameplayState(_state)
            && mobileState.DetectMobileDevice();
    }

    public override void OnShow()
    {
        EnsureInitialized();
        mobileState.OnEnterState();
    }

    public override void OnHide()
    {
        if (mobileState != null)
        {
            mobileState.OnExitState();
        }
    }

    public void ResetMobileInputs()
    {
        if (leftControl != null) leftControl.Release();
        if (rightControl != null) rightControl.Release();
        if (jumpControl != null) jumpControl.Release();

        if (PlayerControl.Instance != null)
        {
            PlayerControl.Instance.ResetMobileInput();
        }
    }
}
