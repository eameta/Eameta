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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Mold;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 列表链接（链接到数据列表页面）
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.View))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [Guid("e8be8a03-e3e4-4361-9083-8345298030b3")] //038abee8e4e3614390838345298030b3
    public sealed class ListHyperlink : AbstractHtmlA
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string Href
        {
            get { return base.Href; }
            set { base.Href = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(ResponderFilter))]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 目标筛选条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(TargetFilterExpressionResourceCreator))]
        public Expression TargetFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 查询目标表资源项
        /// </summary>
        public DataItemResource Target
        {
            get;
            private set;
        }

        /// <summary>
        /// 查询目标表达式资源
        /// </summary>
        public ExpressionResource TargetExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible || ResponderKey.IsEmpty)
            {
                return;
            }

            // 查询条件
            if (!Expression.IsNullOrEmpty(TargetFilterCondition))
            {
                Expression replaced = TargetFilterCondition;
                if (TargetExpressionResource == null)
                {
                    Initialize(RunningContext);
                }
                if (!Expression.IsPlain(RunningContext, TargetExpressionResource, TargetFilterCondition))
                {
                    ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), TargetExpressionResource);
                    replaced = TargetFilterCondition.ToPlain(RunningContext, expressionContext);
                }
                // 处理条件，非查询量的变量和局部参数提前估值
                AddParameter(WebUtil.QUERY_PARAM_Q, new ExpressionCompressed(replaced).ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (ResponderKey.IsEmpty)
            {
                return;
            }

            ListResponderExtension listResponderExtension = Responder.Get(runningContext, ResponderKey).GetExtension<ListResponderExtension>(runningContext);

            Target = DataItemResource.Create<Edata>(false, DesignId, nameof(Target), string.Empty)
                .AddSpecs(listResponderExtension.Bentity.ToSpecs())
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(typeof(ListHyperlink), nameof(Target)));
            TargetExpressionResource = new ExpressionResource(ExpressionResource);
            TargetExpressionResource.Providers.Add(new VariableExpressionResourceProvider(Target, "查询目标"));
            TargetExpressionResource.Queriables.Set(Target.GlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(runningContext.GetString(GetType()));
        }

        #region 内嵌类 - 响应者过滤

        /// <summary>
        /// 
        /// </summary>
        private sealed class ResponderFilter : IResponderFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="mold"></param>
            /// <returns></returns>
            public bool Filter(Kernel kernel, ResponderMold mold)
            {
                return typeof(List).IsAssignableFrom(mold.Type);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <param name="responder"></param>
            /// <returns></returns>
            public bool Filter(IRunningContext runningContext, Control control, Responder responder)
            {
                return true;
            }
        }

        #endregion

        #region 目标筛选条件表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class TargetFilterExpressionResourceCreator : AbstractControlExpressionResourceCreator<ListHyperlink>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, ListHyperlink control)
            {
                if (control.TargetExpressionResource == null)
                {
                    control.Initialize(runningContext);
                }
                return control.TargetExpressionResource;
            }
        }

        #endregion
    }
}