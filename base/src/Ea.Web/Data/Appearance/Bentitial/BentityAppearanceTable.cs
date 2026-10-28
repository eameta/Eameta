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

using Ea.Data;
using Ea.Data.Filling;
using Ea.Data.Filling.Field;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Meta;
using Ea.Web.Data.Field;
using Ea.Web.Data.Operational;
using Ea.Web.Mold;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 表格外观
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f3126d03-bbf5-4474-85fc-9fd7f2edac33")] //036d12f3f5bb744485fc9fd7f2edac33
    public sealed class BentityAppearanceTable : SecondaryMetaModel
    {
        private BentityAppearance parent;
        private BentityAppearanceTableColumnCollection columns;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityAppearance Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceTableColumnCollection Columns
        {
            get { return columns ??= new BentityAppearanceTableColumnCollection(this); }
        }

        #region 初始化

        /// <summary>
        /// 初始化 - 自动补齐缺失的字段
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            // 补上自上次以来新增的字段
            foreach (Bfield bfield in Parent.Bentity.Fields)
            {
                if (Parent.LatestBfields.Contains(bfield.Name)
                    || Columns.Contains(bfield)
                    || !(bfield is AbstractNativeBfield)
                    || bfield is IdBfield
                    || bfield is IFileBfield)
                {
                    continue;
                }

                if (bfield is AbstractFieldBfield fieldBfield && fieldBfield.EntityField.IsLob)
                {
                    // 排除长数据字段
                    continue;
                }

                Columns.Add(new BentityAppearanceTableBfieldColumn(bfield));
            }

            HashSet<Comb> removed = new HashSet<Comb>();
            foreach (BentityAppearanceTableColumn column in Columns)
            {
                try
                {
                    column.InteralInitialize(runningContext);
                }
                catch
                {
                    // 字段已不存在时，删除对应的外观，修正该错误
                    removed.Add(column.Id);
                }
            }

            // 删除所有不存在的列外观
            foreach (Comb columnId in removed)
            {
                Columns.Remove(columnId);
            }
        }

        #endregion

        #region 加载表格的动态布局

        #region 加载普通列表布局

        /// <summary>
        /// 加载表格的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="includeDetailHyperlink"></param>
        /// <param name="table"></param>
        public void LoadTableDynamicPresence(IRunningContext runningContext, bool designing, bool includeDetailHyperlink, Table table)
        {
            Kernel kernel = runningContext.Kernel;
            string entityName = Parent.EntityName;
            Bentity bentity = Parent.Bentity;

            table.AddCss(TableCssName.Table, TableCssName.TableHover, TableCssName.First);

            LoadColumns(runningContext, designing, table, null);

            // 详情链接
            if (includeDetailHyperlink && bentity.Entity.HasIdField && !Parent.DetailResponderKey.IsEmpty)
            {
                LoadDetailHyperlinkColumn(runningContext, designing, entityName, table, AnchorTarget.None);
                table.FrozenRightColCount = 1;
            }

            LoadTreeOperationColumns(runningContext, designing, table);
        }

        #endregion

        /// <summary>
        /// 加载详情查看列
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="entityName"></param>
        /// <param name="table"></param>
        /// <param name="anchorTarget"></param>
        public void LoadDetailHyperlinkColumn(IRunningContext runningContext, bool designing, string entityName, Table table, AnchorTarget anchorTarget)
        {
            TableColumn detailColumn = new TableColumn();
            // 重要列不支持个性化
            detailColumn.EnableIndividuality = false;
            new TableCell().SetContent(new EnumText(UsualText.Detail)).AddStyle(HtmlStyle.Width, 5).AddCss(TextCssName.TextCenter).AppendTo(detailColumn.Head);
            if (designing)
            {
                EdataHyperlink detailHyperlink = new EdataHyperlink();
                detailHyperlink.EntityName = entityName;
                detailHyperlink.ResponderKey = Parent.DetailResponderKey;
                detailHyperlink.DblclickInvoke = true;
                detailHyperlink.SetContent(new EnumText(UsualText.Detail));
                detailHyperlink.DblclickInvoke = true;
                detailHyperlink.UsualTarget = anchorTarget;
                new TableCell()
                    .AddCss(TextCssName.TextCenter)
                    .Append(detailHyperlink)
                    .AppendTo(detailColumn.Body);
            }
            else
            {
                detailColumn.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        EdataHyperlink detailHyperlink = new EdataHyperlink();
                        detailHyperlink.EntityName = entityName;
                        detailHyperlink.ResponderKey = Parent.DetailResponderKey;
                        detailHyperlink.SetContent(new EnumText(UsualText.Detail));
                        detailHyperlink.DblclickInvoke = true;
                        detailHyperlink.UsualTarget = anchorTarget;
                        new TableCell()
                            .SetGroupIndex(groupIndex)
                            .AddCss(TextCssName.TextCenter)
                            .AppendTo(container)
                            .Append(detailHyperlink);
                    };
            }
            detailColumn.AppendTo(table.Controls);
        }

        #region 加载单选列表页面表格的动态布局

        /// <summary>
        /// 加载单选列表页面表格的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        public void LoadSinglePicker(IRunningContext runningContext, bool designing, Table table)
        {
            table.AddCss(TableCssName.Table, TableCssName.First, TableCssName.TableHover);

            LoadColumns(runningContext, designing, table, null);
        }

        #endregion

        #region 加载多选列表页面表格的动态布局

        /// <summary>
        /// 加载多选列表页面表格的动态布局
        /// 加载多选列表页面表格的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        public void LoadMultiplePicker(IRunningContext runningContext, bool designing, Table table)
        {
            table.AddCss(TableCssName.Table, TableCssName.First, TableCssName.TableHover);

            /*
            TableColumn checkBoxColumn = Control.Create<TableColumn>();
            checkBoxColumn.Head.Add(Control.Create<TableCell>().AddStyle(HtmlStyle.Width, 3));
            if (designing)
            {
                checkBoxColumn.Body.Add(Control.Create<TableCell>(new MultiplePickerCheckBox().SetEnableDefaultCssName(true))
                    .AddStyle(HtmlStyle.TextAlign, HtmlStyleValue.CENTER)
                    .AddStyle(HtmlStyle.Width, 6));
            }
            else
            {
                checkBoxColumn.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        Control.Create<TableCell>()
                            .SetGroupIndex(groupIndex)
                            .AddStyle(HtmlStyle.TextAlign, HtmlStyleValue.CENTER)
                            .AddStyle(HtmlStyle.Width, 6)
                            .AppendTo(container)
                            .Append(new MultiplePickerCheckBox().SetEnableDefaultCssName(true));
                    };
            }
            checkBoxColumn.AppendTo(table.Controls);*/

            LoadColumns(runningContext, designing, table, null);
        }

        #endregion

        #region 加载列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        /// <param name="skipPredict"></param>
        internal void LoadColumns(IRunningContext runningContext, bool designing, Table table, Predicate<BentityAppearanceTableColumn> skipPredict)
        {
            string entityName = Parent.EntityName;
            Bentity bentity = Parent.Bentity;

            // 树形数据特殊处理排在第一位的字段
            HashSet<Bfield> excludes = new HashSet<Bfield>();
            if (bentity.Entity.Tree != null)
            {
                // 特殊处理标志字段
                if (bentity.TokenBfield != null)
                {
                    TableColumn tokenColumn = Control.Create<TableColumn>();
                    tokenColumn.EntityName = entityName;
                    tokenColumn.BfieldName = bentity.TokenBfield.Name;
                    // 此列重要，所以不支持个性化
                    tokenColumn.EnableIndividuality = false;

                    tokenColumn.Head.Add(Control.Create<TableCell>(new BfieldDisplayNameText(entityName, bentity.TokenBfield.Name)));
                    if (designing)
                    {
                        tokenColumn.Body.Add(Control.Create<TableTreeCell>(new BfieldText(entityName, bentity.TokenBfield.Name)));
                    }
                    else
                    {
                        tokenColumn.BodyGroupCreate +=
                            delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                            {
                                Control.Create<TableTreeCell>()
                                    .SetGroupIndex(groupIndex)
                                    .AppendTo(container)
                                    .Append(new BfieldText(entityName, bentity.TokenBfield.Name));
                            };
                    }
                    tokenColumn.AppendTo(table.Controls);

                    excludes.Add(bentity.TokenBfield);
                }

                // 默认排除父节点字段（其它功能字段已默认排除）
                excludes.Add(bentity.TreeParentBfield);

                //
                table.EnableTree = true;
                table.AddCss(TableCssName.TableTree);
            }

            foreach (BentityAppearanceTableColumn listColumn in Columns)
            {
                if (skipPredict != null && skipPredict(listColumn))
                {
                    continue;
                }

                BentityAppearanceTableBfieldColumn bfieldColumn = listColumn as BentityAppearanceTableBfieldColumn;
                if ((bfieldColumn != null && excludes.Contains(bfieldColumn.Bfield)) || bfieldColumn?.Bfield is AbstractLongTextBfield)
                {
                    continue;
                }

                listColumn.LoadDynamicPresence(runningContext, designing, table);
            }
        }

        #endregion

        #region 加载树形数据的若干操作列

        /// <summary>
        /// 加载树形数据的若干操作列
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        private void LoadTreeOperationColumns(IRunningContext runningContext, bool designing, Table table)
        {
            Bentity bentity = Parent.Bentity;
            string entityName = bentity.EntityName;

            if (bentity.Entity.Tree == null)
            {
                return;
            }

            // 排序列
            TableColumn reorderColumn = new TableColumn().AppendTo<TableColumn>(table.Controls);
            new TableCell().SetContent(new EnumText(UsualText.ReorderChildren)).AddStyle(HtmlStyle.Width, 10).AddCss(TextCssName.TextCenter).AppendTo(reorderColumn.Head);
            if (designing)
            {
                TreeChildrenReorderHyperlink reorderHyperlink = new TreeChildrenReorderHyperlink();
                reorderHyperlink.SetUsualTarget(AnchorTarget.Modal)
                            .SetModalSize(ModalSize.NarrowLarge)
                            .SetModalReturnAction(ModalReturnAction.RefreshOpener)
                            .SetContent(new EnumText(UsualText.ReorderChildren));
                reorderHyperlink.EntityName = entityName;
                new TableCell()
                    .AddCss(TextCssName.TextCenter)
                    .Append(reorderHyperlink)
                    .AppendTo(reorderColumn.Body);
            }
            else
            {
                reorderColumn.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        TreeChildrenReorderHyperlink reorderHyperlink = new TreeChildrenReorderHyperlink();
                        reorderHyperlink.SetUsualTarget(AnchorTarget.Modal)
                            .SetModalSize(ModalSize.NarrowLarge)
                            .SetModalReturnAction(ModalReturnAction.RefreshOpener)
                            .SetContent(new EnumText(UsualText.ReorderChildren));
                        reorderHyperlink.EntityName = entityName;
                        new TableCell()
                            .SetGroupIndex(groupIndex)
                            .AddCss(TextCssName.TextCenter)
                            .AppendTo(container)
                            .Append(reorderHyperlink);
                    };
            }

            // 新增子级列
            if (!Parent.AddResponderKey.IsEmpty)
            {
                AddOperation addOperation = BentityOperation.NullSafeGetDefault<AddOperation>(runningContext, entityName);
                if (addOperation != null)
                {
                    TableColumn addChildColumn = new TableColumn().AppendTo<TableColumn>(table.Controls);
                    new TableCell().SetContent(new EnumText(UsualText.AddChild)).AddStyle(HtmlStyle.Width, 10).AddCss(TextCssName.TextCenter).AppendTo(addChildColumn.Head);
                    if (designing)
                    {
                        AddOperationHyperlink addHyperlink = new AddOperationHyperlink();
                        new TableCell()
                            .AddCss(TextCssName.TextCenter)
                            .Append(addHyperlink)
                            .AppendTo(addChildColumn.Body);
                        SetAddHyperlink(runningContext, addOperation, addHyperlink);
                    }
                    else
                    {
                        addChildColumn.BodyGroupCreate +=
                            delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                            {
                                AddOperationHyperlink addHyperlink = new AddOperationHyperlink();
                                new TableCell()
                                    .SetGroupIndex(groupIndex)
                                    .AddCss(TextCssName.TextCenter)
                                    .AppendTo(container)
                                    .Append(addHyperlink);
                                SetAddHyperlink(runningContext, addOperation, addHyperlink);
                                // 注册动态生成的控件，为了能在执行装填时查找到链接上的装填模型
                                // TODO: 提醒，注册运行时模型有风险，考虑如何设计时生成来实现
                                ((Presence)table.ParentModel).Content.EnsureDynamic(addHyperlink);
                            };
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="addOperation"></param>
        /// <param name="addHyperlink"></param>
        private void SetAddHyperlink(IRunningContext runningContext, AddOperation addOperation, AddOperationHyperlink addHyperlink)
        {
            addHyperlink.ResponderKey = Parent.AddResponderKey;
            addHyperlink.OperationId = addOperation.Id;
            addHyperlink.SetUsualTarget(AnchorTarget.Modal)
                .SetModalSize(ModalSize.Large)
                .SetModalReturnAction(ModalReturnAction.RefreshOpener)
                .SetContent(new EnumText(UsualText.AddChild))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineInfo, BtnCssName.BtnInline);

            DataResource dataResource = addHyperlink.DataResource;
            DataItemResource dataResourceItem;
            if (!dataResource.Items.TryGet(typeof(Edata), String.Empty, out dataResourceItem))
            {
                return;
            }

            AddOperationHyperlinkPrefilling filling = new AddOperationHyperlinkPrefilling();
            // 装填当前数据的主键字段到目标表的上级节点字段
            BfieldToBfieldFillingItem fillingItem = new BfieldToBfieldFillingItem() { Id = Comb.NewComb() };
            fillingItem.SourceSourcePrefix = dataResourceItem.GlobalName;
            fillingItem.SourceBfieldName = Parent.Bentity.IdBfield.Name;
            fillingItem.TargetBfieldName = Parent.Bentity.TreeParentBfield.Name;
            fillingItem.BfieldFillingId = Util.GetTypeFixedId(typeof(IdBfieldToSiciteBfield));
            filling.Items.Add(fillingItem);
            addHyperlink.Prefilling = filling;
            addHyperlink.FillingImmediately = true;
        }

        #endregion

        #region 加载动态表格列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        /// <param name="skipPredict"></param>
        internal void LoadDynamicTableColumns(IRunningContext runningContext, bool designing, DynamicTable table, Predicate<BentityAppearanceTableColumn> skipPredict)
        {
            string entityName = Parent.EntityName;
            Bentity bentity = Parent.Bentity;

            HashSet<Bfield> excludes = new HashSet<Bfield>();
            if (bentity.IsChild)
            {
                excludes.Add(bentity.ParentBfield);
            }

            foreach (BentityAppearanceTableColumn listColumn in Columns)
            {
                if (skipPredict != null && skipPredict(listColumn))
                {
                    continue;
                }

                BentityAppearanceTableBfieldColumn bfieldColumn = listColumn as BentityAppearanceTableBfieldColumn;
                if ((bfieldColumn != null && excludes.Contains(bfieldColumn.Bfield))
                    || bfieldColumn?.Bfield is AbstractLongTextBfield
                    || bfieldColumn?.Bfield is IAutoBfield)
                {
                    continue;
                }

                listColumn.LoadDynamicPresence(runningContext, designing, table);
            }
        }

        #endregion

        #endregion

        #region 元模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityAppearance.DefaultTable));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public BentityAppearanceTable Clone(Kernel kernel)
        {
            BentityAppearanceTable clone = XmlUtil.Clone(kernel, this);
            clone.Columns.Clear();

            foreach(BentityAppearanceTableColumn column in Columns)
            {
                BentityAppearanceTableColumn columnClone = XmlUtil.Clone(kernel, column);
                columnClone.Id = Comb.NewComb();
                clone.Columns.Add(columnClone);
            }

            return clone;
        }
    }
}
