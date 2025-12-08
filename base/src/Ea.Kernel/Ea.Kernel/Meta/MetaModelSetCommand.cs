using System;
using System.Collections.Generic;
using System.Text;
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
