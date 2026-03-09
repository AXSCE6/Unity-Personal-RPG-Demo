using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class GameEndManager : MonoBehaviour
{
    public GameObject victoryPanel;
    private void Update()
    {
        CheckVictoryCondition();
    }
    private void CheckVictoryCondition()
    {
        if (PlayerProperty.Instance.hpValue <= 0)
        {
            GameVictory();
        }
    }

    private void GameVictory()
    {
        // 暂停游戏
        Time.timeScale = 0f;
        // 显示胜利界面
        victoryPanel.gameObject.SetActive(true);
    }
}
