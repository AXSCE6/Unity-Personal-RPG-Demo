using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public Slider volumeSlider; // 公共变量用于引用滑块组件

    void Start()
    {
      
         // 初始化滑块值为当前 AudioListener 音量
         volumeSlider.value = AudioListener.volume;
         // 添加滑块值改变时的监听器
         volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        
    }

    private void OnVolumeChanged(float newVolume)
    {
        // 更新 AudioListener 的音量
        AudioListener.volume = newVolume;
    }
}