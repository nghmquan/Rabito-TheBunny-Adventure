using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance { get; private set;  }

    [SerializeField] private bool dontDestroyGameObject = false;
    public bool DontDestroyGameObject => dontDestroyGameObject;


    protected virtual void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = (T)this;

        if (dontDestroyGameObject)
        {
            DontDestroyOnLoad(transform.root.gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }
}
