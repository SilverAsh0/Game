using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class PathHelper
{
    public static string GetFileSuffix(string path)
    {
        int index = path.LastIndexOf('\\');
        return path.Substring(index + 1);
    }

    //根据路径获取文件名，无后缀
    public static string RemoveFileSuffix(string path)
    {
        path = Path.GetFileName(path);
        int index = path.LastIndexOf('.');
        return path.Substring(0, index);
    }

    public static string SetFilePrefix(string file)
    {
        return "\\" + file;
    }

    public static string SetFileSuffix(string file)
    {
        return file + "\\";
    }

    public static string RemoveTarget(string origin, string target)
    {
        return origin.Replace(target, "");
    }
}