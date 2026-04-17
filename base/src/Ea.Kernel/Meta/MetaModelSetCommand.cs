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

using Ea.Globalization;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaModelSetCommand : AbstractMetaModelCommand
    {
        private readonly IMetaModel model;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        internal MetaModelSetCommand(IMetaModel model)
        {
#if DEBUG
            Debug.AssertIsNotNull(model);
#endif
            if (!model.IsDesigning)
            {
                // 暂不进行限制，因为初始化等情况
                //throw new MetaException(String.Format("The model '{0}' cannot be change unless it's designing!", MetaUtil.BuildKey(model)));
            }

            this.model = model;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            // 设置前调用
            model.OnSetting(RunningContext);

            IPrimaryMetaModel primary = GetPrimary(model);
            MetaItem metaItem = primary.CreateCurrentMetaItem(Kernel);
            metaItem.Content = XmlUtil.Serialize(Kernel, primary);
            // 验证路径
            MetaUtil.CheckMetaPath(nameof(MetaItem.Path), metaItem.Path);
            RegisterMetaModel(primary.MetaPath);

            // 对主对象进行设置前调用
            if (model != primary)
            {
                primary.OnSetting(RunningContext);
            }

            try
            {
                Execute(MetaUtil.CreateSetCommand(RunningContext, metaItem));
                // 保存多语言文本
                MetaMultilingualText.RecursiveSet(RunningContext, model);

                model.OnSetted(RunningContext);
                // 对主对象进行设置后调用
                if (model != primary)
                {
                    primary.OnSetted(RunningContext);
                }

                // 重启相关服务，这样可以确保服务正确运行
                RestartModelServices();
            }
            finally
            {
                primary.ClearDesigning(RunningContext);
            }
        }
    }
}
