#if !SERVER
using ActorSystem;
using UnityEngine;

namespace AOIExample
{
    public partial class Robot : Actor
    {
        protected override ActorView GetViewPrefab()
        {
            return Object.FindAnyObjectByType<SceneManager>().actorViews[1];
        }
    }
}
#endif