using Net.Component;

namespace GameCore
{
    public class NetworkManager : NetworkManagerBase
    {
        public virtual bool CheckRequestTimeout(int code)
        {
            if (code == 0)
            {
                Global.UI.Message.ShowUI("网络请求", "请求超时!");
                return true;
            }
            return false;
        }
    }
}