using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneSpawner : MonoBehaviour
{
    public List<GameObject> planes;
    void Start()
    {
        GameObject RNDPlane = planes[Random.Range(0,planes.Count)];
        Instantiate(RNDPlane);
    }
}
