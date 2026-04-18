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
    /// 浮动单元格面板（静态）
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Table)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("09e67003-6847-48c6-bb0b-92d5d2a942d6")] //0370e6094768c648bb0b92d5d2a942d6
    public class FlowCellPanel : AbstractHtmlContainerElementControl
    {
        private readonly FlowCellContainer head;
        private readonly FlowCellContainer body;
        private readonly FlowCellContainer foot;

        private string columns;
        private int columnCount = 1;

        private int[] gridColumns;

        /// <summary>
        /// 浮动单元格面板
        /// </summary>
        public FlowCellPanel()
            : base(HtmlTag.Table)
        {
            Controls.Add(head = new FlowCellContainer(HtmlTablePart.Head));
            Controls.Add(body = new FlowCellContainer(HtmlTablePart.Body));
            Controls.Add(foot = new FlowCellContainer(HtmlTablePart.Foot));
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(FlowCell), true)]
        public ControlCollection Head
        {
            get { return head.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(FlowCell), true)]
        public ControlCollection Body
        {
            get { return body.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public FlowCell CreateBody(params Control[] children)
        {
            FlowCell cell = new FlowCell();
            Body.Add(cell);
            foreach(Control child in children)
            {
                cell.Controls.Add(child);
            }
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public FlowCell CreateFormTitle(params Control[] children)
        {
            FlowCell cell = CreateBody(children).SetAdjacentType(FlowCellAdjacentType.BindingNext);
            cell.CssName.Add(FlowCellCssName.Title);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public FlowCell CreateFormTitle(string text)
        {
            FlowCell cell = CreateBody(new HtmlText(text)).SetAdjacentType(FlowCellAdjacentType.BindingNext);
            cell.CssName.Add(FlowCellCssName.Title);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public FlowCell CreateFormTitleTop(params Control[] children)
        {
            FlowCell cell = CreateBody(children).SetAdjacentType(FlowCellAdjacentType.BindingNext);
            cell.CssName.Add(FlowCellCssName.Title, FlowCellCssName.TitleTop);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public FlowCell CreateFormTitleTop(string text)
        {
            FlowCell cell = CreateBody(new HtmlText(text)).SetAdjacentType(FlowCellAdjacentType.BindingNext);
            cell.CssName.Add(FlowCellCssName.Title, FlowCellCssName.TitleTop);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public FlowCell CreateFormContent(params Control[] children)
        {
            FlowCell cell = CreateBody(children);
            cell.CssName.Add(FlowCellCssName.Content);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(FlowCell), true)]
        public ControlCollection Foot
        {
            get { return foot.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Columns
        {
            get { return columns; }
            set { columns = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal int ColumnCount
        {
            get { return columnCount; }
        }

        /// <summary>
        /// 网格列配置
        /// </summary>
        public int[] GridColumns
        {
            get { return gridColumns; }
            set { gridColumns = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            columnCount = gridColumns != null ? gridColumns.Length : (string.IsNullOrEmpty(columns) ? 1 : columns.Split(',').Length);

            RenderHead(writer);
            RenderBody(writer);
            RenderFoot(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderHead(HtmlWriter writer)
        {
            head.RenderControl(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderBody(HtmlWriter writer)
        {
            body.RenderControl(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderFoot(HtmlWriter writer)
        {
            foot.RenderControl(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(FlowCellPanelCssName.Form);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupCount"></param>
        /// <returns></returns>
        public static FlowCellPanel CreateForm(int groupCount)
        {
            FlowCellPanel cellPanel = new FlowCellPanel().AddCss(FlowCellPanelCssName.Form).As<FlowCellPanel>();
            cellPanel.GridColumns = GetColumns(groupCount);
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupCount"></param>
        /// <returns></returns>
        public static int[] GetColumns(int groupCount)
        {
            switch (groupCount)
            {
                case 1:
                    return new int[] { 2, 10 };

                case 2:
                    return new int[] { 2, 4, 2, 4 };

                case 3:
                    return new int[] { 1, 3, 1, 3, 1, 3 };

                default:
                    return new int[] {1, 2, 1, 2, 1, 2, 1, 2};
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static FlowCellPanel CreateOneGroupForm()
        {
            FlowCellPanel cellPanel = new FlowCellPanel().AddCss(FlowCellPanelCssName.Form).As<FlowCellPanel>();
            cellPanel.GridColumns = new int[] { 2, 10 };
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static FlowCellPanel CreateTwoGroupForm()
        {
            FlowCellPanel cellPanel = new FlowCellPanel().AddCss(FlowCellPanelCssName.Form).As<FlowCellPanel>();
            cellPanel.GridColumns = new int[] { 2, 4, 2, 4 };
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static FlowCellPanel CreateThreeGroupForm()
        {
            FlowCellPanel cellPanel = new FlowCellPanel().AddCss(FlowCellPanelCssName.Form).As<FlowCellPanel>();
            cellPanel.GridColumns = new int[] { 1, 3, 1, 3, 1, 3 };
            return cellPanel;
        }
    }
}