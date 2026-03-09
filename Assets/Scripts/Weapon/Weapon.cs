using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    //设置攻击力数值
    public int attackValue = 50;

    
    //virtual表示该方法可被重写
    public virtual void Attack()
    {

    }
}
