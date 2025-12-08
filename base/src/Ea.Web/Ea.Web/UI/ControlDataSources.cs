using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Source;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("74cd8203-b4f1-4130-8cfc-6a3661f4ad04")] //0382cd74f1b430418cfc6a3661f4ad04
    public sealed class ControlDataSources: DataSources
    {
        private Control control;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Control Control
        {
            get { return control; }
            internal set
            {
                control = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 是否是前置数据源
        /// </summary>
        [XmlIgnore]
        public bool IsPre
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(IsPre ? nameof(Control.PreDataSources): nameof(Control.DataSources));
        }

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public override bool EnableMultiple
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb DataResourceOwnerId => Control.DesignId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override ExpressionResource CreateExpressionResource(IRunningContext runningContext)
        {
            // 控件比较特殊（因此这里重载，避免调用上级模型表达式资源导致错误）
            return ExpressionResource.Create(runningContext, true);
        }
    }
}
