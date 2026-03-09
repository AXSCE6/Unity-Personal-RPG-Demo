using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpObject : InteractableObject
{
    public ItemSO itemSO;
    //ÖØÔØ·½·¨
    protected override void Interact()
    {
        Destroy(this.gameObject);
        InventoryManager.Instance.AddItem(itemSO);
    }
}
