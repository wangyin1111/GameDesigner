#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using System;
using Net.Client;
using Net.Common;
using Net.Helper;
using Net.Share;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Net.Component
{
    [DefaultExecutionOrder(1)]//在NetworkTransform组件之前执行OnDestroy，控制NetworkTransform处于Control模式时退出游戏会同步删除所有网络物体
    public partial class ClientManager : SingletonMono<ClientManager>, ISendHandle
    {
        private bool mainInstance;
        private ClientBase _client;
        public TransportProtocol protocol = TransportProtocol.Tcp;
        public string ip = "127.0.0.1";
        public int port = 9543;
#if UNITY_EDITOR
        public bool localTest;
#endif
        public bool debugRpc = true;
        public bool startConnect = true;
        public NetworkUpdateMode updateMode = NetworkUpdateMode.Thread;
        public Performance performance = Performance.Realtime;
        public int keepAliveTimeout = 5000;
        public int keepAliveCount = 3;
        public int reconnectInterval = 2000;
        public int reconnectCount = 10;
        public WebSetting webSetting = new();
        public bool dontDestroyOnLoad = true;

        public ClientBase Client
        {
            get
            {
                if (_client == null)
                {
                    var typeName = $"Net.Client.{protocol}Client";
                    var type = AssemblyHelper.GetType(typeName);
                    if (type == null)
                        throw new Exception($"请导入:{protocol}协议!!!");
                    _client = Activator.CreateInstance(type) as ClientBase;
                    InitConfig();
                }
                return _client;
            }
            set => _client = value;
        }

        /// <summary>
        /// 客户端唯一标识
        /// </summary>
        public static long Identify => UserId;
        /// <summary>
        /// 客户端唯一标识
        /// </summary>
        public static long UserId => Instance.Client.UserId;

        protected override void Awake()
        {
            base.Awake();
            mainInstance = true;
            if (dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);
            Application.runInBackground = true;
        }

        // Use this for initialization
        protected virtual void Start()
        {
            if (startConnect)
                _ = Connect();
        }

        public virtual void InitConfig()
        {
            _client.UseUnityThread = true;
            _client.Ip = ip;
            _client.Port = port;
            _client.RpcAdapter.LogRpc = debugRpc;
            _client.UpdateMode = updateMode;
            _client.Performance = performance;
            _client.Config.ReconnectCount = reconnectCount;
            _client.Config.ReconnectInterval = reconnectInterval;
            _client.Config.KeepAliveTimeout = keepAliveTimeout;
            _client.Config.KeepAliveCount = keepAliveCount;
            _client.OnSetConfigInfo(webSetting.scheme, webSetting.sslProtocols, webSetting.pfxPath, webSetting.password);
        }

        public UniTask<bool> Connect()
        {
            _client = Client;
#if !UNITY_WEBGL
            var ips = global::System.Net.Dns.GetHostAddresses(ip);
            if (ips.Length > 0)
                _client.Ip = ips[RandomHelper.Range(0, ips.Length)].ToString();
            else
#endif
                _client.Ip = ip;
#if UNITY_EDITOR
            if (localTest) _client.Ip = "127.0.0.1";
#endif
            _client.Port = port;
            _client.RpcAdapter.AddRpc(this);
            return _client.Connect(result =>
            {
                if (result) _client.Call(new byte[1]);//发送一个字节:调用服务器的OnUnClientRequest方法, 如果不需要账号登录, 则会直接允许进入服务器
            });
        }

        // Update is called once per frame
        public virtual void Update()
        {
            if (_client == null)
                return;
            _client.Update();
        }

        public virtual void OnDestroy()
        {
            if (!mainInstance)
                return;
            _client?.Close();
        }

        /// <summary>
        /// 发起场景同步操作, 在同一个场景的所有客户端都会收到该操作参数operation
        /// </summary>
        /// <param name="operation"></param>
        public static void AddOperation(Operation operation)
        {
            Instance.Client.AddOperation(operation);
        }

        public static void AddRpc(object target)
        {
            I.Client.RpcAdapter.AddRpc(target);
        }

        public static void RemoveRpc(object target)
        {
            I.Client.RpcAdapter.RemoveRpc(target);
        }

        /// <summary>
        /// 判断uid是否是本地唯一id(本机玩家标识)
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static bool IsLocal(int uid)
        {
            if (Instance == null)
                return false;
            return instance._client.UserId == uid;
        }

        public static void CallUnity(Action ptr)
        {
            I.Client.RpcAdapter.WorkerQueue.Call(ptr);
        }

        #region 发送接口实现
        public void Call(uint protocol, params object[] pars)
        {
            ((ISendHandle)Client).Call(protocol, pars);
        }

        public void Call(NetCmd cmd, uint protocol, params object[] pars)
        {
            ((ISendHandle)Client).Call(cmd, protocol, pars);
        }

        public void Call(byte[] buffer)
        {
            ((ISendHandle)Client).Call(buffer);
        }

        public void Call(NetCmd cmd, byte[] buffer)
        {
            ((ISendHandle)Client).Call(cmd, buffer);
        }

        public void Call(string func, params object[] pars)
        {
            ((ISendHandle)Client).Call(func, pars);
        }

        public void Call(NetCmd cmd, string func, params object[] pars)
        {
            ((ISendHandle)Client).Call(cmd, func, pars);
        }

        public void Call(IRpcModel model)
        {
            ((ISendHandle)Client).Call(model);
        }

        public UniTask<RpcModelAsync> Request(uint protocol, params object[] pars)
        {
            return ((ISendHandle)Client).Request(protocol, pars);
        }

        public UniTask<RpcModelAsync> Request(uint protocol, in RequestTimeout timeout, params object[] pars)
        {
            return ((ISendHandle)Client).Request(protocol, timeout, pars);
        }

        public UniTask<RpcModelAsync> Request(uint protocol, in RequestTimeout timeout, bool intercept, params object[] pars)
        {
            return ((ISendHandle)Client).Request(protocol, timeout, intercept, pars);
        }

        public UniTask<RpcModelAsync> Request(NetCmd cmd, uint protocol, in RequestTimeout timeout, params object[] pars)
        {
            return ((ISendHandle)Client).Request(cmd, protocol, timeout, pars);
        }

        public UniTask<RpcModelAsync> Request(NetCmd cmd, uint protocol, in RequestTimeout timeout, bool intercept, params object[] pars)
        {
            return ((ISendHandle)Client).Request(cmd, protocol, timeout, intercept, pars);
        }

        public UniTask<RpcModelAsync> Request(NetCmd cmd, uint protocol, RequestTimeout timeout, bool intercept, SyncSerialize serialize, byte[] buffer, params object[] pars)
        {
            return ((ISendHandle)Client).Request(cmd, protocol, timeout, intercept, serialize, buffer, pars);
        }
        #endregion
    }
}
#endif