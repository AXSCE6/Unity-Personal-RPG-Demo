using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    public static EnergyUI Instance {  get; private set; }
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }
    public Slider energySlider;
    private void Start()
    {
        int maxEnergy = PlayerProperty.Instance.GetPropertyValue(PropertyType.EnergyValue);
        energySlider.maxValue = maxEnergy;
        energySlider.value = maxEnergy;
    }

    public void UpdateEnergyUI()
    {
        int currentEnergy = PlayerProperty.Instance.GetPropertyValue(PropertyType.EnergyValue);
        energySlider.value = currentEnergy;
    }

    private void Update()
    {
        UpdateEnergyUI();
    }
}
