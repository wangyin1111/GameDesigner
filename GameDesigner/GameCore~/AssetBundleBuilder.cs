#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameCore
{
    public enum CollectType
    {
        TopDirectoryOnly,
        TopDirectoryOnlyHashName,
        AllDirectories,
        AllDirectoriesHashName,
        AllDirectoriesSplit,
        AllDirectoriesSplitHashName,
    }

    [Flags]
    public enum FilterOptions
    {
        None = 0,
        AnimationClip = 1 << 1,
        AudioClip = 1 << 2,
        AudioMixer = 1 << 3,
        ComputeShader = 1 << 4,
        Font = 1 << 5,
        GUISkin = 1 << 6,
        Material = 1 << 7,
        Mesh = 1 << 8,
        Model = 1 << 9,
        PhysicMaterial = 1 << 10,
        Prefab = 1 << 11,
        Scene = 1 << 12,
        Script = 1 << 13,
        Shader = 1 << 14,
        Sprite = 1 << 15,
        Texture = 1 << 16,
        VideoClip = 1 << 17,
    }

    [Serializable]
    public class AssetBundlePackage
    {
        public string name;
        public bool enable = true;
        public bool needing = true;
        public bool encrypt;
        public bool encryptJson;
        public bool compressionJson;
        public CollectType type;
        public List<Object> paths = new();
        public FilterOptions filter;
        public List<Object> filters = new();
    }

    public class AssetBundleBuilder : ScriptableObject
    {
        public GlobalConfig config;
        public bool autoIncrement = false;
        public string outputPath = "AssetBundles/";
        public bool clearFolders = true;
        public bool copyToStreamingAssets;
        [Tooltip("增量打包AB资源，当出现较大的资源文件夹时，只需要打包一次，其余只打被修改过的包即可")]
        public bool incrementalPackaging;
        public BuildAssetBundleOptions options = BuildAssetBundleOptions.ChunkBasedCompression;
        [Tooltip("AssetBundle文件格式后缀")]
        public string packageFormat;
        [Tooltip("AssetBundle文件如果超过理想大小, 则进行分包")]
        public long singlePackageSize = 1024 * 1024 * 20; //单包最大20m
        public List<AssetBundlePackage> Packages = new();
        public string tablePath = "Assets/Arts/Table";
        public string tableScriptPath = "Assets/Scripts/Data/Config";
        public string hotfixPath = "Assets/Arts/Hotfix";
        [Tooltip("可显示进度休眠次数, 项目不大, 可设为1, 资源过多可设置1000或以上")]
        public int displaySleep = 10;
        [Header("补充元数据")]
        public List<string> AOTMetaAssemblyNames = new()
        {
            "mscorlib.dll",
            "System.dll",
            "System.Core.dll",
            "UniTask.dll",
        };
        public string MainAssemblyName = "Main.dll";
        public bool copyPdb = true;
        private static AssetBundleBuilder instance;
        public static AssetBundleBuilder Instance
        {
            get
            {
                if (instance == null)
                {
                    var guids = AssetDatabase.FindAssets("AssetBundleBuilder");
                    foreach (var guid in guids)
                    {
                        var path = AssetDatabase.GUIDToAssetPath(guid);
                        var assetBundleBuilder = AssetDatabase.LoadAssetAtPath<AssetBundleBuilder>(path);
                        if (assetBundleBuilder != null)
                        {
                            instance = assetBundleBuilder;
                            break;
                        }
                    }
                }
                return instance;
            }
        }

        [MenuItem("Assets/GameDesigner/GameCore/Create AssetBundleBuilder")]
        public static void CreateAssetBundleBuilder()
        {
            var assetBundleBuilder = CreateInstance<AssetBundleBuilder>();
            assetBundleBuilder.options = BuildAssetBundleOptions.ChunkBasedCompression;
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(path))
                path = "Assets";
            else if (Path.GetExtension(path) != "")
                path = path.Replace(Path.GetFileName(AssetDatabase.GetAssetPath(Selection.activeObject)), "");
            var assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/AssetBundleBuilder.asset");
            AssetDatabase.CreateAsset(assetBundleBuilder, assetPathAndName);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = assetBundleBuilder;
        }
    }
}
#endif