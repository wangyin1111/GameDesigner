#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Example2
{
    public class InputFire : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public static bool IsFire;

        public void OnPointerDown(PointerEventData eventData)
        {
            IsFire = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsFire = false;
        }
    }
}
#endif