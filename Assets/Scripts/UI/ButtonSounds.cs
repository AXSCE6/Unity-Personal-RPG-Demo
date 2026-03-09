using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSound : MonoBehaviour
{
    // 公共变量用于指定要播放的音频剪辑
    public AudioClip clickSound; 
    private AudioSource audioSource;

    void Start()
    {
        // 获取组件或添加 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // 当按钮被点击时调用此方法
    public void PlayClickSound()
    {
        audioSource.PlayOneShot(clickSound);
    }
}