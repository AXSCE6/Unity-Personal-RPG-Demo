using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Player : MonoBehaviour
{
    //引用及获取组件
    private PlayerAttack playrAttrack;
    private PlayerProperty playerProperty;
    private void Start()
    {
        playrAttrack = GetComponent<PlayerAttack>();
        playerProperty = GetComponent<PlayerProperty>();
    }
    public void UseItem(ItemSO itemSO)
    {
        //使用物品或武器的逻辑
        switch(itemSO.itemType)
        {
            case ItemType.Weapon:
                playrAttrack.LoadWeapon(itemSO);
                break;
            case ItemType.Consumable:
                playerProperty.UseDrug(itemSO);
                break;
            default: 
                break;
        }
    }
}
