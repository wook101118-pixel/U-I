using System.Collections.Generic;
using UnityEngine;
using sung_wook.Utils;

public class PoolManager : MonoSingleton<PoolManager>
{
    [SerializeField]
    private PoolListSO poolListSO;
    
    public Dictionary<string, Pool> poolDictionary = new Dictionary<string, Pool>();

    protected override bool Persistent => false;

    protected override void Awake()
    {
        base.Awake();
        
        foreach (var poolItem in poolListSO.poolList)
        {
            CreatePool(poolItem.prefab, poolItem.count);
        }
    }

    private void CreatePool(GameObject prefab, int count)
    {
        var poolable = prefab.GetComponent<IPoolable>();
        if (poolable == null) return;
        var pool = new Pool(poolable, transform, count);
        poolDictionary.Add(poolable.ItemName, pool);
    }

    public void Push(IPoolable poolable)
    {
        if (poolDictionary.ContainsKey(poolable.ItemName))
        {
            poolDictionary[poolable.ItemName].Push(poolable);
        }
    }

    public IPoolable Pop(string itemName)
    {
        if (poolDictionary.ContainsKey(itemName))
        {
            IPoolable item = poolDictionary[itemName].Pop();
            item.ResetItem();
            return item;
        }
        else
        {
            return null;
        }
    }
}