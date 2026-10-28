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
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("3ea38c03-78e5-4ae8-a034-2d9dce89b3ef")] //038ca33ee578e84aa0342d9dce89b3ef
    internal sealed class RequestLogDetail2 : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";

        private HtmlA toPerformanceHyperlink;
        private HtmlA toNormalHyperlink;
        private HtmlA toSqlHyperlink;
        private HtmlA toDmHyperlink;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            IRequestInquiry logInquiry = Log.GetInquiry<IRequestInquiry>(Kernel);
            SimpleTableRow row = logInquiry.Get(RunningContext, QueryString.Get<Comb>(PARAM_ID));
            current.Set(row);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<SimpleTableRow>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SimpleTableRow tableRow = DataContext.Get<SimpleTableRow>();
            Comb traceId = tableRow.Get<Comb>(CommonPersistence.FIELD_TRACE_ID);
            toPerformanceHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(PerformanceLogList.PARAM_TRACE, traceId)
                .SetContent("性能日志");
            toNormalHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(LogList.PARAM_TRACE, traceId)
                .SetContent("常规日志");
            toSqlHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(SqlLogList.PARAM_TRACE, traceId)
                .SetContent("SQL日志");
            toDmHyperlink.SetTarget(AnchorTarget.Blank)
                .AddParameter(DmLogList.PARAM_TRACE, traceId)
                .SetContent("数据操作日志");
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateThreeGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetString(LogField.Date));
            cellPanel.CreateFormContent(new LogDateView());

            cellPanel.CreateFormTitle(GetString(LogField.Thread));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_THREAD));

            cellPanel.CreateFormTitle(GetString(LogField.RunningNumber));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_RUNNING_NUMBER));

            cellPanel.CreateFormTitle("进程标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_PROCESS_ID));

            cellPanel.CreateFormTitle("内核标识").SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_KERNEL_ID));

            cellPanel.CreateFormTitle(GetString(LogField.TraceId)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_TRACE_ID));

            cellPanel.CreateFormTitle(GetString(LogField.IdentityId)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_IDENTITY_ID));

            cellPanel.CreateFormTitle(GetString(LogField.UserKey)).SetAdjacentType(OneDimCellAdjacentType.BindingNext);
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_USER_KEY));

            CreateProperties(cellPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        private void CreateProperties(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormTitle("页面");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_RESPONDER_ID));

            cellPanel.CreateFormTitle(GetString(LogField.IpAddress));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_IP_ADDRESS));

            cellPanel.CreateFormTitle("页面模版");
            cellPanel.CreateFormContent(new LogResponderMoldView());

            cellPanel.CreateFormTitle("状态码");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_HTTP_STATUS_CODE));

            cellPanel.CreateFormTitle("方法");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_METHOD));

            cellPanel.CreateFormTitle(GetString(UsualText.Timeconsuming));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_TIME_SPAN)
            {
                FormatHandler = value => Formatter.TimeSpan(new TimeSpan((long)value), TimeUnit.Millisecond, 0)
            });

            cellPanel.CreateFormTitle("性能日志");
            cellPanel.CreateFormContent(toPerformanceHyperlink = HtmlA.Create<PerformanceLogList>(RunningContext));

            cellPanel.CreateFormTitle("常规日志");
            cellPanel.CreateFormContent(toNormalHyperlink = HtmlA.Create<LogList>(RunningContext));

            cellPanel.CreateFormTitle("SQL日志");
            cellPanel.CreateFormContent(toSqlHyperlink = HtmlA.Create<SqlLogList>(RunningContext));

            cellPanel.CreateFormTitle("数据操作日志");
            cellPanel.CreateFormContent(toDmHyperlink = HtmlA.Create<DmLogList>(RunningContext));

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