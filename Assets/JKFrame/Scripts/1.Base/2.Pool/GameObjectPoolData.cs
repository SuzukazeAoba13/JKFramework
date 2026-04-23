using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace JKFrame
{
    public class GameObjectPoolData
    {
        // 对象池中父节点
        public GameObject FatherObj;
        // 对象容器
        public Queue<GameObject> PoolQueue;

        public GameObjectPoolData(GameObject obj,GameObject poolRootObj)
        {
            // 创建父节点 并设置到对象池根节点下方
            FatherObj = new GameObject(obj.name);
            FatherObj.transform.SetParent(poolRootObj.transform);
            PoolQueue = new Queue<GameObject>();
            // 把首次创建时需要放入的对象放进容器
            PushObj(obj);
        }
        
        /// <summary>
        /// 放入
        /// </summary>
        /// <param name="obj"></param>
        public void PushObj(GameObject obj)
        {
            // 对象进容器
            PoolQueue.Enqueue(obj);
            // 设置父物体
            obj.transform.SetParent(FatherObj.transform);
            // 设置隐藏
            obj.SetActive(false);
        }

        /// <summary>
        /// 拿出
        /// </summary>
        /// <returns></returns>
        public GameObject GetObj(Transform parent=null)
        {
            GameObject obj = PoolQueue.Dequeue();
            // 显示对象
            obj.SetActive(true);
            // 设置父物体为空
            obj.transform.SetParent(parent);
            if (parent == null)
            {
                // 回归默认场景
                SceneManager.MoveGameObjectToScene(obj,SceneManager.GetActiveScene());
            }
            return obj;
        }
    }
}