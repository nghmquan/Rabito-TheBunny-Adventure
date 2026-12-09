using UnityEngine;
using UnityEngine.UI;

public class UILevelList : UIScreen
{
    [Header("Button of level")]
    [SerializeField] private Button[] levelButtons;

    public override bool MatchesState(GameState _state) => _state == GameState.LEVEL_LIST;

    public override void OnShow()
    {
        RefreshLevelButtons();
    }

    public void RefreshLevelButtons()
    {
        if (levelButtons == null || GameManager.Instance == null)
        {
            return;
        }

        for (int index = 0; index < levelButtons.Length; index++)
        {
            if (levelButtons[index] == null)
            {
                continue;
            }

            GameObject buttonObject = levelButtons[index].gameObject;
            buttonObject.SetActive(true);

            if (!buttonObject.TryGetComponent(out CanvasGroup _group))
            {
                _group = buttonObject.AddComponent<CanvasGroup>();
            }

            bool unlocked = GameManager.Instance.IsLevelUnlocked(index);
            _group.alpha = unlocked ? 1f : 0.5f;
            _group.blocksRaycasts = unlocked;
        }
    }

    public void SelectLevel(int _index)
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.LEVEL_LIST)
        {
            return;
        }

        RunButtonAction(() => GameManager.Instance.SelectLevel(_index));
    }

    [ContextMenu("Test Select First Level")]
    private void TestSelectFirstLevel()
    {
        SelectLevel(0);
    }
}
