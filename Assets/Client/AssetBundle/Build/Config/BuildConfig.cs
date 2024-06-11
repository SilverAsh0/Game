using System.Collections.Generic;
using UnityEngine;

public class ObjectReferenceAttribute : PropertyAttribute
{
}


public enum DeliveryMode
{
    Install,
    Download_Start, //开始游戏下载
    Download_Play,  //游玩时下载
    Download_Click, //点击时下载
}


public class Group
{
    public string       groupName = "New Group";
    public int          groupId;
    public bool         groupEnable; //group是否会参与构建
    public DeliveryMode deliveryMode = DeliveryMode.Install;
    public List<Node>   buildNodes   = new List<Node>();
}

//节点可以以文件夹或者asset形式存在
//TODO：考虑一个Bundle内支持多个asset？
//如果是文件夹表示该文件夹下的所有资源
public class Node
{
    [ObjectReference] public string asset; //以单个Asset存在

    public string      directory; //以Directory存在
    public BundleMode  bundleMode;
    public AddressMode addressMode;
}

//所有Bundle的后缀均为.ab
public enum BundleMode
{
    //该Group中的所有设置为此的Node，将会合并到一个AssetBundle中
    //该AssetBundle的名字为Group的名字
    PackTogether,

    //该Node中的asset以文件为单位打包，包括嵌套文件
    //并且Bundle的名字为File名字
    PackByFile,

    //该Node中的asset以文件夹为单位浅打包，仅对文件夹生效
    //如路径a/b/c/d.txt
    //将生成a/b/c.ab
    //scene/first/navmesh/first.navmesh
    //scene/first/lightmap/first.lightmap
    ////scene/first/navmesh.ab
    //scene/first/lightmap.ab
    PackByDirectory1,

    //该Node中的asset以文件夹为单位深打包，仅对文件夹生效
    //如路径a/b/c/d.txt
    //将生成a/b/c/d.ab
    //ui/loading.prefab
    PackByDirectory2,

    //该Node中的asset以asset的路径直接打包
    PackByRaw,
}

public enum AddressMode
{
    LoadByPath,
    LoadByName,
    LoadByDependiencies, //不会生成加载路径
    LoadByNameWithoutExtension,
}


public class BuildConfig : ScriptableObject
{
    public string      configName;
    public List<Group> groups;
}