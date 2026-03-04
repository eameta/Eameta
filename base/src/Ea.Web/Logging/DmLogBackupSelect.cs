using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 数据变动日志备份切换
    /// </summary>
    internal sealed class DmLogBackupSelect : Control
    {
        private readonly HtmlSelect<string> select;

        /// <summary>
        /// 
        /// </summary>
        public DmLogBackupSelect() : base(DataResourceCreatingType.Inherit)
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
            DmFiltercondition filtercondition = current.Get<DmFiltercondition>();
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
            foreach (LogFileInfo backupFile in Log.Factory.GetDmBackupFiles())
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

            DmFiltercondition filtercondition = DataContext.Get<DmFiltercondition>();
            string backupName;
            if (select.TryGetPostBackValue(out backupName))
            {
                filtercondition.BackupName = backupName;
            }
        }
    }
}