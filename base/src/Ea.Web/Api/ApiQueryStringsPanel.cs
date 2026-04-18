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

using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ApiQueryStringsPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public ApiQueryStringsPanel() : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.SetMulti(parent.Get<ResponderMold>().QueryStrings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<QueryString>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = DataContext.CountMulti() > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            fieldset.AddCss(FieldsetCssName.Normal);
            Controls.Add(fieldset);
            // 标题
            fieldset.AddTitle(GetPropertyString<ResponderMold>(nameof(ResponderMold.QueryStrings)));

            Table grid = Table.CreateSecond();
            grid.ColumnEval<QueryString>(GetPropertyString<QueryString>(nameof(Responsive.QueryString.Name)), nameof(Responsive.QueryString.Name));
            grid.ColumnEval<QueryString>(GetString(UsualText.Type), nameof(Responsive.QueryString.DataType)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnBoolean<QueryString>(GetPropertyString<QueryString>(nameof(Responsive.QueryString.IsRequired)), nameof(Responsive.QueryString.IsRequired)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnWith<HtmlText>(GetString(UsualText.Comment), (htmlText) => 
            {
                htmlText.AddDataBinding((dataContext, control) =>
                {
                    QueryString queryString = dataContext.Get<QueryString>();
                    ResponderMold mold = dataContext.Get<ResponderMold>();
                    control.As<HtmlText>().Value = queryString.GetComment(control.Kernel, mold.Type);
                });
            });
            fieldset.Body.Add(grid);
        }
    }
}
