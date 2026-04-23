using UnityEngine;
using System.Collections.Generic;

namespace JKFrame
{
    public class PoolManager : ManagerBase<PoolManager>
    {
        // 根节点
        [SerializeField]
        private GameObject _poolRootObj;
        // GameObject对象容器
        private Dictionary<string, GameObjectPoolData> _gameObjectPoolDic;
        
        public override void Init()
        {
            base.Init();
            _gameObjectPoolDic =  new Dictionary<string, GameObjectPoolData>();
            Debug.Log("PoolManager Init");
        }

        /// <summary>
        /// 获取GameObject
        /// </summary>
        /// <param name="prefab"></param>
        /// <typeparam name="T">最终组件</typeparam>
        /// <returns></returns>
        public T GetGameObject<T>(GameObject prefab,Transform parent=null) where T : UnityEngine.Object
        {
            GameObject obj = GetGameObject(prefab, parent);
            if (obj != null)
            {
                return obj.GetComponent<T>();
            }
            return null;
        }

        /// <summary>
        /// 获取GameObject
        /// </summary>
        /// <param name="prefab"></param>
        /// <returns></returns>
        public GameObject GetGameObject(GameObject prefab,Transform parent=null)
        {
            GameObject obj = null;
            string name = prefab.name;
            if (CheckGameObjectPool(prefab))
            {
                obj = _gameObjectPoolDic[name].GetObj(parent);
            }
            else
            { 
                obj = Instantiate(prefab, parent);
                obj.name = name;
            }
            return obj;
        }

        private bool CheckGameObjectPool(GameObject prefab)
        {
            string name = prefab.name;
            return _gameObjectPoolDic.ContainsKey(name) &&  _gameObjectPoolDic[name].PoolQueue.Count > 0;
        }
        
        /// <summary>
        /// GameObject 放入对象池
        /// </summary>
        /// <param name="obj"></param>
        public void PushGameObject(GameObject obj)
        {
            string name =obj.name;
            if (!_gameObjectPoolDic.ContainsKey(name))
            {
                _gameObjectPoolDic.Add(name,new GameObjectPoolData(obj,_poolRootObj));
            }
            _gameObjectPoolDic[name].PushObj(obj);
        }

        public void Clear()
        {
            _gameObjectPoolDic.Clear();
        }
    }
}