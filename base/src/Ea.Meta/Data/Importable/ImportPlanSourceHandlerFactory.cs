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

using Ea.Data.Importable.Source;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ImportPlanSourceHandlerFactory
    {
        private readonly List<ImportPlanSourceHandler> handlers = new List<ImportPlanSourceHandler>();
        private readonly Dictionary<string, ImportPlanSourceHandler> dictionary = new Dictionary<string, ImportPlanSourceHandler>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ImportPlanSourceHandlerFactory(Kernel kernel)
        {
            foreach (ImportPlanSourceHandler handler in kernel.Extension.CreateInstances<ImportPlanSourceHandler>())
            {
                foreach (string extension in handler.Extensions)
                {
                    // 扩展名统一按小写登记，避免大小写不同导致查找失败
                    dictionary[extension.ToLower()] = handler;
                }
                handlers.Add(handler);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<ImportPlanSourceHandler> Handlers
        {
            get { return handlers; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public bool Contains(string extension)
        {
            return !String.IsNullOrEmpty(extension) && dictionary.ContainsKey(extension.ToLower());
        }

        /// <summary>
        /// 根据扩展名查找处理器
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public ImportPlanSourceHandler GetHandler(string extension)
        {
            try
            {
                return dictionary[extension.ToLower()];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(String.Format("不支持处理文件后缀为“{0}”的数据文件。", extension), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public static ImportPlanSourceHandlerFactory GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<ImportPlanSourceHandlerFactory>(() => new ImportPlanSourceHandlerFactory(kernel));
        }
    }
}
