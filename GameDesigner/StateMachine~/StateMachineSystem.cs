#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using Net.System;
using UnityEngine;

namespace GameDesigner
{
    public class StateMachineSystem : MonoBehaviour
    {
        private static StateMachineSystem instance;
        public static StateMachineSystem Instance
        {
            get
            {
#if UNITY_EDITOR
                if (!ThreadManager.IsRuning)
                    return instance;
#endif
                if (instance == null)
                {
                    instance = FindObjectOfType<StateMachineSystem>(true);
                    if (instance == null)
                        instance = new GameObject("StateMachineSystem").AddComponent<StateMachineSystem>();
                }
                return instance;
            }
        }
        private readonly FastList<StateController> controllers = new();

        private void Awake()
        {
            if (instance == null)
                instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            for (int i = 0; i < controllers._size; i++)
            {
                controllers._items[i].Update();
            }
        }

        private void LateUpdate()
        {
            for (int i = 0; i < controllers._size; i++)
            {
                controllers._items[i].LateUpdate();
            }
        }

        private void FixedUpdate()
        {
            for (int i = 0; i < controllers._size; i++)
            {
                controllers._items[i].FixedUpdate();
            }
        }

        public static void AddStateController(StateController controller)
        {
            var i = Instance;
            if (i == null | controller == null)
                return;
            i.controllers.Add(controller);
        }

        public static void RemoveStateController(StateController controller)
        {
            var i = Instance;
            if (i == null | controller == null)
                return;
            i.controllers.Remove(controller);
        }
    }
}
#endif