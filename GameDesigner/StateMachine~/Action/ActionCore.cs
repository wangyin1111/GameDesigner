#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace GameDesigner
{
    /// <summary>
    /// 内置的技能动作行为组件, 此组件包含播放音效, 处理技能特效
    /// </summary>
    public class ActionCore : ActionCoreBase
    {
        /// <summary>
        /// 技能粒子物体
        /// </summary>
		public GameObject effect;
        /// <summary>
        /// 粒子物体生成模式
        /// </summary>
		public ActiveMode activeMode = ActiveMode.Instantiate;
        /// <summary>
        /// 粒子物体销毁或关闭时间
        /// </summary>
		public float hideTime = 1f;
        /// <summary>
        /// 粒子物体对象池
        /// </summary>
		public List<GameObject> objectPool = new();
        /// <summary>
        /// 粒子位置设置
        /// </summary>
		public SpwanMode spwanMode = SpwanMode.localPosition;
        /// <summary>
        /// 作为粒子挂载的父对象 或 作为粒子生成在此parent对象的位置
        /// </summary>
		public Transform parent;
        /// <summary>
        /// 粒子出生位置
        /// </summary>
		public Vector3 postion = new(0, 1.5f, 2f);
        /// <summary>
        /// 粒子角度
        /// </summary>
        public Vector3 rotation;

        public override void OnAnimationEvent()
        {
            if (effect == null)
                return;
            if (activeMode == ActiveMode.Instantiate)
                Object.Destroy(InstantiateSpwan(), hideTime);
            else if (activeMode == ActiveMode.ObjectPool)
            {
                bool active = false;
                for (int i = 0; i < objectPool.Count; i++)
                {
                    var obj = objectPool[i];
                    if (obj == null)
                    {
                        objectPool.RemoveAt(i);
                        break;
                    }
                    if (!obj.activeSelf)
                    {
                        obj.SetActive(true);
                        obj.transform.SetParent(null);
                        SetPosition(obj);
                        active = true;
                        _ = HideSpwanTime(obj);
                        break;
                    }
                }
                if (!active)
                {
                    var go = InstantiateSpwan();
                    objectPool.Add(go);
                    _ = HideSpwanTime(go);
                }
            }
            else
            {
                effect.SetActive(true);
                SetPosition(effect);
            }
        }

        private async UniTaskVoid HideSpwanTime(GameObject gameObject)
        {
            await UniTask.Delay((int)(hideTime * 1000));
            if (gameObject != null)
                gameObject.SetActive(false);
        }

        /// <summary>
        /// 设置技能位置
        /// </summary>
		private void SetPosition(GameObject go)
        {
            switch (spwanMode)
            {
                case SpwanMode.localPosition:
                    go.transform.localPosition = transform.TransformPoint(postion);
                    go.transform.eulerAngles = transform.eulerAngles + rotation;
                    break;
                case SpwanMode.SetParent:
                    parent = parent ? parent : transform;
                    go.transform.SetParent(parent);
                    go.transform.position = parent.TransformPoint(postion);
                    go.transform.eulerAngles = parent.eulerAngles + rotation;
                    break;
                case SpwanMode.SetInTargetPosition:
                    parent = parent ? parent : transform;
                    go.transform.SetParent(parent);
                    go.transform.position = parent.TransformPoint(postion);
                    go.transform.eulerAngles = parent.eulerAngles + rotation;
                    go.transform.SetParent(null);
                    break;
                case SpwanMode.ActiveLocalPosition:
                    go.transform.localPosition = postion;
                    go.transform.localEulerAngles = rotation;
                    break;
            }
        }

        /// <summary>
        /// 技能实例化
        /// </summary>
		private GameObject InstantiateSpwan()
        {
            var go = Object.Instantiate(effect);
            OnSpwanEffect(go);
            SetPosition(go);
            return go;
        }

        /// <summary>
        /// 当技能物体实例化
        /// </summary>
        /// <param name="effect"></param>
        public virtual void OnSpwanEffect(GameObject effect) { }

        public override void OnDestroy()
        {
            foreach (var obj in objectPool)
            {
                Object.Destroy(obj);
            }
        }
    }
}
#endif