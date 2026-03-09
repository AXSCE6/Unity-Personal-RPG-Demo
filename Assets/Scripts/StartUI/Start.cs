using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Start : MonoBehaviour
{
    public void OnLoginGame()
    {
        //加载场景1
        SceneManager.LoadScene(1);
    }

    public void OnQuitGame()
    {
        //退出程序
        Application.Quit();
    }
}
