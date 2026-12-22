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
using System.Globalization;
using System.Runtime.InteropServices;
using Ea.Globalization;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Converge
{
    /// <summary>
    /// 页面级聚合值显示控件基类。
    /// 聚合值来自所在列表页当前查询条件对应的 criteria，由 <see cref="ConvergeScalars"/> 统一求值。
    /// </summary>
    public abstract class AbstractConvergeView : Control
    {
        /// <summary>
        /// 格式字符串。为空时直接输出值；含 <c>{0</c> 时按复合格式处理（如 <c>{0:N2}</c>），
        /// 否则按数值格式处理（如 <c>N2</c>）。
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 前置文本
        /// </summary>
        public AbstractText BeforeText
        {
            get;
            set;
        }

        /// <summary>
        /// 后置文本
        /// </summary>
        public AbstractText AfterText
        {
            get;
            set;
        }

        /// <summary>
        /// 是否已完整配置，可以参与聚合
        /// </summary>
        protected abstract bool CanConverge
        {
            get;
        }

        /// <summary>
        /// 创建聚合表达式
        /// </summary>
        /// <returns></returns>
        protected abstract Expression CreateConvergingExpression();

        /// <summary>
        /// 设计期显示文本
        /// </summary>
        protected abstract string DesigningText
        {
            get;
        }

        /// <summary>
        /// 向页面登记聚合表达式。
        /// 聚合控件通常位于列表页的非重复区域；若位于重复行内，行控件创建晚于预收集，
        /// 由 <see cref="ConvergeScalars.TryGetValue"/> 在渲染时按需补算。
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (!Visible || !CanConverge)
            {
                return;
            }

            // 聚合值只在列表页提供；其它页面不登记，渲染时也保持空白
            if (!DataContext.Contains<ConvergeScalars>())
            {
                return;
            }

            DataContext.Get<ConvergeScalars>().Register(CreateConvergingExpression());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (!CanConverge || !DataContext.Contains<ConvergeScalars>())
            {
                return;
            }

            Expression expression = CreateConvergingExpression();
            if (Expression.IsNullOrEmpty(expression))
            {
                return;
            }

            if (!DataContext.Get<ConvergeScalars>().TryGetValue(expression, out object value))
            {
                return;
            }

            string beforeText = BeforeText?.Get(RunningContext);
            string afterText = AfterText?.Get(RunningContext);

            if (!string.IsNullOrEmpty(beforeText))
            {
                writer.Write(beforeText);
            }

            writer.Write(FormatValue(value, FormatString));

            if (!string.IsNullOrEmpty(afterText))
            {
                writer.Write(afterText);
            }
        }

        /// <summary>
        /// 设计期只显示占位文本，不读数据上下文（设计期访问数据上下文会抛异常）
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(string.IsNullOrEmpty(DesigningText) ? GetType().Name : DesigningText, writer);
        }

        /// <summary>
        /// 按格式字符串输出聚合值。
        /// </summary>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        internal static string FormatValue(object value, string formatString)
        {
            if (value == null)
            {
                return string.Empty;
            }

            if (string.IsNullOrEmpty(formatString))
            {
                return Convert.ToString(value, CultureInfo.CurrentUICulture) ?? string.Empty;
            }

            if (formatString.IndexOf("{0", StringComparison.Ordinal) >= 0)
            {
                return string.Format(CultureInfo.CurrentUICulture, formatString, value);
            }

            if (value is IFormattable formattable)
            {
                return formattable.ToString(formatString, CultureInfo.CurrentUICulture);
            }

            return Convert.ToString(value, CultureInfo.CurrentUICulture) ?? string.Empty;
        }
    }
}
