using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance {  get; private set; }
    //设置文本和按钮接口
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI contentText;
    public Button continueButton;
    //创建文本储存列表
    private List<string> contextList;
    //文本索引
    private int contentIndex = 0;
    //对话框
    public GameObject uiGameObject;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);return;
        }
        Instance = this;
    }

    public void Start()
    {
        
        //给按钮添加事件监听器，当点击时执行OnContinueButtonClick
        continueButton.onClick.AddListener(this.OnContinueButtonClick);
        Hide();
    }
    public void Show()
    {
        uiGameObject.SetActive(true);
    }

    public void Hide()
    {
        uiGameObject.SetActive(false);
    }

    public void Show(string name, string[] content)
    {
        //创建角色单独的新对话列表
        contextList = new List<string>();
        // 设置名字文本为传入的角色名
        nameText.text = name;
        //将传入的对话内容数组添加到 contextList 列表中
        contextList.AddRange(content);
        //将索引归零
        contentIndex = 0;
        //重载对话内容
        contentText.text = content[0];
        //激活对话框
        uiGameObject.SetActive(true);
    }

    public void OnContinueButtonClick()
    {
        //文本索引递增
        contentIndex++;
        //当索引超过上限时，隐藏对话框并返回
        if (contentIndex >= contextList.Count)
        {
            Hide();
            return;
        }
        //若未超出索引，更新文本内容
        contentText.text = contextList[contentIndex];
        
    }
}
