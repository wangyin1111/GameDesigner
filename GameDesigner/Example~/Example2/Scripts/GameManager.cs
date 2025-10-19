#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using Net.Common;
using Net.Component;
using System.Collections.Generic;
using UnityEngine;

namespace Example2
{
    public class GameManager : SingletonMono<GameManager>
    {
        //public List<Player> players = new List<Player>();
        //public List<AIMonster> enemys = new List<AIMonster>();
        public RectTransform canvasRT;
        public HeadBloodBar headBloodBar;
        public FlyingWord flyingWord;
        public Transform UIRoot;
    }
}
#endif