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
    internal sealed class AuditList : AbstractLogList<AuditFiltercondition, IAuditInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected override void OnMdiHeadCreated(MdiHead head)
        {
            head.Right.Add(new AuditBackupSelect());
            base.OnMdiHeadCreated(head);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateOtherQueries(ControlCollection container)
        {
            base.CreateOtherQueries(container);

            // 主体
            new PropertyStringInput<AuditFiltercondition>(nameof(AuditFiltercondition.UserKey)) { EmptyInputEnable = true }
                .SetPlaceHolder("主体")
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 客体类型
            new PropertyStringInput<AuditFiltercondition>(nameof(AuditFiltercondition.TargetType)) { EmptyInputEnable = true }
                .SetPlaceHolder("客体类型")
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 类别
            new PropertyEnumSelect<AuditFiltercondition, AuditCategory>(nameof(AuditFiltercondition.Category)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 结果
            new PropertyEnumSelect<AuditFiltercondition, AuditResult>(nameof(AuditFiltercondition.Result)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 客户端
            new PropertyEnumSelect<AuditFiltercondition, AuditClient>(nameof(AuditFiltercondition.Client)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 操作类型
            new PropertyEnumSelect<AuditFiltercondition, AuditAction>(nameof(AuditFiltercondition.Action)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // 数据状态
            new PropertyEnumSelect<AuditFiltercondition, DataStatus>(nameof(AuditFiltercondition.DataStatus)) { NonselectOptionEnable = true }
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);

            // EntitySn
            PropertyInt32Input<AuditFiltercondition> entitySnInput = new PropertyInt32Input<AuditFiltercondition>(nameof(AuditFiltercondition.EntitySn)) { EmptyInputEnable = true, EmptyInputValue = 0 };
            entitySnInput.SetPlaceHolder(GetString(LogField.Entity))
                .AddStyle(HtmlStyle.Width, 6)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto, PositionCssName.PositionRelative).AppendTo(container).Controls);
            List<Bentity> bentities = new List<Bentity>();
            foreach (Bentity bentity in Service<IBentityService>().GetModels(RunningContext))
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
            new PropertyCombInput<AuditFiltercondition>(nameof(AuditFiltercondition.DataId)) { EmptyInputEnable = true, EmptyInputValue = Comb.Empty }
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
            table.ColumnWith<LogDateView>(GetString(LogField.Date), delegate (LogDateView view)
            {
                view.IsUtc = true;
            }).AddAllCss(TextCssName.TextCenter);
            // 主体
            CreateColumn(table, GetString(LogField.UserKey), CommonPersistence.FIELD_USER_KEY).AddAllCss(TextCssName.TextCenter);
            // 来源 IP
            CreateIpColumn(table, GetString(LogField.IpAddress), RequestPersistence.FIELD_IP_ADDRESS).AddAllCss(TextCssName.TextCenter);
            // 客体
            CreateColumn(table, GetString(LogField.TargetType), AuditPersistence.FIELD_TARGET_TYPE).AddAllCss(TextCssName.TextCenter);
            CreateColumn(table, GetString(LogField.TargetId), AuditPersistence.FIELD_TARGET_ID).AddAllCss(TextCssName.TextCenter);
            // Thread
            CreateColumn(table, GetString(LogField.Thread), CommonPersistence.FIELD_THREAD).AddAllCss(TextCssName.TextCenter);
            // RequestId
            CreateColumn(table, GetString(LogField.TraceId), CommonPersistence.FIELD_TRACE_ID).AddAllCss(TextCssName.TextCenter);
            // Entity
            CreateColumn(table, GetString(LogField.Entity), AuditPersistence.FIELD_ENTITY, value =>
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
            CreateColumn(table, GetString(LogField.DataId), AuditPersistence.FIELD_DATA_ID, value => value.ToString());
            // Action
            // Category
            CreateColumn(table, GetString(LogField.Category), AuditPersistence.FIELD_CATEGORY, value => GetCategoryText((int)value))
                .AddAllCss(TextCssName.TextCenter);
            // Result
            CreateColumn(table, GetString(LogField.Result), AuditPersistence.FIELD_RESULT, value => GetResultText((int)value))
                .AddAllCss(TextCssName.TextCenter);
            // Client
            CreateColumn(table, GetString(LogField.Client), AuditPersistence.FIELD_CLIENT, value => GetClientText((int)value))
                .AddAllCss(TextCssName.TextCenter);
            CreateColumn(table, GetString(LogField.Action), AuditPersistence.FIELD_ACTION, value => GetActionText((int)value))
                .AddAllCss(TextCssName.TextCenter);
            // Quantity
            CreateColumn(table, GetString(LogField.Quantity), AuditPersistence.FIELD_QUANTITY).AddAllCss(TextCssName.TextCenter);
            // Duration
            CreateColumn(table, GetString(LogField.Duration), AuditPersistence.FIELD_DURATION).AddAllCss(TextCssName.TextCenter);
            // DataStatus
            CreateColumn(table, GetString(LogField.DataStatus), AuditPersistence.FIELD_DATA_STATUS, value =>
            {
                int dataStatus = (int)value;
                return dataStatus < 0 ? String.Empty : GetString(Enum.ToObject(typeof(DataStatus), dataStatus));
            }).AddAllCss(TextCssName.TextCenter);

            // 详情
            table.ColumnWith<HtmlA>(GetString(UsualText.Detail), delegate (HtmlA htmlA)
            {
                htmlA.Content = htmlA.GetString(UsualText.Detail);
                htmlA.UsualTarget = AnchorTarget.Modal;
                htmlA.UsualModalSize = ModalSize.ExtraLarge;
                htmlA.AddDataBinding(delegate (DataContext dataContext, AbstractHtmlA a)
                {
                    a.SetResponder<AuditDetail>()
                        .AddParameter(AbstractLogDetail.PARAM_ID, dataContext.Get<SimpleTableRow>().Get<Comb>(CommonPersistence.FIELD_ID))
                        .AddParameter(AbstractLogDetail.PARAM_CONDITION, dataContext.Get<AuditFiltercondition>());
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 4);
        }

        /// <summary>
        /// 操作类型显示文本
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        internal static string GetActionText(int action)
        {
            switch (action)
            {
                case (int)AuditAction.Create:
                    return "新增";
                case (int)AuditAction.Update:
                    return "修改";
                case (int)AuditAction.Delete:
                    return "删除";
                case (int)AuditAction.Import:
                    return "导入";
                case (int)AuditAction.Export:
                    return "导出";
                case (int)AuditAction.Print:
                    return "打印";
                case (int)AuditAction.Login:
                    return "登录";
                case (int)AuditAction.Logout:
                    return "登出";
                case (int)AuditAction.AiCall:
                    return "AI调用";
                case (int)AuditAction.ApiCall:
                    return "接口调用";
                case (int)AuditAction.Query:
                    return "查询";
                case (int)AuditAction.PermissionChange:
                    return "权限变更";
                default:
                    return "其它";
            }
        }

        /// <summary>
        /// 类别显示文本
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        internal static string GetCategoryText(int category)
        {
            switch (category)
            {
                case (int)AuditCategory.Data:
                    return "数据";
                case (int)AuditCategory.Login:
                    return "登录";
                case (int)AuditCategory.Logout:
                    return "登出";
                case (int)AuditCategory.AiCall:
                    return "AI调用";
                case (int)AuditCategory.ApiCall:
                    return "接口调用";
                case (int)AuditCategory.Permission:
                    return "权限";
                default:
                    return "其它";
            }
        }

        /// <summary>
        /// 结果显示文本
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        internal static string GetResultText(int result)
        {
            switch (result)
            {
                case (int)AuditResult.Success:
                    return "成功";
                case (int)AuditResult.Failure:
                    return "失败";
                default:
                    return "未知";
            }
        }

        /// <summary>
        /// 客户端显示文本
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        internal static string GetClientText(int client)
        {
            switch (client)
            {
                case (int)AuditClient.Web:
                    return "网页";
                case (int)AuditClient.OAuth:
                    return "OAuth";
                case (int)AuditClient.Mcp:
                    return "MCP";
                case (int)AuditClient.Job:
                    return "后台任务";
                case (int)AuditClient.Api:
                    return "接口";
                default:
                    return "其它";
            }
        }
    }
}
