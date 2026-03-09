using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //生成的预制体
    public GameObject enemyPrefab;
    //生成时间和计时器
    public float spawnTime;
    private float timer;
    void Start()
    {
        SpawnEnemy();
    }

    
    void Update()
    {
        //计时器，每隔一定时间执行生成方法
        timer += Time.deltaTime;
        if(timer > spawnTime)
        {
            timer = 0;
            SpawnEnemy();
        }
    }

    //生成敌人的方法
    private void SpawnEnemy()
    {
        GameObject.Instantiate(enemyPrefab,transform.position,Quaternion.identity);
    }
}
