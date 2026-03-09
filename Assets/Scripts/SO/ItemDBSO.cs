using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class ItemDBSO : ScriptableObject
{
    //创建用于存储物品的列表so
    public  List<ItemSO> itemList;
}
