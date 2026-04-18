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
using Ea.Web.Data;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("06d77403-2d2c-44aa-8f2c-3e1b708d02be")] //0374d7062c2daa448f2c3e1b708d02be
    internal sealed class LogList : AbstractLogList<LogFiltercondition, ILogInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new LogBackupSelect());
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
            // IpAddress
            CreateIpColumn(table, GetString(LogField.IpAddress), LogPersistence.FIELD_IP_ADDRESS).AddAllCss(TextCssName.TextCenter);
            // RequestId
            CreateColumn(table, GetString(LogField.TraceId), CommonPersistence.FIELD_TRACE_ID).AddAllCss(TextCssName.TextCenter);
            // Level
            table.ColumnWith<LogLevelView>(GetString(LogField.Level), null).AddAllCss(TextCssName.TextCenter);
            // Logger
            CreateColumn(table, GetString(LogField.Logger), LogPersistence.FIELD_LOGGER, value =>
            {
                string text = (string)value;
                if (text.Contains('.'))
                {
                    text = text[(text.LastIndexOf('.') + 1)..];
                }
                return text;
            });
            // Brief
            table.ColumnWith<SimpleTableRowFieldText>(GetString(LogField.Brief),
                                                                  delegate (SimpleTableRowFieldText text)
                                                                  {
                                                                      text.TableName = CommonPersistence.ENTITY_NAME;
                                                                      text.FieldName = LogPersistence.FIELD_BRIEF;
                                                                      text.MaxLength = 100;
                                                                  });
            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<LogDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<LogFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateOtherQueries(ControlCollection container)
        {
            base.CreateOtherQueries(container);

            container.Add(Create<HtmlDiv>(new FilterconditionLogLevelsInput()).AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative));

            // Brief
            new PropertyStringInput<LogFiltercondition>(nameof(LogFiltercondition.Brief))
                .SetPlaceHolder(GetString(LogField.Brief))
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filtercondition"></param>
        protected override void InitialFiltercondition(LogFiltercondition filtercondition)
        {
            base.InitialFiltercondition(filtercondition);
            filtercondition.SetAllLevels(true);
        }
    }
}