using Cysharp.Threading.Tasks;
using GameCore;
using Net.Unity;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public static class OtherExtensions
{
    public static T LoadAsset<T>(this string self) where T : Object
    {
        return Global.Resources.LoadAsset<T>(self);
    }

    public static Sprite ToSprite(this string self)
    {
        return Global.Resources.LoadAsset<Sprite>(self);
    }

    public static Sprite ToSprite(this string self, string name)
    {
        return Global.Resources.LoadAssetWithSubAssets<Sprite>(self).Where(sprite => sprite.name == name).FirstOrDefault();
    }

    public static void LoadSprite(this Image self, string imgPath)
    {
        self.sprite = ToSprite(imgPath);
    }

    public static void LoadSpriteUrl(this Image self, string imgUrl)
    {
        _ = LoadSpriteUrlInternal(self, imgUrl);
    }

    private static async UniTaskVoid LoadSpriteUrlInternal(Image self, string imgUrl)
    {
        if (string.IsNullOrEmpty(imgUrl))
            return;
        if (!imgUrl.StartsWith("http"))
            if (!File.Exists(imgUrl))
                return;
        await UnityWebRequestEx.GetAsync<object>(imgUrl, new TextureDHParameter(true), null, request =>
        {
            var texture = DownloadHandlerTexture.GetContent(request);
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            self.sprite = sprite;
            return default;
        },
        error =>
        {
            Debug.LogError(error);
            return default;
        },
        Global.Config.Timeout);
    }
}
