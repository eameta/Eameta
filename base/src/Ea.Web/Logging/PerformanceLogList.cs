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
    [GuidAttribute("03748403-8c11-4cd1-9bbd-0c819ac47286")] //03847403118cd14c9bbd0c819ac47286
    internal sealed class PerformanceLogList : AbstractLogList<PerformanceFiltercondition, IPerformanceInquiry>
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new PerformanceLogBackupSelect());
            base.OnMdiHeadCreated(head);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateOtherQueries(ControlCollection container)
        {
            base.CreateOtherQueries(container);

            new FilterconditionOnlyRootCheckBox()
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(container).Controls);

            new PropertyInt32Input<PerformanceFiltercondition>(nameof(PerformanceFiltercondition.MinDurationMs))
                {
                    EmptyInputEnable = true,
                    EmptyInputValue = 0
                }
                .SetPlaceHolder("最低耗时(ms)")
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(container).Controls);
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

            // 层级（0 为请求根跨度）
            CreateColumn(table, "层级", PerformancePersistence.FIELD_LEVEL).AddAllCss(TextCssName.TextCenter);

            // Timeconsuming
            Control timeconsumingOrderToggler = new ColumnOrderToggler<PerformanceFiltercondition>()
                {
                    FieldName = PerformancePersistence.FIELD_TIME_SPAN,
                    FirstDesc = true
                }
                .Append(new HtmlText(GetString(UsualText.Timeconsuming)));
            table.ColumnWith<HtmlText>(timeconsumingOrderToggler, delegate (HtmlText htmlText)
            {
                htmlText.AddDataBinding<SimpleTableRow>(delegate (Control control, SimpleTableRow row)
                {
                    htmlText.Value = Formatter.TimeSpan(new TimeSpan(row.Get<long>(PerformancePersistence.FIELD_TIME_SPAN)), TimeUnit.Millisecond, 3);
                });
            }).AddAllCss(TextCssName.TextEnd);

            // Comment
            CreateColumn(table, GetString(UsualText.Comment), PerformancePersistence.FIELD_COMMENT);

            // 标签
            CreateColumn(table, "标签", PerformancePersistence.FIELD_TAGS);

            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<PerformanceLogDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<PerformanceFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }
    }
}