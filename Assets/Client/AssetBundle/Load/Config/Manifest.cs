//全局表，键值对，用于快速寻找AsetBundle的路径
//1.记录了所有的AssetBundle极其依赖关系
//关于依赖的问题，目前见到有两种记录方式
//一种基于全局Table的，一种基于局部Table的
//全局的记录的信息相对少一点，可以通过int记录
//局部的记录的信息相对多一点，需要通过路径记录
//除了全局Table和局部Table之外，
//引用关系可以通过记录Asset之间的，也可以记录Bundle之间
//前者在部分情况下不会出现多加载的问题
//2.记录了如何加载对应资源
//即通过路径还是名字加载等都能找到对应的资产

using System.Collections.Generic;

//用于2，记录Asset到AssetBundle的映射关系
public class ManifestAsset
{
    public string      name;
    public string      path;
    public int         bundle; //该Asset位于的AssetBundle
    public AddressMode addressMode;
}

public class ManifestGroup
{
    public string       name;
    public string       id;
    public DeliveryMode deliveryMode;
}

public class ManifestBundle
{
    //记录引用
    public string path;
    public int[]  deps;
}

public class Manifest
{
    public List<ManifestGroup>  groups;
    public List<ManifestAsset>  assets;
    public List<ManifestBundle> bundles;
}