using Net.Common;
using Net.Component;
using System;

namespace Example2
{
    public class GameEvent : SingletonMono<GameEvent>
    {
        public static Action OnPlayerDead;
    }
}