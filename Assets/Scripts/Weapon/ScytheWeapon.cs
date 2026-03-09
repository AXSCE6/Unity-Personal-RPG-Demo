using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//继承Weapon类
public class ScytheWeapon : Weapon
{
    //定义一个常量字符串，表示Animator控制器中的参数名称
    public const string ANIM_PARM_ISATTACK = "isAttack";
    //引用Animator组件
    private Animator anim;

    private void Start()
    {
        //获取组件
        anim = GetComponentInParent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }


    //重写Attack方法，改变动画参数播放动画
    public override void Attack()
    {
        anim.SetTrigger(ANIM_PARM_ISATTACK);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == Tag.ENEMY)
        {
            other.GetComponent<Enemy>().TakeDamage(attackValue);
        }
    }
}
