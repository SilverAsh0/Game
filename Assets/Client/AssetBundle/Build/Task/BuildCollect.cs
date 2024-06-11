//搜集器可以说控制了Bundle的粗粒度，
//可以通过自定义规则来定制单个Bundle
//不过一般搜集器都是按照逻辑实体来分组的，倒是没必要了

using System.Collections.Generic;
using System.IO;
using System.Text;

public class BuildCollect : IBuildStep
{
    private StringBuilder path;

    public void Step(BuildTask buildTask)
    {
        //对BuildFroup和BundleNode进行转换 
        //将其转换为BuildBundle结构便于后继构建
        BuildConfig buildConfig = buildTask.buildConfig;
        List<Group> groups      = buildConfig.groups;
        for (int i = 0; i < groups.Count; i++)
        {
            CollectBundle(groups[i], groups[i].groupName, buildTask);
        }
    }

    public void CollectBundle(Group group, string groupPath, BuildTask task)
    {
        //生成BuildBundle
        List<Node> nodes = group.buildNodes;

        string groupName  = PathHelper.SetFileSuffix(group.groupName);
        string bundleName = null;
        //先不考虑directory的情况
        for (int i = 0; i < nodes.Count; i++)
        {
            Node node = nodes[i];
            switch (node.bundleMode)
            {
                case BundleMode.PackTogether:
                    bundleName = groupName + group.groupName;
                    break;
                case BundleMode.PackByFile:
                    string assetName = PathHelper.RemoveFileSuffix(node.asset);
                    bundleName = groupName + assetName;
                    break;
                case BundleMode.PackByDirectory1: break;
                case BundleMode.PackByDirectory2: break;
                case BundleMode.PackByRaw:        break;
            }

            var buildBundle = task.GetBuildBundle(bundleName);
            buildBundle.AddAsset(node.asset);
        }
    }
}