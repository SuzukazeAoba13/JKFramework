using JKFramework;
using UnityEngine;

namespace JKFrame
{
    public class GameRoot : SingletonMono<GameRoot>
    {
        protected override void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            base.Awake();
            DontDestroyOnLoad(gameObject);
            InitManagers();
        }

        private void InitManagers()
        {
            ManagerBase[]  managers = GetComponents<ManagerBase>();
            foreach (ManagerBase managerBase in managers)
            {
                managerBase.Init();
            }
        }
    }
}