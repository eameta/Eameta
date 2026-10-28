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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.Expressive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [XmlSerializable]
    [GuidAttribute("0bd77403-a943-48d8-b707-7fa904f35126")] //0374d70b43a9d848b7077fa904f35126
    public sealed class QueryConditionsView: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryConditionsView(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 当前表达式资源
        /// </summary>
        [XmlIgnore]
        public ExpressionResource EditExpressionResource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<QueryConditions>())
            {
                Visible = false;
                return;
            }

            QueryConditions queryConditions = DataContext.Get<QueryConditions>();
            Visible = !queryConditions.IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                // 设计时呈现
                RenderGroupTitle(writer, "搜索条件");
                for (int i = 1; i <= 2; i++)
                {
                    RenderSup(writer, i.ToString());

                    // 表达式
                    HttpUtil.HtmlEncode(string.Format("Condition {0}", i), writer);
                    writer.Write(Formatter.SPACE);
                }
                return;
            }

            QueryConditions queryConditions = DataContext.Get<QueryConditions>();
            if (queryConditions.IsEmpty)
            {
                return;
            }

            ExpressionResource expressionResource = EditExpressionResource;
            if (expressionResource == null)
            {
                if (DataContext.Contains<ExpressionResource>())
                {
                    expressionResource = DataContext.Get<ExpressionResource>();
                }

                if (expressionResource == null)
                {
                    Control target = Closest<Control>(control => control.DataResource.MultiItems.Contains<Edata>());
                    if (target != null)
                    {
                        expressionResource = target.CreateQueryExpressionResourceByMulti<Edata>(RunningContext, string.Empty, string.Empty);
                    }
                    else
                    {
                        expressionResource = ExpressionResource;
                    }
                }
            }

            DataItemResource queriableItem;
            if (DataResource.MultiItems.TryGet<Edata>(String.Empty, out queriableItem))
            {
                expressionResource.Queriables.Set(queriableItem);
            }

            if (queryConditions.FixedCondition != null)
            {
                RenderGroupTitle(writer, "固定条件");

                string displayText = queryConditions.FixedCondition.GetDisplayPlain(RunningContext, expressionResource);
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, ExpressionViewCssName.Normal));
                writer.RenderBeginTag(HtmlTag.Span);
                HttpUtil.HtmlEncode(displayText, writer);
                writer.RenderEndTag();
                writer.Write(Formatter.SPACE);
            }

            foreach (QueryKeyConditions keyConditions in queryConditions.Conditions)
            {
                Render(writer, expressionResource, keyConditions);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="expressionResource"></param>
        /// <param name="providerConditions"></param>
        private void Render(HtmlWriter writer, ExpressionResource expressionResource, QueryKeyConditions providerConditions)
        {
            // 无任何条件时不显示
            int count = providerConditions.Count;
            if (count == 0)
            {
                return;
            }

            RenderGroupTitle(writer, providerConditions.DisplayName);

            int counter = 0;
            foreach (Expression condition in providerConditions)
            {
                if (count > 1)
                {
                    counter++;
                    RenderSup(writer, counter.ToString());
                }

                // 表达式
                string displayText = condition.GetDisplayPlain(RunningContext, expressionResource);
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, ExpressionViewCssName.Normal));
                writer.RenderBeginTag(HtmlTag.Span);
                HttpUtil.HtmlEncode(displayText, writer);
                writer.RenderEndTag();
                writer.Write(Formatter.SPACE);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="groupTitle"></param>
        private void RenderGroupTitle(HtmlWriter writer, string groupTitle)
        {
            writer.AddAttribute(HtmlAttribute.Class, "group-title");
            writer.RenderBeginTag(HtmlTag.Span);
            HttpUtil.HtmlEncode(groupTitle, writer);
            writer.RenderEndTag();
            writer.Write(Formatter.SPACE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="text"></param>
        private void RenderSup(HtmlWriter writer, string text)
        {
            writer.AddAttribute(HtmlAttribute.Class, "font-weight-bold");
            writer.RenderBeginTag(HtmlTag.Sup);
            HttpUtil.HtmlEncode(text, writer);
            writer.RenderEndTag();
            writer.Write(Formatter.SPACE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(QueryCssName.QueryConditions);
        }
    }
}
