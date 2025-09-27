using System.Linq.Expressions;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Item _currentItem;

    public Item CurrentItem => _currentItem;
    public bool isOccupied { get; protected set; }
    public void SetItem(Item newItem)
    {
        _currentItem = newItem;
        _currentItem._isTaken = true;
        isOccupied = true;
        Debug.Log($"Вы взяли {newItem.Name}");
    }

    public void ClearItem()
    {
        isOccupied = false;
        Destroy(_currentItem.gameObject);
    }
}
