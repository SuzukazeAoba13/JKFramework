using System;
using System.Collections;
using System.Collections.Generic;
using JKFrame;
using UnityEngine;

public class TestCube : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log("生成");
        Invoke("Death",3);
    }

    private void Death()
    {
        PoolManager.Instance.PushGameObject(gameObject);
        Debug.Log("销毁");
    }
}
