using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPick : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        //接触到标签为INTERACTABLE物品时执行
        if (collision.gameObject.tag == Tag.INTERACTABLE)
        {
            //获得PIckUpObject组件
            PickUpObject po = collision.gameObject.GetComponent<PickUpObject>();
            if (po != null)
            {
                //将物品存入管理列表并销毁
                InventoryManager.Instance.AddItem(po.itemSO);
                Destroy(po.gameObject);
            }
        }
    }
}
