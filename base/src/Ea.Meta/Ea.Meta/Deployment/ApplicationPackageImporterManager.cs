using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包导入器管理器
    /// </summary>
    public sealed class ApplicationPackageImporterManager
    {
        private volatile ApplicationPackageImporter current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public ApplicationPackageImporter Create(IRunningContext runningContext, Func<ApplicationPackageImporter> handler)
        {
            lock (typeof(ApplicationPackageImporterManager))
            {
                if (current != null)
                {
                    throw new EaException("已有应用包正在导入，不能重复导入！");
                }

                current = handler();
                return current;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public ApplicationPackageImportProgress GetProgress(Kernel kernel, Comb id)
        {
            lock (typeof(ApplicationPackageImporterManager))
            {
                if (current == null)
                {
                    return ApplicationPackageImportProgress.ReadFromFile(kernel, id);
                }

                ApplicationPackageImportProgress progress = current.Progress;
                if (progress.IsCompleted)
                {
                    current = null;
                }
                return progress;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ApplicationPackageImporterManager GetInstance(Kernel kernel)
        {
            lock (typeof(ApplicationPackageImporterManager))
            {
                return kernel.ObjectPool.GetSingleton<ApplicationPackageImporterManager>(() => { return new ApplicationPackageImporterManager(); });
            }
        }
    }
}
