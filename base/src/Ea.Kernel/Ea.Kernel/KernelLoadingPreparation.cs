using System;
using System.IO;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class KernelLoadingPreparation : IKernelLoadingPreparation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IKernelPreparation.Execute(IRunningContext runningContext)
        {
            KernelProperties kernelProperties = runningContext.Kernel.Properties;

            string filePath = kernelProperties.LoadingFilePath;
            string fileContent = null;
            if (File.Exists(filePath))
            {
                fileContent = File.ReadAllText(filePath);
            }

            // 从元数据中读取设置，并写到硬盘上
            string metaContent;
            MetaItem metaItem;
            if(MetaUtil.TryGetEvery(runningContext, KernelLoading.META_PATH, false, out metaItem))
            {
                metaContent = metaItem.Content;
            }
            else
            {
                // 空配置时，采用默认配置，加载了两个基本的设计插件
                metaContent = KernelLoading.InternalReadDefaultXml();
            }
            File.WriteAllText(filePath, metaContent);

            if (metaContent != fileContent)
            {
                throw new KernelPrepareException($@"KernelLoading content changed,file content({filePath}) != meta content.
--- file content ---
{fileContent}
--- meta content ---
{metaContent}", true);
            }
        }
    }
}