using System.Collections.Generic;
using UnityEditor;

public class BuildAsset
{
}

public class BuildBundle
{
    public List<string> assets;
    public int    id;
    public string hash;
    public ulong  size;
    //每个BuildGroup都会是一个bundle目录
    //剩下的目录则由Bundlemode决定
    public string bundleName;
    public string bundlePath;
    public int[]  deps;
}

public class BuildTask
{
    public BuildConfig       buildConfig;
    public List<BuildBundle> buildBundles;
    public List<BuildAsset>  buildAssets;
    public List<BuildGroup>  buildGroups;
    public List<string>      buildChanges;

    public void Build()
    {
        //加载buildConfig；
    }
}