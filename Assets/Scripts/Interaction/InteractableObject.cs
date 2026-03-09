using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class InteractableObject : MonoBehaviour
{
    //保存玩家的naveMeshagent组件
    private NavMeshAgent playerAgent;
    //标记物体互动状态
    private bool isInteracted = false;

    public void OnClick(NavMeshAgent playerAgent)
    {
        //方便调用
        this.playerAgent = playerAgent;
        //距离物体缓冲距离
        playerAgent.stoppingDistance = 2;
        //移动至物体
        playerAgent.SetDestination(transform.position);
        //切换交互状态
        isInteracted = false;
    }

    private void Update()
    {
        //若物体不为空且不处于移动状态，并且尚未互动
        if (playerAgent != null && playerAgent.pathPending == false && !isInteracted)
        {
            //当两者距离小于等于停止距离进行互动
            if (playerAgent.remainingDistance <= 2)
            {
                //调用互动方法并切换互动状态
                Interact();
                isInteracted = true;
            }
        }
 

    }

    protected virtual void Interact()
    {
        print("Interacting with Interaction Object");
    }
}
