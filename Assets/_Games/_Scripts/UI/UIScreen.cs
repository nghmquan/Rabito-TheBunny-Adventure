using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIScreen : MonoBehaviour
{
    public virtual bool MatchesState(GameState _state) => false;

    public virtual void OnShow() { }

    public virtual void OnHide() { }

    protected void DisableNonButtonRaycastTargets()
    {
        foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
        {
            if (graphic.GetComponentInParent<Selectable>(true) == null)
            {
                graphic.raycastTarget = false;
            }
        }
    }

    protected void RunButtonAction(Action _action)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RunButtonAction(_action);
        }
        else
        {
            _action?.Invoke();
        }
    }

    // ========== Shared functionality for buttons across different UIs ==========

    [ContextMenu("Back")]
    public void Back()
    {
        if (UIManager.Instance != null)
        {
            RunButtonAction(() => UIManager.Instance.BackToPreviousScene());
        }
    }

    [ContextMenu("Home")]
    public void Home()
    {
        if (UIManager.Instance != null)
        {
            RunButtonAction(() => UIManager.Instance.GoToMainMenu());
        }
    }

    [ContextMenu("Level List")]
    public void OpenLevelList()
    {
        if (UIManager.Instance != null)
        {
            RunButtonAction(() => UIManager.Instance.GoToLevelList());
        }
    }

    [ContextMenu("Open Setting")]
    public virtual void OpenSetting()
    {
        if (UIManager.Instance == null)
        {
            return;
        }

        UISetting setting = UIManager.Instance.GetUI<UISetting>();
        if (setting != null)
        {
            setting.OpenSetting();
        }
    }
}
