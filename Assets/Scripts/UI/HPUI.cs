using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HPUI : MonoBehaviour
{
    public static HPUI Instance {  get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public Slider healthSlider;

    void Start()
    {
        // 初始化最大值和当前值
        int maxHP = PlayerProperty.Instance.GetPropertyValue(PropertyType.HPValue);
        healthSlider.maxValue = maxHP;
        healthSlider.value = maxHP;
    }

    public void UpdateHPUI()
    {
        int currentHP = PlayerProperty.Instance.GetPropertyValue(PropertyType.HPValue);
        
        // 设置 Slider 当前值
        healthSlider.value = currentHP;
    }

    private void Update()
    {
        UpdateHPUI();
    }
}
