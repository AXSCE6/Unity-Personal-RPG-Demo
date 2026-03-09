//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.AI;
//using UnityEngine.EventSystems;

//public class PlayerMove : MonoBehaviour
//{
//    private NavMeshAgent playerAgent;
//    void Start()
//    {
//        // 声明一个 NavMeshAgent 类型的私有变量 playerAgent，用于控制角色在导航网格上的自动寻路
//        playerAgent = GetComponent<NavMeshAgent>();
//    }

//    void Update()
//    {
//        // 检测是否按下鼠标左键（Input.GetMouseButtonDown(0) 表示鼠标左键被点击）
//        if (Input.GetMouseButtonDown(0) && EventSystem.current.IsPointerOverGameObject() == false)
//        {
//            // 从主摄像机发射一条从屏幕坐标转换到世界坐标的射线（Ray），起点为摄像机位置，方向为鼠标点击的屏幕坐标对应的世界方向
//            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

//            // 声明一个 RaycastHit 结构体，用于接收射线碰撞的信息
//            RaycastHit hit;
//            // 发射射线，并检测是否与场景中的碰撞体发生碰撞
//            // Physics.Raycast 返回 true 表示发生了碰撞，并将碰撞信息存储在 hit 中
//            bool isCollide = Physics.Raycast(ray, out hit);
//            if (isCollide)
//            {
//                //若点击标签为地面的物体
//                if (hit.collider.tag == "Ground")
//                {
//                    //在地面移动时缓冲距离为0
//                    playerAgent.stoppingDistance = 0;
//                    // 设置 NavMeshAgent 的目标点为目标位置（即玩家点击的位置）
//                    playerAgent.SetDestination(hit.point);
//                }
//                //若点击标签为可交互的物体
//                else if (hit.collider.tag == "Interactable")
//                {
//                    //执行Interactable中的OnClick方法
//                    hit.collider.GetComponent<InteractableObject>().OnClick(playerAgent);
//                }

//            }
//        }
//    }

//}
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("移动设置")]
    public float walkSpeed = 5f;        // 正常行走速度
    public float sprintSpeed = 10f;     // 疾跑速度
    public float gravity = -9.81f;      // 重力
    public float turnSmoothTime = 1.0f; //转向平滑时间
    public float energyRecoverRate = 5f;//每秒回复能量值

    public const string ANIM_PARM_ISWALKING = "isWalking"; // 动画参数名

    private CharacterController controller;
    private Vector3 velocity;
    private float turnSmoothVelocity;
    private Animator animator;
    private bool isSprinting = false; 

    void Start()
    {
        //获取组件
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        
    }

    void Update()
    {
        // 获取输入方向，水平方向输入a为-1.0f，输入d为1.0f
        float moveX = Input.GetAxis("Horizontal");
        //垂直方向输入w为1.0f，输入s为-1.0f
        float moveZ = Input.GetAxis("Vertical");
        //normailized归一化，获得单位向量
        Vector3 direction = new Vector3(moveX, 0, moveZ).normalized;

        // 如果有移动方向，就让角色向这个方向实现一个平滑的转向效果
        if (direction != Vector3.zero)
        {
            // 计算转向的方向 Look(Vector3 forwards,Vector3 upwards)
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            //计算当前角度与目标角度的角度差
            float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);
            //计算插值速度（角度差越大，转速越快）
            float t = turnSmoothTime / (angleDifference + 0.001f) * 10f;
            //平滑转向
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,t);

            // 设置为正在行走
            if (animator != null)
            {
                animator.SetBool(ANIM_PARM_ISWALKING, true);

            }
        }
        else
        {
            // 没有移动方向，设为静止
            if (animator != null)
            {
                animator.SetBool(ANIM_PARM_ISWALKING, false);
            }
        }

        // 判断是否正在疾跑
        isSprinting = Input.GetKey(KeyCode.LeftShift);

        float currentSpeed = walkSpeed;

        // 如果正在疾跑并且有能量
        if (isSprinting && PlayerProperty.Instance.energyValue > 0)
        {
            currentSpeed = sprintSpeed;

            // 扣除能量（每秒扣除一定量）
            PlayerProperty.Instance.energyValue -= Time.deltaTime * 40f; // 假设每秒扣除10点
            if (PlayerProperty.Instance.energyValue < 0)
                PlayerProperty.Instance.energyValue = 0;
        }
        else if(isSprinting && PlayerProperty.Instance.energyValue <= 0)
        {
            currentSpeed = walkSpeed;
            
        }
        else if (!isSprinting)
        {
            // 没有疾跑，能量慢慢恢复
            if (PlayerProperty.Instance.energyValue < PlayerProperty.Instance.maxEnergyValue)
            {
                PlayerProperty.Instance.energyValue += Time.deltaTime * energyRecoverRate;
                if (PlayerProperty.Instance.energyValue > PlayerProperty.Instance.maxEnergyValue)
                    PlayerProperty.Instance.energyValue = PlayerProperty.Instance.maxEnergyValue;
            }
        }


        // 应用移动
        controller.Move(direction * currentSpeed * Time.deltaTime);

        // 判断是否离地
        bool isGrounded = controller.isGrounded;
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else
        {
            velocity.y = -0.5f; // 让角色贴地
        }
        //应用重力移动
        controller.Move(velocity * Time.deltaTime);
    }
}
