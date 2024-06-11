//资源管理器
//管理器负责加载以及卸载资产
//对外部隐藏AssetBundle的存在
//所有的Asset均是按照逻辑实体分组
//所有的资源的加载全部是异步

using UnityEngine;

public class AssetsManager
{
    // T LoadAsset<T>() where T : new()
    // {
    //     return null;
    // }

    //加载角色

    //加载UI
    GameObject LoadUiPrefab()
    {
        return null;
    }

    Sprite LoadSprite()
    {
        return null;
    }
}