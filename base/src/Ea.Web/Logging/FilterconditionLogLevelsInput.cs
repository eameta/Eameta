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

using System.Collections.Generic;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class FilterconditionLogLevelsInput : Control
    {
        private readonly PropertyDropdownCheckBoxList<LogLevels, LogLevel> checkBoxList;

        /// <summary>
        /// 
        /// </summary>
        public FilterconditionLogLevelsInput() : base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(checkBoxList = new PropertyDropdownCheckBoxList<LogLevels, LogLevel>(UsualProperty.VALUE));
            checkBoxList.PostBackOnChanged = true;
            checkBoxList.DataItemsGetter = GetDataItems;
            checkBoxList.SetSize(14);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private IEnumerable<ControlDataItem<LogLevel>> GetDataItems(DataContext dataContext)
        {
            List<ControlDataItem<LogLevel>> dataItems = new List<ControlDataItem<LogLevel>>();
            dataItems.Add(new ControlDataItem<LogLevel>(GetString(LogLevel.DEBUG), LogLevel.DEBUG));
            dataItems.Add(new ControlDataItem<LogLevel>(GetString(LogLevel.INFO), LogLevel.INFO));
            dataItems.Add(new ControlDataItem<LogLevel>(GetString(LogLevel.WARN), LogLevel.WARN));
            dataItems.Add(new ControlDataItem<LogLevel>(GetString(LogLevel.ERROR), LogLevel.ERROR));
            dataItems.Add(new ControlDataItem<LogLevel>(GetString(LogLevel.FATAL), LogLevel.FATAL));
            return dataItems;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            LogFiltercondition filtercondition = current.Get<LogFiltercondition>();
            LogLevels levels = new LogLevels();
            levels.Value = filtercondition.GetLevels();
            current.Set(levels);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            current.Add<LogLevels>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            LogLevels levels = DataContext.Get<LogLevels>();
            LogFiltercondition filtercondition = DataContext.Get<LogFiltercondition>();
            filtercondition.SetAllLevels(false);
            filtercondition.SetLevels(levels.Value);
        }

        #region 内置类，用于收集数据

        /// <summary>
        /// 
        /// </summary>
        private sealed class LogLevels
        {
            private LogLevel[] value;

            /// <summary>
            /// 
            /// </summary>
            public LogLevel[] Value
            {
                get { return value; }
                set { this.value = value; }
            }
        }

        #endregion
    }
}