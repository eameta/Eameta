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
using System.Collections.Generic;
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
    [GuidAttribute("7a758403-41eb-42ca-b219-25087e3d50ea")] //0384757aeb41ca42b21925087e3d50ea
    internal sealed class DmLogList : AbstractLogList<DmFiltercondition, IDmInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new DmLogBackupSelect());
            base.OnMdiHeadCreated(head);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateOtherQueries(ControlCollection container)
        {
            base.CreateOtherQueries(container);

            // DataStatus
            new PropertyEnumSelect<DmFiltercondition, DataStatus>(nameof(DmFiltercondition.DataStatus)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // EntitySn
            PropertyInt32Input<DmFiltercondition> entitySnInput = new PropertyInt32Input<DmFiltercondition>(nameof(DmFiltercondition.EntitySn)) { EmptyInputEnable = true, EmptyInputValue = 0 };
            entitySnInput.SetPlaceHolder(GetString(LogField.Entity))
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
            List<Bentity> bentities = new List<Bentity>();
            foreach(Bentity bentity in Service<IBentityService>().GetModels(RunningContext))
            {
                if (bentity.Entity.HasIdField)
                {
                    bentities.Add(bentity);
                }
            }
            bentities.Sort(PrimaryMetaModel.CreateComparison<Bentity>(RunningContext));
            foreach (Bentity bentity in bentities)
            {
                entitySnInput.DataList.Add(new ControlDataItem<int>(bentity.GetDesigningDisplayName(RunningContext), bentity.Entity.Sn));
            }

            // DataId
            new PropertyCombInput<DmFiltercondition>(nameof(DmFiltercondition.DataId)) { EmptyInputEnable = true, EmptyInputValue = Comb.Empty }
                .SetPlaceHolder(GetString(LogField.DataId))
                .AddStyle(HtmlStyle.Width, 21)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        protected override void OnTableCreated(Table table)
        {
            // Date
            table.ColumnWith<LogDateView>(GetString(LogField.Date), null).AddAllCss(TextCssName.TextCenter);
            // Thread
            CreateColumn(table, GetString(LogField.Thread), CommonPersistence.FIELD_THREAD).AddAllCss(TextCssName.TextCenter);
            // RequestId
            CreateColumn(table, GetString(LogField.TraceId), CommonPersistence.FIELD_TRACE_ID).AddAllCss(TextCssName.TextCenter);
            // Entity
            CreateColumn(table, GetString(LogField.Entity), DmPersistence.FIELD_ENTITY, value =>
            {
                int entitySn = (int)value;
                Bentity bentity;
                if (Service<IBentityService>().TryGet(entitySn, out bentity))
                {
                    return bentity.GetDesigningDisplayName(RunningContext);
                }
                else
                {
                    return entitySn;
                }
            });
            // DataId
            CreateColumn(table, GetString(LogField.DataId), DmPersistence.FIELD_DATA_ID, value => value.ToString());
            // DataStatus
            CreateEnumColumn<DataStatus>(table, GetString(LogField.DataStatus), DmPersistence.FIELD_DATA_STATUS)
                .AddAllCss(TextCssName.TextCenter);

            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<DmLogDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<DmFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }
    }
}