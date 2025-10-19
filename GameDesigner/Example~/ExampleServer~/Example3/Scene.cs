using Net.Common;
using Net.Component;
using Net.Server;
using Net.Share;
using System.Collections.Generic;

namespace LockStep.Server
{
    public class Scene : SceneBase<Player>
    {
        public bool battle;
        public List<OperationList> frameDatas = new();
        internal bool check;
        internal int actionId;

        //帧同步核心功能
        public override void Update()
        {
            if (!battle)
                return;
            var players = Clients;
            if (players.Count <= 0)
            {
                Frame = 0;
                frameDatas.Clear();
                battle = false;
                return;
            }
            int count = operations.Count;
            OnPacket(count);
            Frame++;
        }

        public override void OnExit(Player client)
        {
            if (Count <= 0) //如果没人时要清除操作数据，不然下次进来会直接发送Command.OnPlayerExit指令给客户端，导致客户端的对象被销毁
                operations.Clear();
            else
                AddOperation(new Operation(OperCommand.QuitGame, client.UserId));
        }
    }
}
