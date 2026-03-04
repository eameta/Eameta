using System.IO;
using Ea.Meta;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class StartupSettingsPreparation : IStartupSettingsPreparation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IKernelPreparation.Execute(IRunningContext runningContext)
        {
            // 从元数据中读取设置，并写到硬盘上
            string directory = runningContext.Kernel.StartupSettings.Directory;
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, StartupSettingsManager.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                File.WriteAllText(Path.Combine(directory, metaItem.Name), metaItem.Content);
            }
        }
    }
}