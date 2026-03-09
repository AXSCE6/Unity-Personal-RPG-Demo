using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JavelinWeapon : Weapon
{

    //用于存储标枪预制体
    public GameObject bulletPrefab;
    //用于控制标枪速度
    public float bulletSpeed;
    //用于引用标枪实例
    private GameObject bulletGo;
    


    private void Start()
    {
        //开始时执行标枪生成
        SpawnBullet();
        
    }
    public override void Attack()
    {
        //若当前有标枪存在
        if(bulletGo != null)
        {
            //将标枪的父物体设置为空
            bulletGo.transform.parent = null;
            //给标枪添加向前（物体朝向）的速度
            bulletGo.GetComponent<Rigidbody>().velocity = transform.up * bulletSpeed;
            //启用标枪碰撞体
            bulletGo.GetComponent<Collider>().enabled = true;
            Destroy(bulletGo,10);
            //将标枪引用设为空，表示标枪已发射
            bulletGo = null;
            //延迟0.5秒后重新生成标枪
            Invoke("SpawnBullet", 0.5f);
        }
        else
        {
            //若无可用标枪则返回
            return;
        }
        
    }

    //标枪生成方法
    private void SpawnBullet()
    {
        //实例化bulletPrefab预制体，位置与旋转跟当前物体一致
        bulletGo = GameObject.Instantiate(bulletPrefab, transform.position, transform.rotation);
        //将标枪的父物体设置为当前物体
        bulletGo.transform.parent = transform;
        //禁用标枪碰撞体
        bulletGo.GetComponent<Collider>().enabled = false;
        //若生成时预制体的标签为Interactable，则移除物体身上的关于销毁的代码组件
        if (tag == Tag.INTERACTABLE)
        {
            //var javelinScript = bulletGo.GetComponentInChildren<JavelinBullet>();
            //if (javelinScript != null)
            //{
            //    Destroy(javelinScript);
            //}
            //销毁武器的标枪组件
            Destroy(bulletGo.GetComponent<JavelinBullet>());
            bulletGo.tag = Tag.INTERACTABLE;
            //为武器添加PickIpObject组件，用于拾取逻辑
            PickUpObject po = bulletGo.AddComponent<PickUpObject>();
            //将物品数据传入
            po.itemSO = GetComponent<PickUpObject>().itemSO;
            //获取RigidBody组件
            Rigidbody rgd = bulletGo.GetComponent<Rigidbody>();
            //解除RigidBody的位置限制
            rgd.constraints = ~RigidbodyConstraints.FreezeAll;
            rgd.useGravity = true;
            //作为可拾取物体，碰撞体启用
            bulletGo.GetComponent<Collider>().enabled = true;
            //解除标枪父物体
            bulletGo.transform.parent = null;
            Destroy(this.gameObject);
        }
        
    } 
}
