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