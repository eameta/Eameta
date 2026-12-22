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
using System.Text;
using Ea.Properties;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractMetaModelCommand: AbstractUndoableCommand
    {
        // 模型相关服务类型，回滚时统一释放相关服务，避免这些服务加载了错误的元数据
        private readonly HashSet<Type> modelServiceTypes = new HashSet<Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="primaryMetaPath"></param>
        protected void RegisterMetaModel(string primaryMetaPath)
        {
            IPrimaryMetaModelProvider provider = MetaModelManager.GetInstance(Kernel).InternalGetProvider(primaryMetaPath);
            if (provider.ServiceType != null)
            {
                modelServiceTypes.Add(provider.ServiceType);
            }
        }

        /// <summary>
        /// 释放
        /// </summary>
        protected void ReleaseModelServices()
        {
            foreach(Type serviceType in modelServiceTypes)
            {
                Kernel.Services.Release(RunningContext, serviceType);
            }
        }

        /// <summary>
        /// 重启
        /// </summary>
        protected void RestartModelServices()
        {
            Ea.RunningContext stagingContext = Ea.RunningContext.UnwrapRunningContext(this.RunningContext);
            if (stagingContext != null && stagingContext.IsStagingRestartDeferred)
            {
                // 暂存作用域内延迟重启：登记受影响的服务，由作用域结束时统一重启一次
                foreach (Type serviceType in modelServiceTypes)
                {
                    stagingContext.AddStagingServiceType(serviceType);
                }
                return;
            }

            // 以原子重启方式执行：重启期间其它线程对相关服务的获取会等待，避免与元数据变更事务互等
            Kernel.Services.Restart(RunningContext, modelServiceTypes);
        }

        #region 找到所属的主元模型

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected static IPrimaryMetaModel GetPrimary(IMetaModel model)
        {
            IPrimaryMetaModel primary = model as IPrimaryMetaModel;
            return primary ?? RecursiveGetPrimary((ISecondaryMetaModel)model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="secondary"></param>
        /// <returns></returns>
        private static IPrimaryMetaModel RecursiveGetPrimary(ISecondaryMetaModel secondary)
        {
            IMetaModel parent = secondary.ParentModel;
            if (parent == null)
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_MetaModelSetCommand_SecondaryMetaModelParentIsNull, secondary.GetType()));
            }

            IPrimaryMetaModel primary = parent as IPrimaryMetaModel;
            return primary ?? RecursiveGetPrimary((ISecondaryMetaModel)parent);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected override void Undo()
        {
            ReleaseModelServices();
        }
    }
}
