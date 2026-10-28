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
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式资源和上下文工厂，用于生成基础表达式资源和上下文
    /// </summary>
    sealed class ExpressionResourceAndContextProviderFactory
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        readonly ICollection<IExpressionResourceAndContextProviderProvider> providers;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public ExpressionResourceAndContextProviderFactory(Kernel kernel)
        {
            providers = kernel.Extension.CreateInstances<IExpressionResourceAndContextProviderProvider>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<IExpressionContextProvider> CreateContexts(IRunningContext runningContext)
        {
            List<IExpressionContextProvider> results = new List<IExpressionContextProvider>();
            foreach(IExpressionResourceAndContextProviderProvider provider in providers)
            {
                results.Add(provider.CreateContext(runningContext));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<IExpressionResourceProvider> CreateResources(IRunningContext runningContext)
        {
            List<IExpressionResourceProvider> results = new List<IExpressionResourceProvider>();
            foreach (IExpressionResourceAndContextProviderProvider provider in providers)
            {
                results.Add(provider.CreateResource(runningContext));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="includeDynamic"></param>
        /// <returns></returns>
        public ICollection<IExpressionResourceProvider> CreateResources(IRunningContext runningContext, bool includeDynamic)
        {
            List<IExpressionResourceProvider> results = new List<IExpressionResourceProvider>();
            foreach (IExpressionResourceAndContextProviderProvider provider in providers)
            {
                if (!provider.IsDynamic || includeDynamic)
                {
                    try
                    {
                        results.Add(provider.CreateResource(runningContext));
                    }
                    catch (Exception ex)
                    {
                        Logger.Fatal($"{provider.GetType()}创建{typeof(IExpressionResourceProvider)}时发生异常。", ex);
                        if (runningContext.Kernel.Status == KernelStatus.Normal)
                        {
                            throw;
                        }
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ExpressionResourceAndContextProviderFactory GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<ExpressionResourceAndContextProviderFactory>(() => new ExpressionResourceAndContextProviderFactory(kernel));
        }
    }
}
