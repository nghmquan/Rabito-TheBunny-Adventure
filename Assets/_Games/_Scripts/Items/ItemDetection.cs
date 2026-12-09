using UnityEngine;

public class ItemDetection : MonoBehaviour
{
    private const string DefaultCollectParameter = "isCollect";

    [SerializeField] protected bool isCollected;

    private Item collectTarget;

    private void OnTriggerEnter2D(Collider2D _hit)
    {
        Player player = _hit.GetComponentInParent<Player>();

        if (player != null)
        {
            OnPlayerEnter(player);
        }
    }

    protected virtual void OnPlayerEnter(Player player) { }

    protected void PlayItemSFX(Item _item)
    {
        if (_item != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFXByItemTag(_item.TagGameObject);
        }
    }

    protected void StartCollect(Item _item, string _parameterName = DefaultCollectParameter)
    {
        isCollected = true;
        collectTarget = _item;

        if (TryGetComponent(out Animator _animator) && HasBoolParameter(_animator, _parameterName))
        {
            _animator.SetBool(_parameterName, true);
            return;
        }

        DeactivateCollectedItem();
    }

    protected static void SetAnimatorBool(Animator _animator, string _parameterName, bool _value)
    {
        if (HasBoolParameter(_animator, _parameterName))
        {
            _animator.SetBool(_parameterName, _value);
        }
    }

    public virtual void OnAnimationExit(string _nameAnimation)
    {
        if (!isCollected)
        {
            return;
        }

        if (TryGetComponent(out Animator _animator))
        {
            SetAnimatorBool(_animator, _nameAnimation, false);
        }

        DeactivateCollectedItem();
    }

    private void DeactivateCollectedItem()
    {
        if (collectTarget != null)
        {
            collectTarget.gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    protected static bool HasBoolParameter(Animator _animator, string _parameterName)
    {
        if (_animator == null || _animator.runtimeAnimatorController == null || string.IsNullOrEmpty(_parameterName))
        {
            return false;
        }

        foreach (AnimatorControllerParameter param in _animator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Bool && param.name == _parameterName)
            {
                return true;
            }
        }

        return false;
    }
}
