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
    /// 一维单元格面板（仅能向一个方向扩展）
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b9d77403-b6fd-49ba-88a5-b501354f945c")] //0374d7b9fdb6ba4988a5b501354f945c
    public class OneDimCellPanel : AbstractHtmlContainerElementControl
    {
        private readonly OneDimCellContainer head;
        private readonly OneDimCellContainer body;
        private readonly OneDimCellContainer foot;

        private int columnCount = 1;

        /// <summary>
        /// 浮动单元格面板
        /// </summary>
        public OneDimCellPanel()
            : base(HtmlTag.Div)
        {
            Controls.Add(head = new OneDimCellContainer(HtmlTablePart.Head));
            Controls.Add(body = new OneDimCellContainer(HtmlTablePart.Body));
            Controls.Add(foot = new OneDimCellContainer(HtmlTablePart.Foot));
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(OneDimCell), true)]
        public ControlCollection Head
        {
            get { return head.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(OneDimCell), true)]
        public ControlCollection Body
        {
            get { return body.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public OneDimCell CreateBody(params Control[] children)
        {
            OneDimCell cell = new OneDimCell();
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
        public OneDimCell CreateFormTitle(params Control[] children)
        {
            OneDimCell cell = CreateBody(children).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cell.CssName.Add(OneDimCellCssName.Title);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public OneDimCell CreateFormTitle(string text)
        {
            OneDimCell cell = CreateBody(new HtmlText(text)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cell.CssName.Add(OneDimCellCssName.Title);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public OneDimCell CreateFormTitleTop(params Control[] children)
        {
            OneDimCell cell = CreateBody(children).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cell.CssName.Add(OneDimCellCssName.Title, OneDimCellCssName.TitleTop);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public OneDimCell CreateFormTitleTop(string text)
        {
            OneDimCell cell = CreateBody(new HtmlText(text)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cell.CssName.Add(OneDimCellCssName.Title, OneDimCellCssName.TitleTop);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public OneDimCell CreateFormGroup(string text)
        {
            OneDimCell cell = CreateBody(new HtmlText(text));
            cell.Colspan = GetFulllineColspan();
            cell.CssName.Add(OneDimCellCssName.Group);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public OneDimCell CreateFormGroup(params Control[] children)
        {
            OneDimCell cell = CreateBody(children);
            cell.Colspan = GetFulllineColspan();
            cell.CssName.Add(OneDimCellCssName.Group);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private int GetFulllineColspan()
        {
            if (GridColumns != null)
            {
                return GridColumns.Length;
            }
            return 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public OneDimCell CreateFormContent(params Control[] children)
        {
            OneDimCell cell = CreateBody(children);
            cell.CssName.Add(OneDimCellCssName.Content);
            return cell;
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(typeof(OneDimCell), true)]
        public ControlCollection Foot
        {
            get { return foot.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Columns
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            // 
            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".eaOneDimCellPanel();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            columnCount = GridColumns != null ? GridColumns.Length : (string.IsNullOrEmpty(Columns) ? 1 : Columns.Split(',').Length);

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
            CssName.Add(OneDimCellPanelCssName.Form);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupCount"></param>
        /// <returns></returns>
        public static OneDimCellPanel CreateForm(int groupCount)
        {
            OneDimCellPanel cellPanel = new OneDimCellPanel().AddCss(OneDimCellPanelCssName.Form).As<OneDimCellPanel>();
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
        /// <param name="groupCount"></param>
        /// <returns></returns>
        public static OneDimCellPanel CreateGroupForm(int groupCount)
        {
            OneDimCellPanel cellPanel = new OneDimCellPanel().AddCss(OneDimCellPanelCssName.Form).As<OneDimCellPanel>();
            cellPanel.GridColumns = GetColumns(groupCount);
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static OneDimCellPanel CreateOneGroupForm()
        {
            OneDimCellPanel cellPanel = new OneDimCellPanel().AddCss(OneDimCellPanelCssName.Form).As<OneDimCellPanel>();
            cellPanel.GridColumns = new int[] { 2, 10 };
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static OneDimCellPanel CreateTwoGroupForm()
        {
            OneDimCellPanel cellPanel = new OneDimCellPanel().AddCss(OneDimCellPanelCssName.Form).As<OneDimCellPanel>();
            cellPanel.GridColumns = new int[] { 2, 4, 2, 4 };
            return cellPanel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static OneDimCellPanel CreateThreeGroupForm()
        {
            OneDimCellPanel cellPanel = new OneDimCellPanel().AddCss(OneDimCellPanelCssName.Form).As<OneDimCellPanel>();
            cellPanel.GridColumns = new int[] { 1, 3, 1, 3, 1, 3 };
            return cellPanel;
        }
    }
}