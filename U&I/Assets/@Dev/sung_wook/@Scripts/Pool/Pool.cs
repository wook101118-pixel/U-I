using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    private Stack<IPoolable>  poolStack;
    private Transform         parent;
    private IPoolable         poolable;
    private GameObject        prefab;

    public Pool(IPoolable poolable, Transform parent, int count)
    {
        poolStack      = new Stack<IPoolable>();
        this.poolable  = poolable;
        this.parent    = parent;
        prefab         = poolable.GetGameObject();
        
        for (int i = 0; i < count; ++i)
        {
            var go = GameObject.Instantiate(prefab, parent);
            go.SetActive(false);
            go.name = poolable.ItemName;
            
            poolStack.Push(go.GetComponent<IPoolable>());
        }
    }

    public IPoolable Pop()
    {
        IPoolable ipoolable = null;
        
        if (poolStack.Count > 0)
        {
            ipoolable = poolStack.Pop();
            ipoolable.GetGameObject().SetActive(true);
        }
        else
        {
            var go = GameObject.Instantiate(prefab, parent);
            go.name = poolable.ItemName;
            ipoolable = go.GetComponent<IPoolable>();
        }
        
        return ipoolable;
    }

    public void Push(IPoolable poolable)
    {
        poolable.GetGameObject().SetActive(false);
        poolStack.Push(poolable);
    }
}