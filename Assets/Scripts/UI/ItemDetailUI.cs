using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailUI : MonoBehaviour
{
    //图标，名称，种类以及描述
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI typeText;
    public TextMeshProUGUI descriptionText;
    private ItemSO itemSO;
    private ItemUI itemUI;

    private void Start()
    {
        this.gameObject.SetActive(false);
    }
    //加载细节页面的方法
    public void UpdateItemDetail(ItemSO itemSO,ItemUI itemUI)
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
        //加载
        iconImage.sprite = itemSO.icon;
        nameText.text = itemSO.name;
        typeText.text = type;
        descriptionText.text = itemSO.description;
        this.itemSO = itemSO;
        this.itemUI = itemUI;
        this.gameObject.SetActive (true);
    }

    public void OnButtonClick()
    {
        InventoryUI.Instance.OnItemUse(itemSO,itemUI);
        this.gameObject.SetActive (false);
    }
}
