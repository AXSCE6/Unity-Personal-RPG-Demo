using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProperty : MonoBehaviour
{
    public static PlayerProperty Instance { get; private set; }

    public int score = 0;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    //生命值，能量值
    public int hpValue = 100;
    public float energyValue = 100f;
    public float maxEnergyValue = 100f;
    //使用字典来存储不同类型的属性列表,每个属性类型对应一个列表
    public Dictionary<PropertyType, List<Property>> propertyDict;

    void Start()
    {
        //创建一个新的字典实例
        propertyDict = new Dictionary<PropertyType, List<Property>>();
        //添加两个对应属性的空列表
        propertyDict.Add(PropertyType.SpeedValue, new List<Property>());
        propertyDict.Add(PropertyType.AttackValue, new List<Property>());
        //给角色添加初始值
        AddProperty(PropertyType.SpeedValue, 5);
        AddProperty(PropertyType.AttackValue, 20);
        
    }

    

    //使用一个消耗品
    public void UseDrug(ItemSO itemSO)
    {
        //遍历该物品的所有属性并将其添加到玩家身上
        foreach(Property p in itemSO.propertyList)
        {
            AddProperty(p.propertyType,p.value);
        }
    }

    //添加属性值方法
    public void AddProperty(PropertyType pt, int value)
    {
        // 判断是否为基础属性（HP、Energy），直接修改变量即可
        switch (pt)
        {
            case PropertyType.HPValue:
                hpValue += value;
                hpValue = Mathf.Clamp(hpValue, 0, 100);
                return; // 结束方法执行
            case PropertyType.EnergyValue:
                energyValue += value;
                energyValue = Mathf.Clamp(energyValue, 0, 100);
                return;
        }

        // 如果是其他属性（Speed、Attack等），则操作字典
        List<Property> list;

        // 尝试从字典中取出对应属性类型的列表
        if (!propertyDict.TryGetValue(pt, out list))
        {
            // 如果没有找到，就新建一个列表并加入字典
            list = new List<Property>();
            propertyDict[pt] = list;
        }

        // 添加新的属性项到列表中
        list.Add(new Property(pt, value));
    }

    //移除属性值方法
    public void RemoveProperty(PropertyType pt, int value)
    {
        // 判断是否为基础属性，直接减去即可
        switch (pt)
        {
            case PropertyType.HPValue:
                hpValue -= value;
                return;
            case PropertyType.EnergyValue:
                energyValue -= value;
                return;
        }

        // 如果是其他属性类型，操作字典
        List<Property> list;

        // 尝试从字典中取出对应属性类型的列表
        if (propertyDict.TryGetValue(pt, out list))
        {
            // 查找第一个值等于 value 的属性项
            Property prop = list.Find(x => x.value == value);

            // 如果找到了，就从列表中移除它
            if (prop != null)
            {
                list.Remove(prop);
            }
        }
    }

    public int GetPropertyValue(PropertyType pt)
    {
        switch(pt)
        {
            case PropertyType.HPValue:
                return hpValue;
            case PropertyType.EnergyValue:
                return (int)energyValue;
        }
        List<Property> list;
        if(propertyDict.TryGetValue(pt, out list))
        {
            int total = 0;
            foreach(Property prop in list)
            {
                total += prop.value;
            }
            return total;
        }
        return 0;
    }

    
}
