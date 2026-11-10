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

using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 性能日志“仅根跨度”筛选
    /// </summary>
    internal sealed class FilterconditionOnlyRootCheckBox : Control
    {
        private readonly HtmlInputCheckBox checkBox;

        /// <summary>
        /// 
        /// </summary>
        public FilterconditionOnlyRootCheckBox()
            : base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(checkBox = new HtmlInputCheckBox());
            HtmlLabel label = new HtmlLabel();
            Controls.Add(label);
            label.ForControl = checkBox;
            label.Content = "仅根跨度";
            label.AddCss(FormCssName.FormCheckLabel);
            checkBox.IsPostBackOnClick = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            PerformanceFiltercondition filtercondition = current.Get<PerformanceFiltercondition>();
            current.Set(filtercondition.OnlyRoot);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            current.Add<bool>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            checkBox.InitialChecked = DataContext.Get<bool>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);
            PerformanceFiltercondition filtercondition = DataContext.Get<PerformanceFiltercondition>();
            checkBox.InitialChecked = DataContext.Get<bool>();
            filtercondition.OnlyRoot = checkBox.IsChecked();
        }
    }
}
