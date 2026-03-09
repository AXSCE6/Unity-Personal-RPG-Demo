using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    //用于保存摄像机和玩家的偏移量；
    private Vector3 offset;
    //用于引用玩家的Transform组件
    private Transform playerTransform;
    //用于引用滚轮切换视野的速度
    public float zoomSpeed = 5;
    void Start()
    {
        //获取标签为Player的物体即玩家的transsform组件
        playerTransform = GameObject.FindGameObjectWithTag(Tag.PLAYER).transform;
        //偏移量为摄像机和玩家的差量
        offset = transform.position - playerTransform.position;
    }


    void Update()
    {
        //更新摄像机的位置为玩家位置加上偏移量
        transform.position = playerTransform.position + offset;
        //获取鼠标滚轮输入值
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        //根据滚轮调整摄像机的视场角
        Camera.main.fieldOfView -= scroll * zoomSpeed;
        //将摄像机的视场角限制在37到70
        Camera.main.fieldOfView = Mathf.Clamp(Camera.main.fieldOfView, 37, 70);
    }
}
