using UnityEngine;

public class StartPoint : Item
{
    public static StartPoint Current { get; private set; }

    private void OnEnable()
    {
        Current = this;
    }

    private void OnDisable()
    {
        if (Current == this)
        {
            Current = null;
        }
    }
}
