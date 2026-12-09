using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    private const string ButtonSFXName = "Button";
    private const string PressedStateName = "Pressed";
    private const float DefaultButtonPressDelay = 0.15f;

    [SerializeField] private GameObject backgroundUI;

    private readonly Dictionary<Type, UIScreen> screens = new Dictionary<Type, UIScreen>();
    private bool isProcessingButton;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        CacheScreens();
        RegisterAnimatedButtonSFX();
    }

    private void RegisterAnimatedButtonSFX()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponentInParent<UIMobile>(true) != null)
            {
                continue;
            }

            if (button.transition == Selectable.Transition.Animation)
            {
                button.onClick.AddListener(PlayButtonSFX);
            }
        }
    }

    public void PlayButtonSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(ButtonSFXName);
        }
    }

    public void RunButtonAction(Action _action)
    {
        if (_action == null || isProcessingButton)
        {
            return;
        }

        Animator buttonAnimator = GetSelectedAnimatedButtonAnimator();
        if (buttonAnimator == null)
        {
            _action.Invoke();
            return;
        }

        StartCoroutine(PlayPressedAndInvoke(_action, buttonAnimator));
    }

    private IEnumerator PlayPressedAndInvoke(Action _action, Animator _animator)
    {
        isProcessingButton = true;

        float waitDuration = TriggerPressedAnimation(_animator);
        if (waitDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(waitDuration);
        }

        ResetButtonToNormal(_animator);

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == _animator.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        isProcessingButton = false;
        _action?.Invoke();
    }

    private static Animator GetSelectedAnimatedButtonAnimator()
    {
        if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
        {
            return null;
        }

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (!selected.TryGetComponent(out Button _button) || _button.transition != Selectable.Transition.Animation)
        {
            return null;
        }

        return selected.GetComponent<Animator>();
    }

    private static float TriggerPressedAnimation(Animator _animator)
    {
        if (_animator == null || !_animator.isActiveAndEnabled)
        {
            return 0f;
        }

        _animator.ResetTrigger("Normal");
        _animator.ResetTrigger("Highlighted");
        _animator.ResetTrigger("Selected");

        float clipDuration = GetClipDuration(_animator, PressedStateName);
        AnimatorStateInfo currentState = _animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo nextState = _animator.GetNextAnimatorStateInfo(0);

        if (currentState.IsName(PressedStateName))
        {
            float remaining = clipDuration * (1f - Mathf.Clamp01(currentState.normalizedTime));
            return Mathf.Max(0f, remaining);
        }

        if (nextState.IsName(PressedStateName))
        {
            return clipDuration;
        }

        int pressedHash = Animator.StringToHash(PressedStateName);
        if (_animator.HasState(0, pressedHash))
        {
            _animator.Play(pressedHash, 0, 0f);
            _animator.Update(0f);
        }
        else
        {
            _animator.SetTrigger(pressedHash);
        }

        return clipDuration;
    }

    private static void ResetButtonToNormal(Animator _animator)
    {
        if (_animator == null || !_animator.isActiveAndEnabled)
        {
            return;
        }

        _animator.ResetTrigger(PressedStateName);
        _animator.ResetTrigger("Highlighted");
        _animator.ResetTrigger("Selected");

        int normalHash = Animator.StringToHash("Normal");
        if (_animator.HasState(0, normalHash))
        {
            _animator.Play(normalHash, 0, 0f);
            _animator.Update(0f);
        }
        else
        {
            _animator.SetTrigger(normalHash);
        }
    }

    private static float GetClipDuration(Animator _animator, string _clipName)
    {
        if (_animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in _animator.runtimeAnimatorController.animationClips)
            {
                if (clip != null && string.Equals(clip.name, _clipName, StringComparison.OrdinalIgnoreCase))
                {
                    return clip.length;
                }
            }
        }

        return DefaultButtonPressDelay;
    }

    private void CacheScreens()
    {
        if (screens.Count > 0)
        {
            return;
        }

        foreach (UIScreen screen in GetComponentsInChildren<UIScreen>(true))
        {
            screens[screen.GetType()] = screen;
        }
    }

    public T GetUI<T>() where T : UIScreen
    {
        CacheScreens();
        return screens.TryGetValue(typeof(T), out UIScreen _screen) ? _screen as T : null;
    }

    public void SetScreensInteractable(bool _interactable, UIScreen _except = null)
    {
        CacheScreens();

        foreach (UIScreen screen in screens.Values)
        {
            if (screen == null || screen == _except)
            {
                continue;
            }

            if (!screen.TryGetComponent(out CanvasGroup _group))
            {
                _group = screen.gameObject.AddComponent<CanvasGroup>();
            }

            _group.blocksRaycasts = _interactable;
            _group.interactable = _interactable;
        }
    }

    public void ShowStateUI(GameState _state)
    {
        isProcessingButton = false;
        CacheScreens();

        foreach (UIScreen screen in screens.Values)
        {
            bool active = screen.MatchesState(_state);
            screen.gameObject.SetActive(active);

            if (active)
            {
                screen.OnShow();
            }
            else
            {
                screen.OnHide();
            }
        }

        bool isGameplay = GameManager.Instance != null && GameManager.Instance.IsGameplayState(_state);
        SetActivate(backgroundUI, !isGameplay);
    }

    [ContextMenu("Back")]
    public void BackToPreviousScene()
    {
        Navigate(() => GameManager.Instance.GoToPreviousState());
    }

    [ContextMenu("Home")]
    public void GoToMainMenu()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.MAIN_MENU)
        {
            return;
        }

        Navigate(() => GameManager.Instance.GoToMainMenu());
    }

    [ContextMenu("Level List")]
    public void GoToLevelList()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.LEVEL_LIST)
        {
            return;
        }

        Navigate(() => GameManager.Instance.GoToLevelList());
    }

    private void Navigate(Action _action)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        UISetting setting = GetUI<UISetting>();
        if (setting != null)
        {
            setting.CloseAllPanels();
        }

        _action?.Invoke();
    }

    public static void SetActivate(GameObject _gameObject, bool _active)
    {
        if (_gameObject != null)
        {
            _gameObject.SetActive(_active);
        }
    }
}