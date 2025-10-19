using Net.Common;
using Net.Component;
using System.Reflection;
using UnityEngine;

namespace GameCore
{
    [DefaultExecutionOrder(-50)]
    public class Global : SingletonMono<Global>
    {
        [SerializeField] protected Camera uiCamera;
        [SerializeField] protected ResourcesManager resources;
        [SerializeField] protected UIManager ui;
        [SerializeField] protected AssetUpdateManager checkUpdate;
        [SerializeField] protected TableManager table;
        [SerializeField] protected SceneManager scene;
        [SerializeField] protected new AudioManager audio;
        [SerializeField] protected TimerManager timer;
        [SerializeField] protected ConfigManager config;
        [SerializeField] protected NetworkManager network;
        [SerializeField] protected Logger logger;
        [SerializeField] protected ObjectPool pool;
        [SerializeField] protected EventManager @event;
        [SerializeField] protected PlayerPrefsManager playerPrefs;
        [SerializeField] protected ProcedureManager procedure;

        public static ResourcesManager Resources;
        public static UIManager UI;
        public static AssetUpdateManager CheckUpdate;
        public static TableManager Table;
        public static SceneManager Scene;
        public static AudioManager Audio;
        public static TimerManager Timer;
        public static ConfigManager Config;
        public static NetworkManager Network;
        public static Logger Logger;
        public static ObjectPool Pool;
        public static EventManager Event;
        public static PlayerPrefsManager PlayerPrefs;
        public static ProcedureManager Procedure;

        public AssetBundleMode Mode => Config.Mode;
        public Platform Platform => Config.Platform;
        public string Version => Config.Version;
        public string entryRes;
        public bool Addressables => Config.Addressables;
        public bool dontDestroyOnLoad = true;

        public static Camera UICamera { get => Instance.uiCamera; set => Instance.uiCamera = value; }
        public static Assembly HotfixAssembly { get; set; }

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        protected virtual void Initialize()
        {
            Resources = resources;
            UI = ui;
            CheckUpdate = checkUpdate;
            Table = table;
            Scene = scene;
            Audio = audio;
            Timer = timer;
            Config = config;
            Network = network;
            Logger = logger;
            Pool = pool;
            Event = @event;
            PlayerPrefs = playerPrefs;
            Procedure = procedure;
            if (dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Global旧组件交接数据给新的Global组件
        /// </summary>
        /// <param name="newGlobal"></param>
        protected virtual void Change()
        {
            resources.Change(Resources);
            table.Change(Table);
        }

        /// <summary>
        /// 当初始化完成，初始化包括检查热更新，文件下载等等
        /// </summary>
        public async virtual void OnInit()
        {
            if (string.IsNullOrEmpty(entryRes))
                return;
            await Resources.InstantiateAsync<GameObject>(entryRes);
        }
    }
}