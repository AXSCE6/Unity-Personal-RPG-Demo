using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    //表示当前使用武器
    public Weapon weapon;
    void Start()
    {
        
    }

    
    void Update()
    {
        //若当前武器不为空且按下空格键则执行攻击方法
        if (weapon != null && Input.GetKeyDown(KeyCode.Space))
        {
            weapon.Attack();
        }
    }

    //装备武器方法
    public void LoadWeapon(Weapon weapon)
    {
        this.weapon = weapon;
    }
    public void LoadWeapon(ItemSO itemSO)
    {
        //若当前存在武器则销毁当前武器
        if(weapon != null)
        {
            Destroy(weapon.gameObject);
            weapon = null;
        }
        //获取武器的名称，并借此检索到武器生成位置
        string prefabName = itemSO.prefab.name;
        Transform weaponParent = transform.Find(prefabName + "Position");
        //在指定位置生成武器
        GameObject weaponGo = GameObject.Instantiate(itemSO.prefab);
        weaponGo.transform.parent = weaponParent;
        weaponGo.transform.localPosition = Vector3.zero;
        weaponGo.transform.localRotation = Quaternion.identity;

        this.weapon = weaponGo.GetComponent<Weapon>();
    }

    public void OnMouseUp()
    {
        weapon = null;
    }
}
