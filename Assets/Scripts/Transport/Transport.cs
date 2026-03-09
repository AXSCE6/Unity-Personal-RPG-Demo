using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTeleporter : MonoBehaviour
{
    // 当触发器与玩家碰撞时调用
    private void OnTriggerEnter(Collider other)
    {
        // 判断碰撞对象是否是玩家（标签为 "Player"）
        if (other.CompareTag(Tag.PLAYER))
        {
            
            SceneManager.LoadScene(2);
        }
    }
    

    
}