using System.Reflection;

namespace Ea.Debugging
{
    /// <summary>
    /// PDB调试文件分析器接口
    /// </summary>
    public interface IProgramDatabaseParser
    {
        /// <summary>
        /// 分析程序集的源代码目录位置
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        string GetSourceDirectory(Assembly assembly, ILogger logger);
    }
}
