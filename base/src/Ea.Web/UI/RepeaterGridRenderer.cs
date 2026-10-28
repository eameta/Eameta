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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bdd77403-70c7-406a-b70e-5f3ff9067683")] //0374d7bdc7706a40b70e5f3ff9067683
    public class RepeaterGridRenderer: RepeaterRenderer
    {
        private int columnCount = 2;
        private bool isFluid = true;

        /// <summary>
        /// 分栏数
        /// </summary>
        public int ColumnCount
        {
            get { return columnCount; }
            set { columnCount = Math.Max(2, value); }
        }

        /// <summary>
        /// 采用流式栅格
        /// </summary>
        public bool IsFluid
        {
            get { return isFluid; }
            set { isFluid = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repeater"></param>
        /// <param name="writer"></param>
        protected override void Render(Repeater repeater, HtmlWriter writer)
        {
            int columnIndex = -1,
                 colspan = 12/ColumnCount;
            writer.AddAttribute(HtmlAttribute.Class, IsFluid ? "row-fluid" : "row");
            writer.RenderBeginTag(HtmlTag.Div);
            foreach(Control child in repeater.Controls)
            {
                columnIndex++;
                if (columnIndex >= ColumnCount)
                {
                    columnIndex = 0;

                    // </div>
                    writer.RenderEndTag();

                    //
                    writer.AddAttribute(HtmlAttribute.Class, IsFluid ? "row-fluid" : "row");
                    writer.RenderBeginTag(HtmlTag.Div);
                }

                //
                writer.AddAttribute(HtmlAttribute.Class, string.Format("span{0}", colspan));
                writer.RenderBeginTag(HtmlTag.Div);

                child.RenderControl(writer);

                writer.RenderEndTag();
            }

            writer.RenderEndTag();
        }
    }
}
