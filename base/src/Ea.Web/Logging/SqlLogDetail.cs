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
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Logging;
using Ea.Web.Authorization;
using Ea.Web.Data;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("a5b78c03-f6c5-421a-a5ea-051fb09cb51d")] //038cb7a5c5f61a42a5ea051fb09cb51d
    internal sealed class SqlLogDetail : AbstractLogDetail<SqlFiltercondition, ISqlInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SimpleTableRow tableRow = DataContext.Get<SimpleTableRow>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            // 
            cellPanel.CreateFormTitleTop("SQL");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, SqlPersistence.FIELD_SQL)).AddCss(HtmlPreCssName.Wrapable))
                .SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);
        }
    }
}