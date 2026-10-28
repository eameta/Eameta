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
using System.Reflection;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核配置生命器管理器，管理所有正在运行的内核配置
    /// </summary>
    public sealed class KernelPropertiesLifeSpanController
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly Dictionary<long, KernelProperties> kernels = new Dictionary<long, KernelProperties>();
        private readonly Dictionary<long, int> eraKernels = new Dictionary<long, int>();

        /// <summary>
        /// 
        /// </summary>
        private KernelPropertiesLifeSpanController()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="properties"></param>
        /// <returns></returns>
        public bool Contains(KernelProperties properties)
        {
            return kernels.ContainsKey(properties.StartingTime.Ticks);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="properties"></param>
        internal void Register(KernelProperties properties)
        {
            kernels.Add(properties.StartingTime.Ticks, properties);
            properties.Initialize();

            int eraKernelCount;
            if (!eraKernels.TryGetValue(properties.EraManager.Ticks, out eraKernelCount))
            {
                eraKernelCount = 0;
            }
            eraKernelCount++;
            eraKernels[properties.EraManager.Ticks] = eraKernelCount;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="properties"></param>
        internal void Unregister(KernelProperties properties)
        {
            KernelProperties kernelProperties;
            if (!kernels.TryGetValue(properties.StartingTime.Ticks, out kernelProperties))
            {
                // 如果当前纪元已经更新，则进行纪元清理
                properties.Dispose(properties.EraManager.IsOld());
                return;
            }

            kernelProperties.Dispose(false);
            kernels.Remove(properties.StartingTime.Ticks);

            int eraKernelCount;
            if (!eraKernels.TryGetValue(kernelProperties.EraManager.Ticks, out eraKernelCount))
            {
                return;
            }
            eraKernelCount--;
            eraKernels[kernelProperties.EraManager.Ticks] = eraKernelCount;

            if (eraKernelCount > 0)
            {
                return;
            }

            // 如果当前纪元已经更新，则进行纪元清理
            if (kernelProperties.EraManager.IsOld())
            {
                kernelProperties.Dispose(true);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return kernels.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public static readonly KernelPropertiesLifeSpanController Instance = new KernelPropertiesLifeSpanController();
    }
}
