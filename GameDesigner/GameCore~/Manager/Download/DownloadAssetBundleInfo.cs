using System.Collections.Generic;

namespace GameCore
{
    public class AssetBundleUpdateInfo
    {
        public AssetPackage assetPackage;
        public List<AssetBundleInfo> assetBundleUpdateInfos = new();
        public long fileSize;
    }
}