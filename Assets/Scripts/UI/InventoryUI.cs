using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    //单例
    public static InventoryUI Instance { get; private set; }
    //背包部分，内容部分及item预制体
    public GameObject uiGameObject;
    public GameObject content;
    public GameObject itemPrefab;
    private bool isShow = false;
    public ItemDetailUI itemDetailUI;
    void Start()
    {
        //开始时隐藏背包
        Hide();
    }

    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        //通过键控制背包
        if(Input.GetKeyDown(KeyCode.B))
        {
            if(isShow)
            {
                Hide();
                isShow = false;
            }
            else
            {
                Show();
                isShow = true;
            }
        }
    }
    public void Show()
    {
        uiGameObject.SetActive(true);
    }

    public void Hide()
    {
        uiGameObject.SetActive(false);
    }

    //向背包添加道具的方法
    public void AddItem(ItemSO itemSO)
    {
        //实例化一个道具预制体
        GameObject itemGo = GameObject.Instantiate(itemPrefab);
        //将道具挂载在content下
        itemGo.transform.SetParent(content.transform);
        // 重点：重置本地坐标和缩放，防止被父级影响
        itemGo.transform.localPosition = Vector3.zero;
        itemGo.transform.localRotation = Quaternion.identity;
        itemGo.transform.localScale = Vector3.one;

        // 如果是 UI 元素（UGUI），还需要设置 Rect Transform 的 anchoredPosition
        RectTransform rectTransform = itemGo.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = Vector2.zero; // 可选
        }
        //获得itemUI组件
        ItemUI itemUI = itemGo.GetComponent<ItemUI>();      
        //调用组件中的InitItem方法来加载信息
        itemUI.InitItem(itemSO);
    }

    //执行加载细节页面的方法
    public void OnItemClick(ItemSO itemSO,ItemUI itemUI)
    {
        itemDetailUI.UpdateItemDetail(itemSO,itemUI);
    }

    //使用消耗品的方法，销毁Ui中的物体，从列表中移除相关信息，并执行UseItem方法
    public void OnItemUse(ItemSO itemSO,ItemUI itemUI)
    {
        Destroy(itemUI.gameObject);
        InventoryManager.Instance.RemoveItem(itemSO);
        GameObject.FindGameObjectWithTag(Tag.PLAYER).GetComponent<Player>().UseItem(itemSO);
    }
}
