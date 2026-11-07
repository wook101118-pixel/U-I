using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PoolListSO", menuName = "SO/PoolListSO")]
public class PoolListSO : ScriptableObject
{
    public List<PoolItemSO> poolList;
}