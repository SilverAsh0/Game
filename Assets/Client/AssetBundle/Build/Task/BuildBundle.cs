using UnityEditor;
using UnityEditor.Build.Reporting;

class BuildBundles : IBuildStep
{
    public void Step(BuildTask buildTask)
    {
        //访问Setting中的平台和压缩数据

        //调用Build接口
        
        //记录Bundle的关键信息，比如hash，size等

        //并将构建的Bundle拷贝到新目录
    }
}