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

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("a1b78c03-9932-480a-87eb-2f714454b084")] //038cb7a132990a4887eb2f714454b084
    internal sealed class SqlLogList : AbstractLogList<SqlFiltercondition, ISqlInquiry>
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new SqlLogBackupSelect());
            base.OnMdiHeadCreated(head);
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
            // RequestId
            CreateColumn(table, GetString(LogField.TraceId), CommonPersistence.FIELD_TRACE_ID).AddAllCss(TextCssName.TextCenter);
            // Timeconsuming
            Control timeconsumingOrderToggler = new ColumnOrderToggler<SqlFiltercondition>()
            {
                FieldName = SqlPersistence.FIELD_TIME_SPAN,
                FirstDesc = true
            }
                .Append(new HtmlText(GetString(UsualText.Timeconsuming)));
            table.ColumnWith<HtmlText>(timeconsumingOrderToggler, delegate (HtmlText htmlText)
            {
                htmlText.AddDataBinding<SimpleTableRow>(delegate (Control control, SimpleTableRow row)
                {
                    htmlText.Value = Formatter.TimeSpan(new TimeSpan(row.Get<long>(SqlPersistence.FIELD_TIME_SPAN)), TimeUnit.Millisecond, 0);
                });
            }).AddAllCss(TextCssName.TextEnd);
            // Comment
            CreateColumn(table, GetString(UsualText.Comment), SqlPersistence.FIELD_COMMENT);

            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<SqlLogDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<SqlFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }
    }
}