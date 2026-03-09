using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    //图标，名字以及种类
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI typeText;
    //用于引用itemSO
    private ItemSO itemSO;
    

    //加载物品栏信息的方法
    public void InitItem(ItemSO itemSO)
    {
        //种类的显示
        string type = "";
        switch (itemSO.itemType)
        {
            case ItemType.Weapon:
                type = "武器"; break;
            case ItemType.Consumable:
                type = "可消耗品"; break;
        }
        //加载图标，名称以及种类
        iconImage.sprite = itemSO.icon;
        nameText.text = itemSO.name;
        typeText.text = type;
        this.itemSO = itemSO;
    }

    //在点击时调用执行加载细节页面的方法
    public void OnClick()
    {
        InventoryUI.Instance.OnItemClick(itemSO,this);
    }
}
