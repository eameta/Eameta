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
    [GuidAttribute("d9728403-ac95-42af-b053-c638d1cd4b6d")] //038472d995acaf42b053c638d1cd4b6d
    internal sealed class RequestLogDetail : AbstractLogDetail<RequestFiltercondition, IRequestInquiry>
    {
        private HtmlA toPerformanceHyperlink;
        private HtmlA toNormalHyperlink;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SimpleTableRow tableRow = DataContext.Get<SimpleTableRow>();
            Comb requestId = tableRow.Get<Comb>(CommonPersistence.FIELD_TRACE_ID);
            toPerformanceHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(PerformanceLogList.PARAM_TRACE, requestId)
                .SetContent("性能日志");
            toNormalHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(LogList.PARAM_TRACE, requestId)
                .SetContent("常规日志");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle("页面");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_RESPONDER_ID)).SetColspan(5);

            cellPanel.CreateFormTitle(GetString(LogField.IpAddress));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_IP_ADDRESS));

            cellPanel.CreateFormTitle("页面模版");
            cellPanel.CreateFormContent(new LogResponderMoldView());

            cellPanel.CreateFormTitle("状态码");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_HTTP_STATUS_CODE));

            cellPanel.CreateFormTitle("方法");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_METHOD));

            cellPanel.CreateFormTitle("性能日志");
            cellPanel.CreateFormContent(toPerformanceHyperlink = HtmlA.Create<PerformanceLogList>(RunningContext));

            cellPanel.CreateFormTitle("常规日志");
            cellPanel.CreateFormContent(toNormalHyperlink = HtmlA.Create<LogList>(RunningContext));

            cellPanel.CreateFormTitle("路径");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_PATH))
                .SetColspan(5).AddCss(TextCssName.TextBreak);

            cellPanel.CreateFormTitle("User Agent");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_USER_AGENT)).SetColspan(5);

            cellPanel.CreateFormTitleTop("请求内容");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_REQUEST)).AddCss(HtmlPreCssName.Wrapable))
                .SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);

            cellPanel.CreateFormTitleTop("响应内容");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_RESPONSE)).AddCss(HtmlPreCssName.Wrapable))
                .SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);
        }
    }
}