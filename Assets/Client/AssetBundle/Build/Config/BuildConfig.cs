using System.Collections.Generic;
using UnityEngine;

public class ObjectReferenceAttribute : PropertyAttribute
{

}


public enum BundleMode
{
    //该Group中的所有设置为此的Node，将会合并到一个AssetBundle中
    PackTogether,
    //该Node中的asset以文件为单位打包，包括嵌套文件
    PackByFile,
    //该Node中的asset以文件夹为单位浅打包，仅对文件夹生效
    //如路径a/b/c/d.txt
    //将生成a/b/c.ab
    PackByDirectory1,
    //该Node中的asset以文件夹为单位深打包，仅对文件夹生效
    //如路径a/b/c/d.txt
    //将生成a/b/c/d.ab
    PackByDirectory2,
    //该Node中的asset以asset的路径直接打包
    PackByRaw,
}

public enum AddressMode
{
    LoadByPath,
    LoadByName,
    LoadByDependiencies,
    LoadByNameWithoutExtension,
}

//节点可以以文件夹或者asset形式存在
//TODO：考虑一个Bundle内支持多个asset？
//如果是文件夹表示该文件夹下的所有资源
public class BuildNode
{
    [ObjectReference] public string      asset;     //以单个Asset存在
    
    public string      directory; //以Directory存在
    public BundleMode  bundleMode;
    public AddressMode addressMode;    
}

public enum DeliveryMode
{
    Install,
    Download_Start, //开始游戏下载
    Download_Play,  //游玩时下载
    Download_Click, //点击时下载
}

public class BuildGroup
{
    public string       groupName = "New Group";
    public int          groupId;
    public bool         groupEnable; //group是否会参与构建
    public DeliveryMode deliveryMode = DeliveryMode.Install;    
    public List<BuildNode> buildNodes = new List<BuildNode>();
    
}


public class BuildConfig : ScriptableObject
{
    public string           configName;
    public List<BuildGroup> groups;
}