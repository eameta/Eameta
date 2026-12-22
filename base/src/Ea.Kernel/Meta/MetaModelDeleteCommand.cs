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
using Ea.Globalization;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaModelDeleteCommand : AbstractMetaModelCommand
    {
        private readonly MetaModelKey key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        internal MetaModelDeleteCommand(MetaModelKey key)
        {
#if DEBUG
            Debug.AssertIsNotNull(key);
#endif
            this.key = key;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            if (RunningContext.Kernel.DesignStoreType == MetaStoreType.None)
            {
                throw new MetaException("当前未配置可写的设计等级（DesignStoreType），设计功能不可用。");
            }

            // 设计态元数据变更期间持有写锁；事务场景由 OnTransactionEnd 释放，非事务场景由本方法释放
            IDisposable metaWrite = RunningContext.EnterMetaWrite();
            try
            {
                ExecuteCore();
            }
            finally
            {
                if (!RunningContext.IsInTransaction)
                {
                    metaWrite.Dispose();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ExecuteCore()
        {
            MetaModelManager manager = MetaModelManager.GetInstance(Kernel);
            IMetaModel model = manager.Get(RunningContext, key);

            // 删除前处理]
            model.OnDeleting(RunningContext);

            IPrimaryMetaModel primary = GetPrimary(model);
            RegisterMetaModel(primary.MetaPath);

            // 对主对象进行设置前调用
            if (model != primary)
            {
                primary.OnSetting(RunningContext);
            }

            // 重新获取子模型，因为OnSetting动作中可能重新加载子模型，导致子模型的删除无法在主模型中体现
            if (model is ISecondaryMetaModel)
            {
                if (MetaModelManager.TryGetSecondaryMetaModel(RunningContext, primary, key.Secondary, out ISecondaryMetaModel smm))
                {
                    model = smm;
                }
                else
                {
                    // 未找到子模型，无需删除
                    return;
                }
            }

            try
            {
                // 删除多语言文本
                MetaMultilingualText.RecursiveDelete(RunningContext, model);

                ISecondaryMetaModel secondary = model as ISecondaryMetaModel;
                if (secondary != null)
                {
                    // 清除本级模型
                    secondary.PathSegment.Clear(RunningContext, secondary.ParentModel);

                    MetaItem metaItem = primary.CreateCurrentMetaItem(Kernel);
                    metaItem.Content = XmlUtil.Serialize(Kernel, primary);
                    Execute(MetaUtil.CreateSetCommand(RunningContext, metaItem));
                }
                else
                {
                    Execute(MetaUtil.CreateDeleteCommand(RunningContext, primary.CreateCurrentMetaItem(Kernel)));
                }

                // 删除后处理
                model.OnDeleted(RunningContext);
                // 对主对象进行设置后调用
                if (model != primary)
                {
                    primary.OnSetted(RunningContext);
                }

                // 重启相关服务
                RestartModelServices();
            }
            finally
            {
                primary.ClearDesigning(RunningContext);
            }
        }
    }
}
