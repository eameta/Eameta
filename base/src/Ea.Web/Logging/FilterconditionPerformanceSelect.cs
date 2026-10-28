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
    /// 
    /// </summary>
    internal sealed class FilterconditionPerformanceSelect : Control
    {
        private readonly HtmlSelect<Comb> select;

        /// <summary>
        /// 
        /// </summary>
        public FilterconditionPerformanceSelect() : base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(select = new HtmlSelect<Comb>());
            select.IsPostBackOnChanged = true;
            select.NonselectOptionEnable = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            LogFiltercondition filtercondition = current.Get<LogFiltercondition>();
            current.Set(filtercondition.Performance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            current.Add<Comb>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            foreach (IPerformance performance in Performance.GetManager(Kernel).Performances)
            {
                select.AddOption(performance.GetDisplayName(Kernel), performance.Id);
            }
            select.InitialValue = DataContext.Get<Comb>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            LogFiltercondition filtercondition = DataContext.Get<LogFiltercondition>();
            Comb performance;
            if (select.TryGetPostBackValue(out performance))
            {
                filtercondition.Performance = performance;
            }
        }
    }
}