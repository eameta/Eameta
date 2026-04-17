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
using Ea.Customization;
using Ea.Data;
using Ea.Extensive;
using Ea.Meta;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 内核准备器
    /// </summary>
    sealed class KernelPreparer
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly Kernel kernel;

        /// <summary>
        /// 内核准备器
        /// </summary>
        /// <param name="kernel"></param>
        public KernelPreparer(Kernel kernel)
        {
            this.kernel = kernel;
        }

        /// <summary>
        /// 执行准备
        /// </summary>
        public void Prepare()
        {
            Logger.Start("Kernel Prepare", nameof(Kernel));
            try
            {
                // 单元测试情况下，不进行准备动作
                if (kernel.Properties.ConfigurationSection.UnitTest)
                {
                    return;
                }

                // 准备元数据存储器
                Execute<IMetaStoragePreparation>();

                // 准备配置数据
                Execute<ICustomPreparation>();

                // 数字身份证书
                Execute<IDigitalIdentityCredentialPreparation>();

                // 准备插件加载信息
                Execute<IKernelLoadingPreparation>();

                // 插件设置准备
                Execute<IStartupSettingsPreparation>();

                // 数据架构准备
                Execute<IDataSchemaPreparation>();

                // 功能初始化动作
                new FunctionInitializer(kernel).Execute();
            }
            catch(Exception ex)
            {
                Logger.Error($"内核准备时发生异常：{ex.Message}。", ex);
                throw;
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        private void Execute<T>() where T: IKernelPreparation
        {
            Logger.Start(string.Format("Execute IKernelPreparation \"{0}\"", typeof(T)), "Execute IKernelPreparation");
            try
            {
                Logger.InfoFormat("Execute IKernelPreparation \"{0}\" begin.", typeof(T));

                Extension extension = kernel.Extension.SimpleClass(typeof(T));
                if (extension.Count != 1)
                {
                    Logger.ErrorFormat("{0} not implement.", typeof(T));
                    throw new EaException(Formatter.String(Resources.Ex_Ea_KernelPreparer_NotFoundKernelPreparation, typeof(T)));
                }

                T preparation = kernel.CreateInstance<T>(extension.GetFirst());
                using (IRunningContext runningContext = Kernel.CreateRunningContext(kernel, typeof(T).Name))
                {
                    preparation.Execute(runningContext);
                }

                Logger.InfoFormat("Execute IKernelPreparation \"{0}\" end.", typeof(T));
            }
            finally
            {
                Logger.Stop();
            }
        }

        #region 功能初始化

        /// <summary>
        /// 功能初始化器
        /// </summary>
        private sealed class FunctionInitializer
        {
            private readonly Kernel kernel;
            private readonly List<IFunctionInitialization> initializations = new List<IFunctionInitialization>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public FunctionInitializer(Kernel kernel)
            {
                this.kernel = kernel;
                Extension extension = kernel.Extension.SimpleClass(typeof(IFunctionInitialization));
                initializations.AddRange(extension.CreateInstances<IFunctionInitialization>(kernel));
            }

            /// <summary>
            /// 
            /// </summary>
            public void Execute()
            {
                int repeatCount = 0;
                StringBuilder logBuilder = new StringBuilder();
                while (true)
                {
                    if (repeatCount > initializations.Count)
                    {
                        Logger.Info(logBuilder.ToString());
                        throw new EaException(Formatter.String(Resources.Ex_Ea_KernelPreparer_TooMuchFunctionInitialization, initializations.Count));
                    }

                    int availiables = 0;
                    logBuilder.AppendLine($"Function initializations (count={initializations.Count}) at {repeatCount + 1} time.");
                    foreach (IFunctionInitialization initialization in initializations)
                    {
                        using (IRunningContext runningContext = Kernel.CreateRunningContext(kernel, $"nameof(FunctionInitializer) {repeatCount}"))
                        {
                            if (initialization.IsAvailiable(runningContext))
                            {
                                logBuilder.AppendLine($"Executing function initialization: {initialization.GetType()}.");
                                initialization.Execute(runningContext);
                                logBuilder.AppendLine($"Executed function initialization: {initialization.GetType()}.");
                                availiables++;
                            }
                            else
                            {
                                logBuilder.AppendLine($"Skip function initialization: {initialization.GetType()}.");
                            }
                        }
                    }
                    repeatCount++;

                    if (availiables == 0)
                    {
                        break;
                    }
                }
                Logger.Info(logBuilder.ToString());
            }
        }

        #endregion
    }
}
