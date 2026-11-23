using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PoolListSO", menuName = "PoolData/PoolListSO", order = 0)]
public class PoolListSO : ScriptableObject
{
    public List<PoolItemSO> poolList;
}