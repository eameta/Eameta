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
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 性能日志备份切换
    /// </summary>
    internal sealed class PerformanceLogBackupSelect : Control
    {
        private readonly HtmlSelect<string> select;

        /// <summary>
        /// 
        /// </summary>
        public PerformanceLogBackupSelect() : base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(select = new HtmlSelect<string>());
            select.IsPostBackOnChanged = true;
            select.NonselectOptionEnable = true;
            select.SetNonselectValue(string.Empty);
            select.AddCss(DisplayCssName.DInlineBlock, SizingCssName.WAuto, SpacingCssName.ME4);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            PerformanceFiltercondition filtercondition = current.Get<PerformanceFiltercondition>();
            current.Set(filtercondition.BackupName??String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            current.Add<string>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            select.NonselectOptionText = GetString(UsualText.Current);
            foreach (LogFileInfo backupFile in Log.Factory.GetPerformanceBackupFiles())
            {
                select.AddOption($"{backupFile.LastWriteTime.ToString("yyyy/MM/dd HH:mm")} - {Formatter.MemorySize(backupFile.Size)}", backupFile.Name);
            }
            select.InitialValue = DataContext.Get<string>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            PerformanceFiltercondition filtercondition = DataContext.Get<PerformanceFiltercondition>();
            string backupName;
            if (select.TryGetPostBackValue(out backupName))
            {
                filtercondition.BackupName = backupName;
            }
        }
    }
}