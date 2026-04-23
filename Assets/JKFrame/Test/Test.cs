using System.Collections;
using System.Collections.Generic;
using JKFrame;
using UnityEngine;
using JKFramework;

public class Test : MonoBehaviour
{
    [SerializeField]
    private GameObject cubePrefab;
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PoolManager.Instance.GetGameObject<TestCube>(cubePrefab);
        }
    }
}
