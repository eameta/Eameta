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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Individual;
using Ea.Json;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI.Presentation.Dynamic;
using Ea.Xml;
using Markdig.Extensions.Tables;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Table)]
    [ControlTag(ControlTag.Repeatable)]
    [Children(typeof (TableColumn), true)]
    [GuidAttribute("46d77403-47fa-4fe7-9c1b-26c56e5e32f5")] //0374d746fa47e74f9c1b26c56e5e32f5
    public sealed class Table : AbstractHtmlContainerElementControl
    {
        private const string ROW_COUNTER_CLASS = "row-counter";
        private const string ROW_CHECKBOX_CLASS = "row-checkbox";
        private const string ROW_RADIO_CLASS = "row-radio";

        private int latestPostBackGroupCount = -1;
        private TableIndividuality individuality;
        private bool individualityInitialized;
        private bool individualityEntryEnable;
        private List<TableColumn> renderedColumns;
        private bool? enableRowCheckbox;
        private bool? enableRowRadio;
        private bool? enableRowCounter;

        /// <summary>
        /// 
        /// </summary>
        public Table() : base(HtmlTag.Table)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool HeadIsHidden
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool BodyIsHidden { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool FootIsHidden { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableHighlight { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool FrozenEnable { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int FrozenLeftColCount { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int FrozenRightColCount { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool FrozenFootEnable { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool WidthsAdjustmentEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 响应式
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Responsive
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        private TableIndividuality Individuality
        {
            get
            {
                if (individuality == null && !IsDesigningControl && DesignIdIsAssigned && !individualityInitialized && HasRunningContext())
                {
                    individualityInitialized = true;
                    if (!TableIndividuality.TryGet(RunningContext, this, out individuality))
                    {
                        // 没有个人设置时回退到全局设置
                        TableIndividuality.TryGetGlobal(RunningContext, this, out individuality);
                    }
                }
                return individuality;
            }
        }

        /// <summary>
        /// 启用选择列
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableRowChoice
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkbox"></param>
        /// <param name="radio"></param>
        /// <returns>是否存在选择列（单选或多选）</returns>
        private bool GetEnableRowChoice(out bool checkbox, out bool radio)
        {
            if (enableRowCheckbox.HasValue && enableRowRadio.HasValue)
            {
                checkbox = enableRowCheckbox.Value;
                radio = enableRowRadio.Value;
                return checkbox || radio;
            }

            if (EnableRowChoice)
            {
                if (!IsDesigningControl)
                {
                    if (DataContext.Contains<BatchChoice>())
                    {
                        BatchChoice batchChoice = DataContext.Get<BatchChoice>();
                        checkbox = batchChoice.Multiple;
                        radio = !checkbox;
                        return CacheEnableRowChoice(checkbox, radio);
                    }
                }
            }

            checkbox = false;
            radio = false;
            return CacheEnableRowChoice(checkbox, radio);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkbox"></param>
        /// <param name="radio"></param>
        /// <returns></returns>
        private bool CacheEnableRowChoice(bool checkbox, bool radio)
        {
            enableRowCheckbox = checkbox;
            enableRowRadio = radio;
            return checkbox || radio;
        }

        /// <summary>
        /// 启用行号列
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableRowCounter
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool GetEnableRowCounter()
        {
            if (enableRowCounter == null)
            {
                enableRowCounter = EnableRowCounter;
            }
            return enableRowCounter.Value;
        }

        /// <summary>
        /// 启用树形表功能
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EnableTree
        {
            get;
            set;
        }

        #region 分组数据组数量

        /// <summary>
        /// 获取最近一次回发的分组数据组数量
        /// </summary>
        /// <returns></returns>
        internal int GetLatestPostBackGroupCount()
        {
            if (latestPostBackGroupCount >= 0)
            {
                return latestPostBackGroupCount;
            }

            try
            {
                latestPostBackGroupCount = Request.Form.Get<int>(UniqueId);
            }
            catch
            {
                latestPostBackGroupCount = 0;
            }
            return latestPostBackGroupCount;
        }

        /// <summary>
        /// 获取表体数据组数量（由上下文绑定获得）
        /// </summary>
        internal int BodyRowGroupCount
        {
            get;
            private set;
        }

        #endregion

        #region PreRender

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            ColOffset = GetColOffset(GetEnableRowChoice(out _, out _), GetEnableRowCounter());

            base.PreRender();

            BodyRowGroupCount = DataContext.CountMulti();

            // 注意：不能在 PreRender 中构建 RenderedColumns。
            // 部分页面（如 BentityList）的表格列是在渲染阶段由父控件创建子控件时加入的，
            // 此处 Controls 可能尚未包含列，提前构建会缓存空列集，导致表格渲染为空。
            int columnCount = Controls.Count;

            if (FrozenEnable)
            {
                // 设计时不使用表格个性化设置
                TableIndividuality currentIndividuality = IsDesigningControl ? null : Individuality;

                int frozenLeftColCount = currentIndividuality?.FrozenLeftColCount ?? FrozenLeftColCount;
                int frozenRightColCount = currentIndividuality?.FrozenRightColCount ?? FrozenRightColCount;
                if (columnCount > 0)
                {
                    TableIndividuality.ClampFrozenColCounts(columnCount, ref frozenLeftColCount, ref frozenRightColCount);
                }

                AddAttribute("ea-frozen", Plain.Serialize(FrozenEnable));
                AddAttribute("ea-frozen-left", Plain.Serialize(frozenLeftColCount + ColOffset));
                AddAttribute("ea-frozen-right", Plain.Serialize(frozenRightColCount));
                // FrozenFootEnable 已从个性化设置中移除，表脚冻结始终使用表格设计值
                AddAttribute("ea-frozen-foot", Plain.Serialize(FrozenFootEnable));
            }

            if (!IsDesigningControl && WidthsAdjustmentEnable && DesignIdIsAssigned && (!Principal.Current.Identity.UserKey.IsEmpty || Principal.Current.Identity.IsAuthenticated))
            {
                AddAttribute("ea-widths-adjustment", TableIndividualityColWidthsSet.GetUrlBuilder(RunningContext, this).ToAbsoluteUrl(RunningContext, Request));
            }

            if (IsIndividualityEntryEnable())
            {
                individualityEntryEnable = true;
                AddAttribute("ea-individuality", TableIndividualitySettings.GetUrlBuilder(RunningContext, this).ToAbsoluteUrl(RunningContext, Request));
            }
        }

        /// <summary>
        /// 是否允许进入表格个性化设置
        /// </summary>
        /// <returns></returns>
        private bool IsIndividualityEntryEnable()
        {
            if (IsDesigningControl || !DesignIdIsAssigned)
            {
                return false;
            }

            Principal principal = Principal.Current;
            if (principal.Identity.UserKey.IsEmpty && !principal.Identity.IsAuthenticated)
            {
                return false;
            }

            foreach (Control control in Controls)
            {
                if (control is TableColumn column && TableIndividuality.IsIndividualizable(column))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 补充设置个性化入口（用于列在 PreRender 之后才创建的情况）
        /// </summary>
        private void EnsureIndividualityEntry()
        {
            if (individualityEntryEnable || !IsIndividualityEntryEnable())
            {
                return;
            }

            individualityEntryEnable = true;
            AddAttribute("ea-individuality", TableIndividualitySettings.GetUrlBuilder(RunningContext, this).ToAbsoluteUrl(RunningContext, Request));
        }

        #endregion

        /// <summary>
        /// 列偏移，动态赋值，供表格控件计算colspan时作为参考
        /// </summary>
        internal int ColOffset
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enableRowCheckbox"></param>
        /// <param name="enableRowCounter"></param>
        /// <returns></returns>
        private static int GetColOffset(bool enableRowCheckbox, bool enableRowCounter)
        {
            return (enableRowCheckbox ? 1 : 0) + (enableRowCounter ? 1 : 0);
        }

        /// <summary>
        /// 按个性化设置计算实际呈现的列
        /// </summary>
        private List<TableColumn> RenderedColumns
        {
            get { return renderedColumns ??= BuildRenderedColumns(); }
        }

        /// <summary>
        /// 按个性化设置过滤、排序实际呈现的列。
        /// 始终以当前实际存在的列（Table.Controls）为准，已删除列的记录会被忽略。
        /// </summary>
        /// <returns></returns>
        private List<TableColumn> BuildRenderedColumns()
        {
            List<TableColumn> candidates = new List<TableColumn>(Controls.Count);
            foreach (TableColumn column in Controls)
            {
                column.EnsureVisible();
                if (column.Visible)
                {
                    candidates.Add(column);
                }
            }

            TableIndividuality currentIndividuality = IsDesigningControl ? null : Individuality;
            if (currentIndividuality == null)
            {
                return candidates;
            }

            // 可个性化列（以实际存在的列为准）
            Dictionary<Comb, TableColumn> individualizables = new Dictionary<Comb, TableColumn>();
            foreach (TableColumn column in candidates)
            {
                if (TableIndividuality.IsIndividualizable(column) && !individualizables.ContainsKey(column.DesignId))
                {
                    individualizables.Add(column.DesignId, column);
                }
            }

            // 个性化记录中的显示顺序；指向已删除列或不可见列的记录直接跳过
            List<TableColumn> ordered = new List<TableColumn>(individualizables.Count);
            HashSet<Comb> used = new HashSet<Comb>();
            foreach (TableIndividualityColumn record in currentIndividuality.Columns)
            {
                if (!record.Visible)
                {
                    continue;
                }

                if (!individualizables.TryGetValue(record.DesignId, out TableColumn column))
                {
                    continue;
                }

                if (used.Add(record.DesignId))
                {
                    ordered.Add(column);
                }
            }

            // 没有记录的新列默认显示，按原顺序追加
            foreach (TableColumn column in candidates)
            {
                if (!individualizables.ContainsKey(column.DesignId))
                {
                    continue;
                }

                // 已有记录的列（包括明确隐藏的列）不再按默认可见处理
                if (currentIndividuality.Columns.Contains(column.DesignId))
                {
                    continue;
                }

                if (used.Add(column.DesignId))
                {
                    ordered.Add(column);
                }
            }

            // 记录中的可见列全部失效（被删除/被隐藏）时，回退为全部可个性化列显示
            if (ordered.Count == 0)
            {
                foreach (TableColumn column in candidates)
                {
                    if (individualizables.ContainsKey(column.DesignId))
                    {
                        ordered.Add(column);
                    }
                }
            }

            // 合并：固定列保持原位置，可个性化列按个性化顺序填充原位置
            List<TableColumn> result = new List<TableColumn>(candidates.Count);
            int orderedIndex = 0;
            foreach (TableColumn column in candidates)
            {
                if (!individualizables.ContainsKey(column.DesignId))
                {
                    result.Add(column);
                }
                else if (orderedIndex < ordered.Count)
                {
                    result.Add(ordered[orderedIndex++]);
                }
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // 获取所有可见列
            List<TableColumn> columns = RenderedColumns;

            GetEnableRowChoice(out bool enableRowCheckbox, out bool enableRowRadio);
            bool enableRowCounter = GetEnableRowCounter();

            // 没有任何列时，呈现友好的表格样式
            if (columns.Count == 0)
            {
                if (!HeadIsHidden)
                {
                    writer.RenderBeginTag(HtmlTag.Thead);
                    writer.RenderBeginTag(HtmlTag.Tr);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.Write("&nbsp;");
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                }
                if (!BodyIsHidden)
                {
                    writer.RenderBeginTag(HtmlTag.Tbody);
                    writer.RenderBeginTag(HtmlTag.Tr);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.Write("&nbsp;");
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                }
                if (!FootIsHidden)
                {
                    writer.RenderBeginTag(HtmlTag.Tfoot);
                    writer.RenderBeginTag(HtmlTag.Tr);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.Write("&nbsp;");
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                    writer.RenderEndTag();
                }
                return;
            }

            string choiceInputName = null;
            if (!IsDesigningControl && (enableRowCheckbox || enableRowRadio) && DataContext.Contains<BatchChoice>())
            {
                choiceInputName = DataContext.Get<BatchChoice>().CheckboxName;
            }
            RenderBody(writer, columns, enableRowCheckbox, enableRowRadio, choiceInputName, enableRowCounter);
            RenderHead(writer, columns, enableRowCheckbox, enableRowRadio, enableRowCounter);
            RenderFoot(writer, columns, enableRowCheckbox, enableRowRadio, enableRowCounter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            // 动态创建表格时，列可能在 PreRender 之后才加入（如 BentityList），
            // 此处再补一次个性化入口判断。
            EnsureIndividualityEntry();

            if (Responsive)
            {
                writer.AddAttribute(HtmlAttribute.Class, "table-responsive");
                writer.RenderBeginTag(HtmlTag.Div);
            }

            try
            {
                base.Render(writer);

                if (IsDesigningControl)
                {
                    return;
                }

                // 行数
                writer.RenderInputHidden(UniqueId, Plain.Serialize(BodyRowGroupCount));

                JsonObject options = new JsonObject();

                if (DataContext.Contains<BatchChoice>())
                {
                    BatchChoice edataChoice = DataContext.Get<BatchChoice>();
                    if (edataChoice.Multiple)
                    {
                        options.Add("BatchChoice", new JsonObject()
                            .AddValue(nameof(BatchChoice.CheckboxName), edataChoice.CheckboxName)
                            .AddValue(nameof(BatchChoice.InputClientId), edataChoice.InputClientId)
                            .AddValue(nameof(BatchChoice.InputUniqueId), edataChoice.InputUniqueId)
                            .AddValue("ClassName", ROW_CHECKBOX_CLASS));
                    }
                }

                // 注册脚本
                JavascriptBuilder javascriptBuilder = new JavascriptBuilder()
                    .JQuery(this)
                    .Append(".tableEa(").Append(options).Append(")");
                if (DesignIdIsAssigned)
                {
                    javascriptBuilder.Append(".tableAdjustment()");
                }
                if (FrozenEnable)
                {
                    javascriptBuilder.Append(".tableFrozen()");
                }
                if (individualityEntryEnable)
                {
                    javascriptBuilder.Append(".tableIndividuality()");
                }
                if (EnableTree)
                {
                    javascriptBuilder.Append(".tableTree()");
                }

                Script.RegisterAfterJs(javascriptBuilder.Append(";"));
            }
            finally
            {
                if (Responsive)
                {
                    writer.RenderEndTag();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            if (Responsive)
            {
                writer.AddAttribute(HtmlAttribute.Class, "table-responsive");
                writer.RenderBeginTag(HtmlTag.Div);
            }

            try
            {
                base.RenderOnDesigning(writer);
            }
            finally
            {
                if (Responsive)
                {
                    writer.RenderEndTag();
                }
            }
        }

        #region 呈现表格头

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="columns"></param>
        /// <param name="enableRowCheckbox"></param>
        /// <param name="enableRowRadio"></param>
        /// <param name="enableRowCounter"></param>
        private void RenderHead(HtmlWriter writer, List<TableColumn> columns, bool enableRowCheckbox, bool enableRowRadio, bool enableRowCounter)
        {
            // 隐藏表头时不呈现；表头没有任何格子时也不呈现。
            if (HeadIsHidden || !HasAnyHeadCell(columns))
            {
                return;
            }

            //
            bool hasUnrenderCell;
            int rowIndex = 0;
            GridCellAllocator allocator = new GridCellAllocator(columns.Count, columns);
            writer.RenderBeginTag(HtmlTag.Thead);
            do
            {
                // 呈现一行
                writer.RenderBeginTag(HtmlTag.Tr);

                // 呈现多选列
                if (enableRowCheckbox)
                {
                    writer.AddAttribute(HtmlAttribute.Class, ROW_CHECKBOX_CLASS);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.RenderEndTag();
                }
                else if (enableRowRadio)
                {
                    // 呈现单选列
                    writer.AddAttribute(HtmlAttribute.Class, ROW_RADIO_CLASS);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.RenderEndTag();
                }

                // 呈现行号列
                if (enableRowCounter)
                {
                    writer.AddAttribute(HtmlAttribute.Class, ROW_COUNTER_CLASS);
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.RenderEndTag();
                }

                //
                int columnGroupIndex = 0;
                hasUnrenderCell = false;
                foreach (TableColumn column in columns)
                {
                    if (Individuality != null && column.DesignIdIsAssigned)
                    {
                        TableIndividualityColumn tic;
                        if (Individuality.Columns.TryGet(column.DesignId, out tic) && tic.Width > 0)
                        {
                            writer.AddStyleAttribute("width", $"{tic.Width}px");
                        }
                    }
                    if (column.RenderHead(writer, allocator, rowIndex, columnGroupIndex++))
                    {
                        hasUnrenderCell = true;
                    }
                }

                // </tr>
                writer.RenderEndTag();

                rowIndex++;
            } while (hasUnrenderCell);
            // </thead>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columns"></param>
        /// <returns></returns>
        private static bool HasAnyHeadCell(IEnumerable<TableColumn> columns)
        {
            foreach (TableColumn column in columns)
            {
                if (column.Head.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 呈现表体

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="columns"></param>
        /// <param name="enableRowCheckbox"></param>
        /// <param name="enableRowRadio"></param>
        /// <param name="choiceInputName"></param>
        /// <param name="enableRowCounter"></param>
        private void RenderBody(HtmlWriter writer, List<TableColumn> columns, bool enableRowCheckbox, bool enableRowRadio, string choiceInputName, bool enableRowCounter)
        {
            // 隐藏表体时不呈现；表体没有任何格子时也不呈现。
            if (BodyIsHidden)
            {
                // 不呈现表体
                return;
            }

            if (!HasAnyBodyCell(columns))
            {
                // 呈现空表体
                writer.AddAttribute(HtmlAttribute.Class, "empty");
                writer.RenderBeginTag(HtmlTag.Tbody);

                writer.AddAttribute(HtmlAttribute.Colspan, (columns.Count + GetColOffset(enableRowCheckbox||enableRowRadio, enableRowCounter)).ToString());
                writer.RenderBeginTag(HtmlTag.Td);
                writer.RenderEndTag();

                // </tr>
                writer.RenderEndTag();
                return;
            }

            //
            writer.RenderBeginTag(HtmlTag.Tbody);

            if (IsDesigningControl)
            {
                // 设计时
                bool hasUnrenderCell;
                int rowIndex = 0;
                GridCellAllocator allocator = new GridCellAllocator(columns.Count, columns);
                do
                {
                    // 呈现一行
                    TableRow tr = Rows.EnsureRow(rowIndex);

                    tr.AddAll(RunningContext, this, writer);
                    writer.RenderBeginTag(HtmlTag.Tr);

                    // 呈现多选列
                    if (enableRowCheckbox)
                    {
                        writer.AddAttribute(HtmlAttribute.Class, ROW_CHECKBOX_CLASS);
                        writer.RenderBeginTag(HtmlTag.Td);

                        // <input type="checkbox" />
                        writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.CHECKBOX);
                        writer.RenderBeginTag(HtmlTag.Input);
                        writer.RenderEndTag();

                        writer.RenderEndTag();
                    }
                    else if (enableRowRadio)
                    {
                        // 呈现单选列
                        writer.AddAttribute(HtmlAttribute.Class, ROW_RADIO_CLASS);
                        writer.RenderBeginTag(HtmlTag.Td);

                        // <input type="radio" />
                        writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.RADIO);
                        writer.RenderBeginTag(HtmlTag.Input);
                        writer.RenderEndTag();

                        writer.RenderEndTag();
                    }

                    // 行号列
                    if (enableRowCounter)
                    {
                        writer.AddAttribute(HtmlAttribute.Class, ROW_COUNTER_CLASS);
                        writer.RenderBeginTag(HtmlTag.Td);
                        writer.Write("1");
                        writer.RenderEndTag();
                    }

                    //
                    int columnGroupIndex = 0;
                    hasUnrenderCell = false;
                    foreach (TableColumn column in columns)
                    {
                        if (column.RenderBody(writer, allocator, rowIndex, columnGroupIndex++))
                        {
                            hasUnrenderCell = true;
                        }
                    }

                    // </tr>
                    writer.RenderEndTag();

                    rowIndex++;
                } while (hasUnrenderCell);
            }
            else
            {
                // 运行时
                int multiCount = DataContext.CountMulti();
                for(int dataIndex = 0; dataIndex < multiCount; dataIndex++)
                {
                    // 呈现行（可能有多行）
                    TableRow tr = Rows.EnsureRow(dataIndex);

                    int indexInData = 0;
                    Edata batchChoiceData = null;
                    if (enableRowCheckbox || enableRowRadio)
                    {
                        DataContext rowDataContext = new DataContext(new DataResource(Comb.Empty, DataResource, DataResourceCreatingType.InheritFlatten), DataContext, Comb.Empty, dataIndex);
                        if (rowDataContext.Contains<Edata>())
                        {
                            batchChoiceData = rowDataContext.Get<Edata>();
                        }
                    }

                    bool continueInData;
                    bool rowCheckboxRendered = false, rowRadioRendered = false, rowCounterRendered = false;
                    do
                    {
                        tr.AddAll(RunningContext, this, writer);
                        if (batchChoiceData != null)
                        {
                            writer.AddAttribute(HtmlAttribute.DataKey, batchChoiceData.DataKey.ToString());
                            writer.AddAttribute("data-token", batchChoiceData.GetToken(Kernel));
                        }
                        writer.RenderBeginTag(HtmlTag.Tr);

                        // 呈现选择列
                        if (enableRowCheckbox && !rowCheckboxRendered)
                        {
                            writer.AddAttribute(HtmlAttribute.Class, ROW_CHECKBOX_CLASS);
                            writer.RenderBeginTag(HtmlTag.Td);

                            // <input type="checkbox" />
                            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.CHECKBOX);
                            writer.AddAttribute(HtmlAttribute.Name, choiceInputName);
                            writer.RenderBeginTag(HtmlTag.Input);
                            writer.RenderEndTag();

                            writer.RenderEndTag();
                            rowCheckboxRendered = true;
                        }
                        else if (enableRowRadio && !rowRadioRendered)
                        {
                            writer.AddAttribute(HtmlAttribute.Class, ROW_RADIO_CLASS);
                            writer.RenderBeginTag(HtmlTag.Td);

                            // <input type="radio" />
                            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.RADIO);
                            writer.AddAttribute(HtmlAttribute.Name, choiceInputName);
                            writer.RenderBeginTag(HtmlTag.Input);
                            writer.RenderEndTag();

                            writer.RenderEndTag();
                            rowRadioRendered = true;
                        }

                        // 行号列
                        if (enableRowCounter && !rowCounterRendered)
                        {
                            writer.AddAttribute(HtmlAttribute.Class, ROW_COUNTER_CLASS);
                            writer.RenderBeginTag(HtmlTag.Td);
                            writer.Write(dataIndex + 1);
                            writer.RenderEndTag();
                            rowCounterRendered = true;
                        }

                        // 
                        int columnGroupIndex = 0;
                        continueInData = false;
                        foreach (TableColumn column in columns)
                        {
                            if (column.RenderBody(writer, dataIndex, indexInData, columnGroupIndex++))
                            {
                                continueInData = true;
                            }
                        }

                        // </tr>
                        writer.RenderEndTag();

                        indexInData++;
                    } while (continueInData);
                }
            }

            // </tbody>
            writer.RenderEndTag();

            //allocator.Inspect(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columns"></param>
        /// <returns></returns>
        private static bool HasAnyBodyCell(IEnumerable<TableColumn> columns)
        {
            foreach (TableColumn column in columns)
            {
                if (column.Body.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 呈现表脚

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="columns"></param>
        /// <param name="enableRowCheckbox"></param>
        /// <param name="enableRowRadio"></param>
        /// <param name="enableRowCounter"></param>
        private void RenderFoot(HtmlWriter writer, List<TableColumn> columns, bool enableRowCheckbox, bool enableRowRadio, bool enableRowCounter)
        {
            // 隐藏表脚时不呈现；表脚没有任何格子时也不呈现。
            if (FootIsHidden || !HasAnyFootCell(columns))
            {
                return;
            }

            //
            bool hasUnrenderCell;
            int rowIndex = 0;
            GridCellAllocator allocator = new GridCellAllocator(columns.Count, columns);
            writer.RenderBeginTag(HtmlTag.Tfoot);
            do
            {
                // 呈现一行
                writer.RenderBeginTag(HtmlTag.Tr);

                // 多选列
                if (enableRowCheckbox || enableRowRadio)
                {
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.RenderEndTag();
                }

                // 行号列
                if (enableRowCounter)
                {
                    writer.RenderBeginTag(HtmlTag.Td);
                    writer.RenderEndTag();
                }

                //
                int columnGroupIndex = 0;
                hasUnrenderCell = false;
                foreach (TableColumn column in columns)
                {
                    if (column.RenderFoot(writer, allocator, rowIndex, columnGroupIndex++))
                    {
                        hasUnrenderCell = true;
                    }
                }

                // </tr>
                writer.RenderEndTag();

                rowIndex++;
            } while (hasUnrenderCell);
            // </thead>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columns"></param>
        /// <returns></returns>
        private static bool HasAnyFootCell(IEnumerable<TableColumn> columns)
        {
            foreach (TableColumn column in columns)
            {
                if (column.Foot.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        /// <summary>
        /// 表格行，不是控件，仅用于临时存放运行时属性
        /// </summary>
        [XmlIgnore]
        public TableRowCollection Rows
        {
            get;
        } = new TableRowCollection();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(TableCssName.Table, TableCssName.TableBordered, TableCssName.TableHover, TableCssName.First);
        }

        #region 帮助方法

        /// <summary>
        /// 创建一级表
        /// </summary>
        /// <returns></returns>
        public static Table CreateFirst()
        {
            Table grid = new Table();
            grid.CssName.Add(TableCssName.Table, TableCssName.TableHover, TableCssName.First);
            return grid;
        }

        /// <summary>
        /// 创建二级表
        /// </summary>
        /// <returns></returns>
        public static Table CreateSecond()
        {
            Table grid = new Table();
            grid.CssName.Add(TableCssName.Table, TableCssName.TableHover, TableCssName.Second);
            grid.FrozenEnable = false;
            return grid;
        }

        /// <summary>
        /// 创建普通表
        /// </summary>
        /// <returns></returns>
        public static Table CreateNormal()
        {
            Table grid = new Table();
            grid.CssName.Add(TableCssName.Table, TableCssName.TableHover);
            return grid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnBoolean<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.Boolean<T>(headerTitle, evalStatement));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <param name="meaning"></param>
        /// <param name="trueCss"></param>
        /// <param name="falseCss"></param>
        /// <returns></returns>
        public TableColumn ColumnBoolean<T>(string headerTitle, string evalStatement, BooleanMeaning meaning, BgCssName trueCss, BgCssName falseCss)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.Boolean<T>(headerTitle, evalStatement, meaning, trueCss, falseCss));
            return column;
        }

        /// <summary>
        /// 直接估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnEval<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.Eval<T>(headerTitle, evalStatement));
            return column;
        }

        /// <summary>
        /// 估值目标结果，使用枚举值或目标结果的类型的友好名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnEvalResource<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.EvalResource<T>(headerTitle, evalStatement));
            return column;
        }

        /// <summary>
        /// 直接估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public TableColumn ColumnFunc<T>(string headerTitle, Func<T, string> func)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.Func<T>(headerTitle, func));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnModelComment<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.EvalModelComment<T>(headerTitle, evalStatement));
            column.AddBodyCss(TextCssName.TextWrap).AddHeadStyle(HtmlStyle.MinWidth, 10);
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnDesigningDisplayName<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.EvalDesigningDisplayName<T>(headerTitle, evalStatement));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnDesigningPrompt<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.EvalDesigningPrompt<T>(headerTitle, evalStatement));
            column.AddBodyCss(TextCssName.TextWrap);
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <param name="width">宽度，单位rem</param>
        /// <returns></returns>
        public TableColumn ColumnDesigningPrompt<T>(string headerTitle, string evalStatement, int width)
        {
            TableColumn column;
            column = ColumnWith<HtmlDiv>(headerTitle, delegate (HtmlDiv div)
            {
                div.AddCss(TextCssName.TextTruncate).AddStyle(HtmlStyle.Width, width);
                div.AddDataBinding((dataContext, control) =>
                    {
                        T value = dataContext.Get<T>();
                        object result = string.IsNullOrEmpty(evalStatement) ? value : Eval.Do(control.Kernel, value, evalStatement);
                        string content = null;
                        if (result != null)
                        {
                            content = ((IDesigningPrompt)result).GetDesigningPrompt(control.RunningContext);
                        }
                        control.As<HtmlDiv>().SetContent(content).AddAttribute(HtmlAttribute.Title, content);
                    });
            });

            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="createdHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnWith<T>(string headerTitle, Action<T> createdHandler) where T : Control, new()
        {
            TableColumn column;
            Controls.Add(column = TableColumn.With(headerTitle, createdHandler));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="createdHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnWith<T>(Control headerTitle, Action<T> createdHandler) where T : Control, new()
        {
            TableColumn column;
            Controls.Add(column = TableColumn.With(headerTitle, createdHandler));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="headerTitle"></param>
        /// <param name="createdHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnText(string headerTitle, Action<HtmlText> createdHandler)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.With<HtmlText>(headerTitle, createdHandler));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="headerTitle"></param>
        /// <param name="bindingHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnText<T>(string headerTitle, Action<HtmlText, T> bindingHandler)
        {
            ArgumentValidation.CheckNull(nameof(bindingHandler), bindingHandler);
            TableColumn column;
            Controls.Add(column = TableColumn.With<HtmlText>(headerTitle,
                        htmlText =>
                        {
                            htmlText.AddDataBinding<T>((control, value) =>
                            {
                                bindingHandler(control.As<HtmlText>(), value);
                            });
                        }));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TControl"></typeparam>
        /// <typeparam name="TData"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="dataBindingHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnWith<TControl, TData>(string headerTitle, Action<TControl, TData> dataBindingHandler) where TControl : Control, new()
        {
            TableColumn column;
            if (dataBindingHandler == null)
            {
                Controls.Add(column = TableColumn.With<TControl>(headerTitle, null));
            }
            else
            {
                Controls.Add(column = TableColumn.With<TControl>(headerTitle, control =>
                {
                    control.AddDataBinding<TData>((c, data) =>
                    {
                        dataBindingHandler(c.As<TControl>(), data);
                    });
                }));
            }
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="text"></param>
        /// <param name="bindingHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnHtmlA<T>(string text, Action<HtmlA, T> bindingHandler)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.With<HtmlA>(text, hyperlink =>
                        {
                            hyperlink.Content = text;
                            hyperlink.AddDataBinding((dataContext, control) =>
                            {
                                bindingHandler?.Invoke(control.As<HtmlA>(), dataContext.Get<T>());
                            });
                        }));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="bindingHandler"></param>
        /// <returns></returns>
        public TableColumn ColumnHtmlA(string text, Action<DataContext, HtmlA> bindingHandler)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.With<HtmlA>(text, hyperlink =>
            {
                hyperlink.Content = text;
                hyperlink.AddDataBinding((dataContext, control) =>
                {
                    if (bindingHandler != null)
                    {
                        bindingHandler(dataContext, control.As<HtmlA>());
                    }
                });
            }));
            return column;
        }

        /// <summary>
        /// 估值结果为多语言文本或具有名为DisplayName的多语言文本属性的对象，显示该多语言文本当前文字
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="headerTitle"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnDisplayName<T>(string headerTitle, string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.DisplayName<T>(headerTitle, evalStatement));
            return column;
        }

        /// <summary>
        /// 估值结果为多语言文本或具有名为DisplayName的多语言文本属性的对象，显示该多语言文本当前文字
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnDisplayName<T>(string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.DisplayName<T>(GetPropertyString<T>(evalStatement), evalStatement));
            return column;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public TableColumn ColumnEntity<T>(string evalStatement)
        {
            TableColumn column;
            Controls.Add(column = TableColumn.DisplayName<T>(GetPropertyString<T>(evalStatement), evalStatement));
            return column;
        }

        #endregion
    }
}