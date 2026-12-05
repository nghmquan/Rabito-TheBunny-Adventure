using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private string tagGameObject;
    [SerializeField] private int itemPoint;
    private bool isActive;

    public string TagGameObject
    {
        get { return tagGameObject; }
        set { tagGameObject = value; }
    }

    public int ItemPoint
    {
        get { return itemPoint; }
        set {  itemPoint = value; }
    }

    public bool IsActive
    {
        get { return isActive; }
        set {  isActive = value; }
    }
}
