// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
