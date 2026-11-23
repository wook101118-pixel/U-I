using UnityEngine;

[CreateAssetMenu(fileName = "PoolItemSO", menuName = "PoolData/PoolItemSO", order = 1)]
public class PoolItemSO : ScriptableObject
{
    public string poolableItemName;
    public GameObject prefab;
    public int count;

    private void OnValidate()
    {
        if (prefab == null)
        {
            return;
        }

        var item = prefab.GetComponent<IPoolable>();

        if (item == null)
        {
            prefab = null;
        }
        else
        {
            poolableItemName = item.ItemName;   
        }
    }
}