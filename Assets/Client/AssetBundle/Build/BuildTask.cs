using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;

public class BuildBundle
{
    public int    id;
    public string hash;
    public ulong  size;

    //每个BuildGroup都会是一个bundle目录
    //剩下的目录则由Bundlemode决定
    public string bundleName;

    //Bundle的相对路径
    public string bundlePath;


    //该Bundle内所有Asset路径
    public List<string> assets = new List<string>();

    public int[] deps = new int[] { };


    public void AddAsset(string asset)
    {
        assets.Add(asset);
    }
}


public class BuildTask
{
    public Dictionary<string, Node> nodes;

    public BuildConfig buildConfig;

    //public List<BuildBundle>               buildBundles;
    public Dictionary<string, BuildBundle> buildBundles;

    public void Build()
    {
        //加载buildConfig；
    }

    public void AddBuildBundle(BuildBundle buildBundle)
    {
    }

    //根据Asset获取对应的Node
    //用于构建加载方式
    public Node GetNode(string path)
    {
        return null;
    }

    public BuildBundle GetBuildBundle(string name)
    {
        if (!buildBundles.ContainsKey(name))
        {
            BuildBundle buildBundle = new BuildBundle();
            buildBundles.Add(name, buildBundle);
        }

        return buildBundles[name];
    }
}