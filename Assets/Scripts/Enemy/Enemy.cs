using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public const string ANIM_PARM_ISWALKING = "isWalking";
    public const string ANIM_PARM_ISATTACKING = "isAttacking";
    private Animator anim;

    //玩家引用
    private GameObject player;
    //检测距离
    public float attackRange = 15f;
    //攻击间隔时间
    public float attackRate = 1.5f;
    private float nextAttackTime = 0f;
    // 攻击伤害
    public int attackDamage = 20;


    //对敌人的状态进行枚举分类
    public enum EnemyState
    {
        NormalState,
        FightState,
        MovingState,
        RestingState,
        MovingToFightState,
        AttackState
    }
    
    //创建并初始化敌人的状态和子状态为正常状态及休息状态
    private EnemyState state = EnemyState.NormalState;
    private EnemyState childState = EnemyState.RestingState;

    //引用组件
    private NavMeshAgent enemyAgent;
    private BoxCollider box;
    //创建停留休息时间
    public float resttime = 2;
    //创建计时器
    private float resttimer;
    //创建血量
    public int HP = 100;

    // 判定范围标志
    private bool isPlayerInRange = false;

    void Start()
    {
        //获取组件
        enemyAgent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag(Tag.PLAYER);
        box = GetComponent<BoxCollider>();
    }

    
    void Update()
    {
        
        //获取玩家位置并计算距离
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        

        //普通状态又分为休息状态和移动状态
        if (state == EnemyState.NormalState)
        {
            box.isTrigger = false;
            if (distanceToPlayer <= attackRange)
            {
                state = EnemyState.FightState;
                childState = EnemyState.MovingToFightState;
            }
            //休息状态下计时器启动
            if (childState == EnemyState.RestingState)
            {
                resttimer += Time.deltaTime;
                //当计时器大于设定休息时间时子状态切换为移动状态
                if(resttimer > resttime )
                {
                    childState = EnemyState.MovingState;
                    anim.SetBool(ANIM_PARM_ISWALKING, true);
                    //在随机方向上找到一个目标位置，并将导航目标点设置为目标位置
                    Vector3 randomPosition = FindRandomPosition();
                    enemyAgent.SetDestination(randomPosition);
                    
                    
                }
            }
            //移动状态
            else if(childState == EnemyState.MovingState)
            {
                //若到达目标点，计时器清零，子状态切换为休息状态
                if(enemyAgent.remainingDistance <= 0)
                {
                    resttimer = 0;
                    childState = EnemyState.RestingState;
                    anim.SetBool(ANIM_PARM_ISWALKING, false);
                }
                enemyAgent.stoppingDistance = 0f;
            }
         
        }
        //战斗状态
        else if (state == EnemyState.FightState)
        {
            if (distanceToPlayer > attackRange)
            {
                state = EnemyState.NormalState;
                childState = EnemyState.RestingState;
                anim.SetBool(ANIM_PARM_ISWALKING, false);
                anim.SetTrigger(ANIM_PARM_ISATTACKING);
            }
            if (childState == EnemyState.MovingToFightState)
            {
                box.isTrigger = false;
                transform.LookAt(player.transform);
                anim.SetBool(ANIM_PARM_ISWALKING, true);
                enemyAgent.SetDestination(player.transform.position);
                enemyAgent.stoppingDistance = 2.0f;
                if (distanceToPlayer <= 2.0f)
                {
                    childState = EnemyState.AttackState;
                    anim.SetBool(ANIM_PARM_ISWALKING, false);
                }
                
            }
            else if (childState == EnemyState.AttackState)
            {
                box.isTrigger = true;
                if (Time.time >= nextAttackTime)
                {
                    if (distanceToPlayer > 2.0f)
                    {
                        childState = EnemyState.MovingToFightState;
                        anim.SetBool(ANIM_PARM_ISWALKING, true);
                        
                    }
                    else
                    {
                        AttackPlayer();
                        nextAttackTime = Time.time + attackRate;
                    }
                }
            }
        }
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    TakeDamage(30);
        //}
    }

    //查找一个随机位置的方法
    Vector3 FindRandomPosition()
    {
        //生成一个随机方向
        Vector3 randomdir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
        //将方向单位化后，乘上一个随机距离再加上物体自身坐标得到一个新位置
        return transform.position + randomdir.normalized * Random.Range(4, 10);
    }

    public void TakeDamage(int damage)
    {
        //血量减去伤害
        HP -= damage;
        //血量殆尽时
        if(HP <= 0)
        {
            //禁用碰撞体组件
            GetComponent<Collider>().enabled = false;
            //设置掉落次数
            int count = Random.Range(1, 5);
            for (int i = 0; i < count; i++)
            {
                SpawnPickableItem();
            }
            //销毁敌人
            Destroy(this.gameObject);
            PlayerProperty.Instance.score += 10;
        }
    }

    //递归得将目标物体及其子物体的标签改为目标标签
    public void SetAllChildrenTag(GameObject parent,string targetTag)
    {
        //遍历该物体下的每一个子物体
        foreach(Transform child in parent.transform)
        {
            child.tag = targetTag;
            SetAllChildrenTag(child.gameObject, targetTag);
        }
    }

    private void SpawnPickableItem()
    {

        //从ItemDBManager中获取一个物品数据
        ItemSO item = ItemDBManager.Instance.GetRandomItem();
        //实例化该物体
        GameObject go = GameObject.Instantiate(item.prefab, transform.position, Quaternion.identity);
        //将该物体的标签设置为INTERACTABLE
        go.tag = Tag.INTERACTABLE;
        //将物体的所有子物体也设置为INTERACTABLE
        SetAllChildrenTag(go, Tag.INTERACTABLE);
        //获取该物体上的Animator组件
        Animator anim = go.GetComponent<Animator>();
        //若存在组件则禁用
        if (anim != null)
        {
            anim.enabled = false;
        }
        //给物体添加PickUpObject组件
        PickUpObject po = go.AddComponent<PickUpObject>();
        //将物体的数据赋给item字段
        po.itemSO = item;
        //获取碰撞体组件
        Collider collider = go.GetComponent<Collider>();
        if(collider != null)
        {
            //启用碰撞体，将可触发禁用以方便碰撞检测
            collider.enabled = true;
            collider.isTrigger = false;
        }
        //获取刚体组件
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if(rb != null)
        {
            //禁用isKinematic，否则无法进行碰撞检测，并使用重力
            rb.isKinematic = false;
            rb.useGravity = true;
        }
        
    }


    // 攻击方法
    public void AttackPlayer()
    {
        // 开始播放攻击动画
        anim.SetTrigger(ANIM_PARM_ISATTACKING);

    }

    // 动画事件调用此方法（绑定到动画第8帧）
    public void OnAttackHit()
    {
        if (isPlayerInRange && PlayerProperty.Instance != null)
        {
            PlayerProperty.Instance.hpValue -= attackDamage;
            
        }
    }

    // 碰撞检测逻辑
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tag.PLAYER))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Tag.PLAYER))
        {
            isPlayerInRange = false;
        }
    }
}

