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
using Ea.Web.Responsive.RequestParams;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ApiParametersPanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public ApiParametersPanel() : base(DataResourceCreatingType.InheritClearMulti)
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
            current.SetMulti(parent.Get<ResponderExtension>().RequestParameters);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<RequestParameter>();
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
            fieldset.AddTitle(GetPropertyString<ResponderExtension>(nameof(ResponderExtension.RequestParameters)));

            Table grid = Table.CreateSecond();
            grid.ColumnEval<RequestParameter>(GetPropertyString<RequestParameter>(UsualProperty.NAME), UsualProperty.NAME);
            grid.ColumnEval<RequestParameter>(GetPropertyString<RequestParameter>(nameof(RequestParameter.DataType)), nameof(RequestParameter.DataType)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnBoolean<RequestParameter>(GetPropertyString<RequestParameter>(nameof(RequestParameter.IsRequired)), nameof(RequestParameter.IsRequired)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnBoolean<RequestParameter>(GetPropertyString<RequestParameter>(nameof(RequestParameter.IsSupportQueryString)), nameof(RequestParameter.IsSupportQueryString)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnBoolean<RequestParameter>(GetPropertyString<RequestParameter>(nameof(RequestParameter.IsSupportForm)), nameof(RequestParameter.IsSupportForm)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnDisplayName<RequestParameter>(GetString(UsualText.Comment), UsualProperty.DISPLAY_NAME);
            fieldset.Body.Add(grid);
        }
    }
}
