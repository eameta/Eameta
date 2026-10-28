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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Meta;
using Ea.UI;
using Ea.Web.Data.Field;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 表列表外观字段
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("49136d03-d6fd-413c-9fa9-b129ecf7fce7")] //036d1349fdd63c419fa9b129ecf7fce7
    public sealed class BentityAppearanceTableBfieldColumn : BentityAppearanceTableColumn
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceTableBfieldColumn()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal BentityAppearanceTableBfieldColumn(Bfield bfield)
        {
            Bfield = bfield;
            BfieldName = bfield.Name;
            Id = Comb.NewComb();
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bfield Bfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override TextAlign GetTextAlign()
        {
            TextAlign textAlign = base.GetTextAlign();
            return textAlign == TextAlign.Auto ? Bfield.GetTextAlign() : TextAlign;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetHeadText(IRunningContext runningContext)
        {
            return Bfield != null ? (Bfield.DisplayName.Get(runningContext) ?? BfieldName) : BfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetContentText(IRunningContext runningContext)
        {
            return Bfield != null ? Bfield.GetSampleText(runningContext) : BfieldName;
        }

        /// <summary>
        /// 直接指定自定义控件，用来取代查看控件
        /// </summary>
        public SnippetPresenceKey ViewPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Bfield != null ? Bfield.GetDesigningDisplayName(runningContext) : BfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            Bfield = Parent.Parent.Bentity.Get(BfieldName);

            // 查看控件
            ControlCreationOptions viewCreationOptions = new ControlCreationOptions(new HtmlDiv(), null);
            viewCreationOptions.Bfield = Bfield;
            if (ControlAnatomy.TryCreateBfield(runningContext, viewCreationOptions, out Control viewControl, DataControlTargets.View))
            {
                SetViewDefaultControlType(runningContext.Kernel, viewControl.GetType());
            }

            // 动态编辑列
            ControlCreationOptions dynamicTableColumnCreationOptions = new ControlCreationOptions(new ChildBfieldDynamicTable(), null);
            dynamicTableColumnCreationOptions.Bfield = Bfield;
            if (ControlAnatomy.TryCreateBfield(runningContext, dynamicTableColumnCreationOptions, out Control dynamicTableColumn, DataControlTargets.Edit))
            {
                DynamicTableColumnType = dynamicTableColumn.GetType();
            }
        }

        #region 加载布局

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        protected override void LoadDynamicPresenceImpl(IRunningContext runningContext, bool designing, Table table)
        {
            string entityName = Parent.Parent.EntityName;

            ControlCreationOptions creationOptions = new ControlCreationOptions(new TableCell(), null);
            creationOptions.Bfield = Bfield;
            Type controlType = null;

            if (ViewPresenceKey == null && (controlType = GetViewControlType()) == null)
            {
                return;
            }

            TableColumn column = new TableColumn();
            column.EntityName = entityName;
            column.BfieldName = BfieldName;
            // 固化DesignId，便于实现表格个性化配置
            column.DesignId = Id;

            // 表头
            BfieldOrderToggler orderToggler = new BfieldOrderToggler()
                {
                    EntityName = entityName,
                    BfieldName = BfieldName
                }
                .AddCss(OrderTogglerCssName.Normal)
                .As<BfieldOrderToggler>();

            new BfieldDisplayNameText() { EntityName = entityName, BfieldName = BfieldName }
                .AppendTo(orderToggler.Controls);

            CreateCell(runningContext)
                .SetStyleWidthRem(Width)
                .Append(orderToggler)
                .AppendTo(column.Head);

            // 表体
            if (designing)
            {
                // 设计时
                CreateContentCell(runningContext, controlType, -1, column.Body);
            }
            else
            {
                // 运行时
                column.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        CreateContentCell(runningContext, controlType, groupIndex, container);
                    };
            }

            column.AppendTo(table.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlType"></param>
        /// <param name="groupIndex"></param>
        /// <param name="container"></param>
        private void CreateContentCell(IRunningContext runningContext, Type controlType, int groupIndex, ControlCollection container)
        {
            TableCell tableCell = CreateCell(runningContext).SetGroupIndex(groupIndex).AppendTo<TableCell>(container);

            if (ViewPresenceKey != null)
            {
                // 有自定义控件时，优先使用自定义控件
                SnippetPresence snippetPresence = (SnippetPresence)ViewPresenceKey.Get(runningContext);
                Control root = snippetPresence.CreateRoot(runningContext);
                root.ReferencingPresenceKey = ViewPresenceKey;
                root.DataResourceMapping.Items.Add(new DataItemResourceMapping() { Id = Comb.NewComb(), MappedType = typeof(Edata) });
                tableCell.Append(root);
                return;
            }

            Control control = runningContext.Kernel.CreateInstance<Control>(controlType);

            if (control is IBfieldControl bfieldControl)
            {
                bfieldControl.EntityName = Bfield.Parent.EntityName;
                bfieldControl.BfieldName = BfieldName;
            }

            if (control is IInlinable inlinable)
            {
                inlinable.Inline = true;
            }

            control.Initialize4NewDesigning(runningContext);

            tableCell.Append(control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        /// <param name="bfield"></param>
        public static void AddColumn(IRunningContext runningContext, bool designing, Table table, Bfield bfield)
        {
            string entityName = bfield.Parent.EntityName;

            ControlCreationOptions creationOptions = new ControlCreationOptions(new TableCell(), null);
            creationOptions.Bfield = bfield;

            Type controlType;
            if (ControlAnatomy.TryCreateBfield(runningContext, creationOptions, out Control contentControl, DataControlTargets.View))
            {
                controlType = contentControl.GetType();
            }
            else
            {
                return;
            }

            TableColumn column = new TableColumn();
            column.EntityName = entityName;
            column.BfieldName = bfield.Name;

            // 表头
            BfieldOrderToggler orderToggler = new BfieldOrderToggler()
            {
                EntityName = entityName,
                BfieldName = bfield.Name
            }
                .AddCss(OrderTogglerCssName.Normal)
                .As<BfieldOrderToggler>();

            new BfieldDisplayNameText() { EntityName = entityName, BfieldName = bfield.Name }
                .AppendTo(orderToggler.Controls);

            new TableCell()
                .SetTextAlign(bfield.GetTextAlign())
                .Append(orderToggler)
                .AppendTo(column.Head);

            // 表体
            if (designing)
            {
                // 设计时
                CreateContentCell(runningContext, controlType, bfield, -1, column.Body);
            }
            else
            {
                // 运行时
                column.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        CreateContentCell(runningContext, controlType, bfield, groupIndex, container);
                    };
            }

            column.AppendTo(table.Controls);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlType"></param>
        /// <param name="bfield"></param>
        /// <param name="groupIndex"></param>
        /// <param name="container"></param>
        private static void CreateContentCell(IRunningContext runningContext, Type controlType, Bfield bfield, int groupIndex, ControlCollection container)
        {
            TableCell tableCell = new TableCell().SetGroupIndex(groupIndex).SetTextAlign(bfield.GetTextAlign()).AppendTo<TableCell>(container);

            Control control = runningContext.Kernel.CreateInstance<Control>(controlType);

            if (control is IBfieldControl bfieldControl)
            {
                bfieldControl.EntityName = bfield.Parent.EntityName;
                bfieldControl.BfieldName = bfield.Name;
            }

            if (control is IInlinable inlinable)
            {
                inlinable.Inline = true;
            }

            tableCell.Append(control);
        }

        #endregion

        /// <summary>
        /// 加载布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        protected override void LoadDynamicPresenceImpl(IRunningContext runningContext, bool designing, DynamicTable table)
        {
            if (DynamicTableColumnType == null)
            {
                return;
            }

            DynamicTableColumn column = (DynamicTableColumn)runningContext.Kernel.CreateInstance(DynamicTableColumnType);
            if (column is DynamicTableBfieldColumn bfieldColumn)
            {
                bfieldColumn.EntityName = Parent.Parent.EntityName;
                bfieldColumn.BfieldName = BfieldName;
            }
            table.Controls.Add(column);
        }
    }
}