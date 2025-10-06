using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawnerscript : MonoBehaviour
{
    public List<GameObject> preFabs;
    public float coolDown = 2;
    private float LastSpawnTime;
    void Start()
    {
        
    }

    void Update()
    {
        if (Time.time - LastSpawnTime > coolDown)
        {   
            LastSpawnTime = Time.time;
            GameObject randPrefab = preFabs[Random.Range(0, preFabs.Count)];
            Instantiate(randPrefab);
        }
    }
}
