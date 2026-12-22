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
using Ea.Web.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 表格个性化设置
    /// </summary>
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
    [QueryString(PARAM_PATH, typeof(MetaModelKey), true)]
    [QueryString(PARAM_FORCE_ALL, typeof(bool), false)]
    [GuidAttribute("b7f3c1a2-5d6e-4f80-9a1b-2c3d4e5f6a7b")] //03a2c1f3b75d6e4f809a1b2c3d4e5f6a7b
    public sealed class TableIndividualitySettings : AbstractPageControl
    {
        private const string PARAM_PATH = "mmk";
        private const string PARAM_FORCE_ALL = "forceAll";

        private SelectTransfer<Comb> transfer;
        private HtmlSelect<int> frozenLeftSelect;
        private HtmlSelect<int> frozenRightSelect;
        private HtmlDiv frozenOptionsRow;
        private HtmlButton saveButton;
        private HtmlButton deleteButton;
        private MdiHead head;
        private HtmlA modeSwitchLink;

        private MetaModelKey metaModelKey;
        private Table table;
        private bool tableLoaded;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder(IRunningContext runningContext, Table table)
        {
            return GetUrlBuilder(runningContext, table, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="table"></param>
        /// <param name="forceAll"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder(IRunningContext runningContext, Table table, bool? forceAll)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(table), table);

            UrlBuilder urlBuilder = UrlBuilder.Create<TableIndividualitySettings>(runningContext.Kernel)
                .Add(PARAM_PATH, MetaUtil.BuildKey(table))
                .SetModalFlag(true);
            if (forceAll.HasValue)
            {
                urlBuilder.Add(PARAM_FORCE_ALL, forceAll.Value);
            }
            return urlBuilder;
        }

        /// <summary>
        /// 
        /// </summary>
        private MetaModelKey GetMetaModelKey()
        {
            return metaModelKey ??= QueryString.Get<MetaModelKey>(PARAM_PATH);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Table GetTable()
        {
            if (!tableLoaded)
            {
                tableLoaded = true;
                try
                {
                    table = MetaUtil.GetModelManager(Kernel).Get(RunningContext, GetMetaModelKey()) as Table;
                }
                catch
                {
                    // 布局调整后表可能已被移除，或元模型路径已变更
                    table = null;
                }
            }
            return table;
        }

        /// <summary>
        /// 是否管理员或超级管理员
        /// </summary>
        /// <returns></returns>
        private static bool IsAdministrator()
        {
            return Principal.Current.IsInRole(SystemRoles.Administrators | SystemRoles.SuperAdministrators);
        }

        /// <summary>
        /// 当前应使用全局模式还是个人模式
        /// </summary>
        /// <returns></returns>
        private bool GetGlobalMode()
        {
            Principal principal = Principal.Current;
            if (!principal.IsInRole(SystemRoles.Administrators | SystemRoles.SuperAdministrators))
            {
                // 非管理员只能使用个人模式，忽略 forceAll
                return false;
            }

            DataKey personalUserKey = principal.Identity.UserKey;
            if (personalUserKey.IsEmpty)
            {
                // 管理员没有个人标识时只能维护全局设置
                return true;
            }

            if (QueryString.TryGet<bool>(PARAM_FORCE_ALL, out bool forceAll))
            {
                return forceAll;
            }

            // 管理员：有个人设置进入个人，没有个人设置进入全局
            return !TableIndividuality.TryGet(RunningContext, personalUserKey, GetMetaModelKey().ToString(), out _);
        }

        /// <summary>
        /// 当前模式的用户键（全局为 DataKey.Empty）
        /// </summary>
        /// <param name="globalMode"></param>
        /// <returns></returns>
        private static DataKey GetModeUserKey(bool globalMode)
        {
            return globalMode ? DataKey.Empty : Principal.Current.Identity.UserKey;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            head = CreateHead(Controls, MdiHeadCssName.Default, true);
            modeSwitchLink = new HtmlA();
            modeSwitchLink.AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            head.Right.Add(modeSwitchLink);

            new HtmlDiv()
                .SetContent(Resources.TypeRes_Ea_Web_UI_TableIndividuality_Msg)
                .AddCss(SpacingCssName.P1, ColorCssName.TextSecondary)
                .AppendTo(Controls);

            HtmlDiv body = new HtmlDiv().AddCss(FlexCssName.FlexGrow1).AppendTo<HtmlDiv>(Controls);
            transfer = new SelectTransfer<Comb>();
            body.Controls.Add(transfer.AddCss(SelectTransferCssName.Normal, SizingCssName.H100));

            // 冻结列数行放在 body 之外，避免整高布局下与主体内容叠加
            frozenOptionsRow = new HtmlDiv()
                .AddCss(LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2, SpacingCssName.MT2)
                .AppendTo<HtmlDiv>(Controls);

            HtmlDiv leftCell = new HtmlDiv().AddCss(LayoutCssName.ColAuto, SpacingCssName.MS2).AppendTo<HtmlDiv>(frozenOptionsRow.Controls);
            leftCell.Controls.Add(new HtmlText(GetPropertyString<TableIndividuality>(nameof(TableIndividuality.FrozenLeftColCount))));
            frozenLeftSelect = new HtmlSelect<int>()
            {
                EnhancePluginEnable = false,
                SortEnable = false,
                IsShowClientId = true
            };
            frozenLeftSelect.AddCss(FormCssName.FormSelect, SizingCssName.WAuto);
            frozenOptionsRow.Controls.Add(frozenLeftSelect);

            HtmlDiv rightCell = new HtmlDiv().AddCss(LayoutCssName.ColAuto, SpacingCssName.MS2).AppendTo<HtmlDiv>(frozenOptionsRow.Controls);
            rightCell.Controls.Add(new HtmlText(GetPropertyString<TableIndividuality>(nameof(TableIndividuality.FrozenRightColCount))));
            frozenRightSelect = new HtmlSelect<int>()
            {
                EnhancePluginEnable = false,
                SortEnable = false,
                IsShowClientId = true
            };
            frozenRightSelect.AddCss(FormCssName.FormSelect, SizingCssName.WAuto);
            frozenOptionsRow.Controls.Add(frozenRightSelect);

            ButtonsBar bottom = CreateFoot(Controls);

            deleteButton = HtmlButton.CreateDanger(GetString(UsualText.Delete));
            deleteButton.FollowupAction = ButtonFollowupAction.Return;
            deleteButton.Submit += OnDelete;
            bottom.Left.Add(deleteButton);

            saveButton = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            saveButton.FollowupAction = ButtonFollowupAction.Return;
            saveButton.Submit += OnSave;
            bottom.Right.Add(saveButton);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            bool globalMode = GetGlobalMode();
            bool personalAvailable = !Principal.Current.Identity.UserKey.IsEmpty;
            bool canEdit = globalMode || personalAvailable;

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Configure0, GetString<TableIndividuality>())
                + (globalMode ? "（全局）" : "（个人）");

            Table currentTable = GetTable();
            transfer.Visible = currentTable != null && canEdit;
            frozenOptionsRow.Visible = false;
            saveButton.Visible = currentTable != null && canEdit;
            deleteButton.Visible = false;
            modeSwitchLink.Visible = currentTable != null && IsAdministrator() && personalAvailable;

            if (currentTable == null)
            {
                return;
            }

            PageSubtitle = string.IsNullOrEmpty(currentTable.DesignTitle) ? null : currentTable.DesignTitle;
            frozenOptionsRow.Visible = currentTable.FrozenEnable && canEdit;

            if (modeSwitchLink.Visible)
            {
                modeSwitchLink.SetContent(globalMode ? "转到个人设置" : "转到全局设置");
                modeSwitchLink.SetHref(GetUrlBuilder(RunningContext, currentTable, !globalMode)
                    .ToAbsoluteUrl(RunningContext, Request));
            }

            if (!canEdit)
            {
                return;
            }

            MetaModelKey key = GetMetaModelKey();
            string target = key.ToString();
            DataKey modeUserKey = GetModeUserKey(globalMode);

            TableIndividuality existing;
            bool hasSaved = TableIndividuality.TryGet(RunningContext, modeUserKey, target, out existing);
            deleteButton.Visible = hasSaved;

            TableIndividuality individuality = existing ?? TableIndividuality.GetOrCreate(RunningContext, key, modeUserKey);
            if (individuality == null)
            {
                // 表已被移除，禁用操作并保留友好提示
                transfer.Visible = false;
                frozenOptionsRow.Visible = false;
                saveButton.Visible = false;
                deleteButton.Visible = false;
                return;
            }

            Dictionary<Comb, TableColumn> columnMap;
            List<TableColumn> columns = BuildColumns(currentTable, out columnMap);

            List<Comb> selectedDesignIds = new List<Comb>();
            HashSet<Comb> selectedSet = new HashSet<Comb>();
            bool postedSelection = ReadPostedSelection(columnMap, selectedDesignIds, selectedSet);

            if (!postedSelection)
            {
                // 已保存的可见列
                foreach (TableIndividualityColumn record in individuality.Columns)
                {
                    if (!record.Visible)
                    {
                        continue;
                    }

                    if (!columnMap.ContainsKey(record.DesignId) || !selectedSet.Add(record.DesignId))
                    {
                        continue;
                    }
                    selectedDesignIds.Add(record.DesignId);
                }

                // 没有记录的新列默认可见
                foreach (TableColumn column in columns)
                {
                    if (individuality.Columns.Contains(column.DesignId))
                    {
                        continue;
                    }
                    if (selectedSet.Add(column.DesignId))
                    {
                        selectedDesignIds.Add(column.DesignId);
                    }
                }

                // 旧记录中的可见列全部失效时，回退为全部可个性化列可见
                if (selectedDesignIds.Count == 0)
                {
                    foreach (TableColumn column in columns)
                    {
                        if (selectedSet.Add(column.DesignId))
                        {
                            selectedDesignIds.Add(column.DesignId);
                        }
                    }
                }
            }

            foreach (Comb designId in selectedDesignIds)
            {
                transfer.SelectedOptions.Add(new ControlDataItem<Comb>(GetColumnText(columnMap[designId]), designId));
            }
            foreach (TableColumn column in columns)
            {
                if (!selectedSet.Contains(column.DesignId))
                {
                    transfer.CandidatingOptions.Add(new ControlDataItem<Comb>(GetColumnText(column), column.DesignId));
                }
            }

            int totalColumnCount = currentTable.Controls.Count;
            int maxFrozenColCount = Math.Max(0, totalColumnCount - 1);
            for (int i = 0; i <= maxFrozenColCount; i++)
            {
                string text = i.ToString();
                frozenLeftSelect.AddOption(text, i);
                frozenRightSelect.AddOption(text, i);
            }

            int frozenLeftColCount = individuality.FrozenLeftColCount;
            int frozenRightColCount = individuality.FrozenRightColCount;
            if (IsPostBack)
            {
                frozenLeftColCount = GetPostedInt32(frozenLeftSelect, frozenLeftColCount);
                frozenRightColCount = GetPostedInt32(frozenRightSelect, frozenRightColCount);
            }
            frozenLeftSelect.InitialValue = Math.Min(Math.Max(0, frozenLeftColCount), maxFrozenColCount);
            frozenRightSelect.InitialValue = Math.Min(Math.Max(0, frozenRightColCount), maxFrozenColCount);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="columnMap"></param>
        /// <returns></returns>
        private static List<TableColumn> BuildColumns(Table table, out Dictionary<Comb, TableColumn> columnMap)
        {
            columnMap = new Dictionary<Comb, TableColumn>();
            List<TableColumn> columns = new List<TableColumn>();
            foreach (TableColumn column in table.Controls)
            {
                if (!TableIndividuality.IsIndividualizable(column) || columnMap.ContainsKey(column.DesignId))
                {
                    continue;
                }

                columnMap.Add(column.DesignId, column);
                columns.Add(column);
            }
            return columns;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnMap"></param>
        /// <param name="designIds"></param>
        /// <param name="designIdSet"></param>
        /// <returns></returns>
        private bool ReadPostedSelection(Dictionary<Comb, TableColumn> columnMap, List<Comb> designIds, HashSet<Comb> designIdSet)
        {
            if (!IsPostBack)
            {
                return false;
            }

            try
            {
                Comb[] postedDesignIds;
                if (!transfer.TryGetPostBackValue(out postedDesignIds))
                {
                    return false;
                }

                if (postedDesignIds != null)
                {
                    foreach (Comb designId in postedDesignIds)
                    {
                        if (!columnMap.ContainsKey(designId) || !designIdSet.Add(designId))
                        {
                            continue;
                        }
                        designIds.Add(designId);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="column"></param>
        /// <returns></returns>
        private string GetColumnText(TableColumn column)
        {
            try
            {
                string text = column.GetFriendlyName(RunningContext);
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
            }
            catch
            {
                // 列头业务元素可能已被删除，退回设计标识
            }
            return column.DesignId.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void OnSave(object sender, ButtonEventArgs args)
        {
            Table currentTable = GetTable();
            if (currentTable == null)
            {
                throw new ValidatingException("找不到目标表格，无法保存个性化设置。");
            }

            Dictionary<Comb, TableColumn> columnMap;
            BuildColumns(currentTable, out columnMap);

            List<Comb> selectedDesignIds = new List<Comb>();
            HashSet<Comb> selectedSet = new HashSet<Comb>();
            try
            {
                Comb[] postedDesignIds;
                if (transfer.TryGetPostBackValue(out postedDesignIds) && postedDesignIds != null)
                {
                    foreach (Comb designId in postedDesignIds)
                    {
                        if (!columnMap.ContainsKey(designId) || !selectedSet.Add(designId))
                        {
                            continue;
                        }
                        selectedDesignIds.Add(designId);
                    }
                }
            }
            catch
            {
                // 忽略无法解析的回发值
            }

            if (selectedDesignIds.Count == 0)
            {
                throw new ValidatingException("请至少选择一列。");
            }

            bool globalMode = GetGlobalMode();
            DataKey userKey = GetModeUserKey(globalMode);
            if (!globalMode && userKey.IsEmpty)
            {
                throw new ValidatingException("当前用户没有个人标识，无法保存个人设置。");
            }

            MetaModelKey key = GetMetaModelKey();
            TableIndividuality individuality = TableIndividuality.GetOrCreate(RunningContext, key, userKey);
            if (individuality == null)
            {
                throw new ValidatingException("找不到目标表格，无法保存个性化设置。");
            }

            // 表不支持冻结时，保留原冻结设置，避免被未呈现的输入框清零
            if (currentTable.FrozenEnable)
            {
                int totalColumnCount = currentTable.Controls.Count;
                int maxFrozenColCount = Math.Max(0, totalColumnCount - 1);
                int frozenLeftColCount = GetPostedInt32(frozenLeftSelect, individuality.FrozenLeftColCount);
                int frozenRightColCount = GetPostedInt32(frozenRightSelect, individuality.FrozenRightColCount);

                if (frozenLeftColCount < 0 || frozenLeftColCount > maxFrozenColCount)
                {
                    throw new ValidatingException($"锁定列数不能超过 {maxFrozenColCount}。");
                }
                if (frozenRightColCount < 0 || frozenRightColCount > maxFrozenColCount)
                {
                    throw new ValidatingException($"锁定列数不能超过 {maxFrozenColCount}。");
                }
                if (frozenLeftColCount + frozenRightColCount > totalColumnCount)
                {
                    throw new ValidatingException($"左锁定列数与右锁定列数之和不能大于表格列数 {totalColumnCount}。");
                }

                individuality.FrozenLeftColCount = frozenLeftColCount;
                individuality.FrozenRightColCount = frozenRightColCount;
            }
            individuality.SetVisibleColumns(currentTable, selectedDesignIds);
            // 自动宽度列可能已被隐藏，确保剩余可见列中仍有一列使用自动宽度
            individuality.Columns.EnsureAutoWidth();
            individuality.Save(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void OnDelete(object sender, ButtonEventArgs args)
        {
            bool globalMode = GetGlobalMode();
            DataKey userKey = GetModeUserKey(globalMode);
            if (!globalMode && userKey.IsEmpty)
            {
                return;
            }

            TableIndividuality.Delete(RunningContext, userKey, GetMetaModelKey().ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private static int GetPostedInt32(HtmlSelect<int> select, int defaultValue)
        {
            try
            {
                int value;
                return select.TryGetPostBackValue(out value) ? value : defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkBox"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private static bool GetPostedChecked(HtmlInputCheckBox checkBox, bool defaultValue)
        {
            try
            {
                return checkBox.IsChecked();
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}
