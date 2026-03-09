using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDBManager : MonoBehaviour
{
    //使用单例提供全局唯一访问节点
    public static ItemDBManager Instance { get; private set; }
    //存储物品的so
    public ItemDBSO ItemDBSO;
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    //从列表中随机获取一个物体的方法
    public ItemSO GetRandomItem()
    {
        int randomIndex = Random.Range(0, ItemDBSO.itemList.Count);
        return ItemDBSO.itemList[randomIndex];
    }
    
}
