using Net.Server;

namespace LockStep.Server
{
    public class Player : UdxPlayer
    {
        internal bool readyBattle;
        public new Scene Scene => base.Scene as Scene;
    }
}
