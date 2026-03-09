using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JavelinBullet : MonoBehaviour
{
    //攻击力
    public int atackValue = 30;
    //引用该物体上的rigidbody组件，用于控制物理行为
    private Rigidbody rgd;
    //引用该物体上的collider组件，用于控制碰撞行为
    private Collider col;

    private void Start()
    {
        //获取组件并赋值
        rgd = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    //当物体与其他物体碰撞时调用
    private void OnCollisionEnter(Collision collision)
    {
        //若碰撞物体为Player则直接返回
        if(collision.collider.tag == Tag.PLAYER)
        {
            return;
        }
        
        //标枪不再受重力和碰撞效果影响
        rgd.isKinematic = true;
        //禁用碰撞器，防止物体再与其他物体碰撞
        col.enabled = false;
        //在生成标枪后，将标枪挂载为敌人的子物体
        transform.parent = collision.gameObject.transform;
        //一秒后销毁
        Destroy(this.gameObject,1f);
        

        //若碰撞物体为敌人
        if(collision.collider.tag == Tag.ENEMY)
        {
            //调用敌人的扣血
            collision.gameObject.GetComponent<Enemy>().TakeDamage(atackValue);
        }
    }
}
