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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [DataItemResourceRequirement(typeof(PaginationOptions))]
    [GuidAttribute("bbd77403-3f7d-40c8-b70a-3b37667de305")] //0374d7bb7d3fc840b70a3b37667de305
    public sealed class PaginationNumericalHyperlinks: AbstractHtmlLi
    {
        private int count;

        /// <summary>
        /// 
        /// </summary>
        public PaginationNumericalHyperlinks()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        public PaginationNumericalHyperlinks(int count)
        {
            Count = count;
        }

        /// <summary>
        /// 显示页码数量
        /// </summary>
        public int Count
        {
            get { return count; }
            set { count = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PaginationNumericalHyperlinks SetCount(int value)
        {
            Count = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            // 起止页索引
            int start, end, middleStart, middleEnd, currentNumber;
            PaginationOptions options;
            if (IsDesigningControl)
            {
                start = 1;
                middleStart = start;
                end = 2;
                middleEnd = end;
                currentNumber = 1;
                options = null;
            }
            else
            {
                WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
                pagingInfo.GetNumberRange(Count, out middleStart, out middleEnd);
                start = 1;
                end = pagingInfo.Count;
                currentNumber = pagingInfo.Number;
                options = DataContext.Get<PaginationOptions>();
            }

            if (start < middleStart)
            {
                RenderHyperlink(writer, options, start);
                if (start + 1 < middleStart)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "page-item");
                    writer.RenderBeginTag(HtmlTag.Li);
                    writer.AddAttribute(HtmlAttribute.Class, "page-link page-ellipsis d-none d-sm-none d-md-inline-block");
                    writer.RenderBeginTag(HtmlTag.A);
                    writer.Write("…");
                    writer.RenderEndTag();
                    // </li>
                    writer.RenderEndTag();
                }
            }

            // 中部页码区
            for (int i = middleStart; i <= middleEnd; i++)
            {
                if (i == currentNumber)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "page-item");
                    writer.RenderBeginTag(HtmlTag.Li);
                    writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                    writer.AddAttribute(HtmlAttribute.Class, "page-link active");
                    writer.RenderBeginTag(HtmlTag.Span);
                    writer.Write(i);
                    writer.RenderEndTag();
                    // </li>
                    writer.RenderEndTag();
                }
                else
                {
                    RenderHyperlink(writer, options, i);
                }
            }

            if (end > middleEnd)
            {
                if (end - 1 > middleEnd)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "page-item");
                    writer.RenderBeginTag(HtmlTag.Li);
                    writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                    writer.AddAttribute(HtmlAttribute.Class, "page-link page-ellipsis d-none d-sm-none d-md-inline-block");
                    writer.RenderBeginTag(HtmlTag.A);
                    writer.Write("…");
                    writer.RenderEndTag();
                    // </li>
                    writer.RenderEndTag();
                }
                RenderHyperlink(writer, options, end);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        /// <param name="number"></param>
        private static void RenderHyperlink(HtmlWriter writer, PaginationOptions options, int number)
        {
            writer.AddAttribute(HtmlAttribute.Class, "page-item");
            writer.RenderBeginTag(HtmlTag.Li);
            if (options != null)
            {
                writer.AddAttribute(HtmlAttribute.Href, JsUtil.BuildHrefJs(String.Concat(options.VariableName, ".a(", number, ")")));
            }

            writer.AddAttribute(HtmlAttribute.Class, "page-link");
            writer.RenderBeginTag(HtmlTag.A);
            writer.Write(number);
            writer.RenderEndTag();
            // </li>
            writer.RenderEndTag();
        }
    }
}
