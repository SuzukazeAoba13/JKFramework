using UnityEngine;

namespace JKFramework
{
    public class SingletonMono<T>:MonoBehaviour where T:MonoBehaviour
    {
        public static T Instance;

        protected virtual void Awake()
        {
            Instance = this as T;
        }
    }
}