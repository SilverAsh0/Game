//搜集器可以说控制了Bundle的粗粒度，
//可以通过自定义规则来定制单个Bundle
//不过一般搜集器都是按照逻辑实体来分组的，倒是没必要了

using System.Collections.Generic;
using System.IO;

public class BuildCollect : IBuildStep
{
    public void Step(BuildTask buildTask)
    {
        //对BuildFroup和BundleNode进行转换 
        //将其转换为BuildBundle结构便于后继构建
        BuildConfig      buildConfig = buildTask.buildConfig;
        List<BuildGroup> groups      = buildConfig.groups;
        for (int i = 0; i < groups.Count; i++)
        {
            CollectBundle(groups[i], groups[i].groupName, buildTask);
        }
    }

    public void CollectBundle(BuildGroup group, string groupPath, BuildTask task)
    {       
        //生成BuildBundle
        List<BuildNode> nodes = group.buildNodes;
        for (int i = 0; i < nodes.Count; i++)
        {
            
            BuildNode node = nodes[i];

            switch (node.bundleMode)
            {
                case BundleMode.PackTogether:
                    break;
                case BundleMode.PackByFile:

                    break;
                
                case BundleMode.PackByDirectory1:            break;
                case BundleMode.PackByDirectory2:      break;
                case BundleMode.PackByRaw:                  break;
            }
        }
    }
}