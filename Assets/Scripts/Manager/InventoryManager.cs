using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    //使用单例提供全局访问节点
    public static InventoryManager Instance { get; private set; }
    public void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject); return;
        }
        Instance = this;
    }
    //背包的物品列表
    public List<ItemSO> itemList;
    public ItemSO defaultWeapon;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        AddItem(defaultWeapon);
    }
    //添加物品到背包
    public void AddItem(ItemSO item)
    {
        //添加物品到列表中
        itemList.Add(item);
        //执行InventoryUI中的AddItemf方法
        InventoryUI.Instance.AddItem(item);
    }

    //从列表中移除物体的方法
    public void RemoveItem(ItemSO itemSO)
    {
        itemList.Remove(itemSO);
    }
}
