using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCObject : InteractableObject
{
    //设置名字和对话接口
    public string npcName;
    public string[] contentList;
    private bool hasInteracted = false; // 是否已触发过交互
    private GameObject player;          // 缓存玩家对象引用

    void Start()
    {
        // 初始查找玩家
        player = GameObject.FindGameObjectWithTag(Tag.PLAYER);
    }

    void Update()
    {
        if (player == null)
        {
            // 如果玩家被销毁或未找到，尝试重新查找（可选）
            player = GameObject.FindGameObjectWithTag(Tag.PLAYER);
            if (player == null) return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if (distanceToPlayer < 2f)
        {
            if (!hasInteracted)
            {
                // 第一次进入范围，执行交互
                Interact();
                hasInteracted = true; // 标记为已交互
            }
        }
        else
        {
            // 玩家离开范围，重置状态
            hasInteracted = false;
        }
    }

    //重载方法
    protected override void Interact()
    {
        DialogueUI.Instance.Show(npcName, contentList);
    }
}
