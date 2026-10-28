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
using Ea.Logging;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("20708403-e00e-499e-9cc0-beba8b634972")] //038470200ee09e499cc0beba8b634972
    internal sealed class RequestLogList : AbstractLogList<RequestFiltercondition, IRequestInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filtercondition"></param>
        protected override void InitialFiltercondition(RequestFiltercondition filtercondition)
        {
            base.InitialFiltercondition(filtercondition);

            filtercondition.StatusCode = -1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new RequestLogBackupSelect());
            base.OnMdiHeadCreated(head);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateOtherQueries(ControlCollection container)
        {
            base.CreateOtherQueries(container);

            // StatusCode
            PropertyInt32Input<RequestFiltercondition> statusCodeInput = new PropertyInt32Input<RequestFiltercondition>(nameof(RequestFiltercondition.StatusCode)) { EmptyInputEnable = true, EmptyInputValue = -1 }
                .SetPlaceHolder(GetString(LogField.HttpStatusCode))
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo<PropertyInt32Input<RequestFiltercondition>>(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
            statusCodeInput.DataList.Add(new ControlDataItem<int>(0));
            statusCodeInput.DataList.Add(new ControlDataItem<int>(200));
            statusCodeInput.DataList.Add(new ControlDataItem<int>(304));
            statusCodeInput.DataList.Add(new ControlDataItem<int>(404));
            statusCodeInput.DataList.Add(new ControlDataItem<int>(500));

            // Method
            PropertyStringInput<RequestFiltercondition> methodInput = new PropertyStringInput<RequestFiltercondition>(nameof(RequestFiltercondition.Method));
            methodInput.SetPlaceHolder(GetString(LogField.Method))
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
            methodInput.DataList.Add(new ControlDataItem<string>("GET"));
            methodInput.DataList.Add(new ControlDataItem<string>("POST"));
            methodInput.DataList.Add(new ControlDataItem<string>("HEAD"));

            // Path
            new PropertyStringInput<RequestFiltercondition>(nameof(RequestFiltercondition.Path))
                .SetPlaceHolder(GetString(LogField.Path))
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        protected override void OnTableCreated(Table table)
        {
            // Date
            table.ColumnWith<LogDateView>(GetString(LogField.Date), null);
            // Thread
            CreateColumn(table, GetString(LogField.Thread), CommonPersistence.FIELD_THREAD).AddAllCss(TextCssName.TextCenter);
            // IpAddress
            CreateIpColumn(table, GetString(LogField.IpAddress), RequestPersistence.FIELD_IP_ADDRESS).AddAllCss(TextCssName.TextCenter);
            // RequestId
            CreateColumn(table, GetString(LogField.TraceId), CommonPersistence.FIELD_TRACE_ID).AddAllCss(TextCssName.TextCenter);
            // HttpStatusCode
            CreateColumn(table, GetString(LogField.HttpStatusCode), RequestPersistence.FIELD_HTTP_STATUS_CODE).AddAllCss(TextCssName.TextCenter);
            // Method
            CreateColumn(table, GetString(LogField.Method), RequestPersistence.FIELD_METHOD).AddAllCss(TextCssName.TextCenter);
            // Timeconsuming
            Control timeconsumingOrderToggler = new ColumnOrderToggler<RequestFiltercondition>()
                {
                    FieldName = RequestPersistence.FIELD_TIME_SPAN,
                    FirstDesc = true
                }
                .Append(new HtmlText(GetString(UsualText.Timeconsuming)));
            table.ColumnWith<HtmlText>(timeconsumingOrderToggler, delegate (HtmlText htmlText)
            {
                htmlText.AddDataBinding<SimpleTableRow>(delegate (Control control, SimpleTableRow row)
                {
                    htmlText.Value = Formatter.TimeSpan(new TimeSpan(row.Get<long>(RequestPersistence.FIELD_TIME_SPAN)), TimeUnit.Millisecond, 0);
                });
            }).AddAllCss(TextCssName.TextEnd);
            // Path
            CreateColumn(table, GetString(LogField.Path), RequestPersistence.FIELD_PATH);

            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<RequestLogDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<RequestFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }
    }
}