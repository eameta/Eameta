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
    [GuidAttribute("06748403-c52a-4ca0-8b38-7824cd34e10f")] //038474062ac5a04c8b387824cd34e10f
    internal sealed class PerformanceLogDetail : AbstractLogDetail<PerformanceFiltercondition, IPerformanceInquiry>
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

            cellPanel.CreateFormTitle(GetString(UsualText.Timeconsuming));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, PerformancePersistence.FIELD_TIME_SPAN)
            {
                FormatHandler = value => Formatter.TimeSpan(new TimeSpan((long)value), TimeUnit.Millisecond, 0)
            });

            cellPanel.CreateFormTitle("层级");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, PerformancePersistence.FIELD_LEVEL));

            cellPanel.CreateFormTitle("跨度标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_SPAN_ID));

            cellPanel.CreateFormTitle("上级跨度");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, PerformancePersistence.FIELD_PARENT_SPAN_ID));

            cellPanel.CreateFormTitle("标签");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, PerformancePersistence.FIELD_TAGS));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBody(HtmlDiv body)
        {
            base.CreateBody(body);

            Create<SpanTreeView>(new SpanTreeView()).AppendTo(body.Controls);
        }
    }
}