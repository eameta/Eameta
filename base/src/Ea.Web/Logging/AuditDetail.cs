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
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("81758403-a9e9-454b-9d21-f976f983e0ae")] //03847581e9a94b459d21f976f983e0ae
    internal sealed class AuditDetail : AbstractLogDetail<AuditFiltercondition, IAuditInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle("时间 (UTC)");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_DATE)
            {
                ValueHandler = value => new DateTime((long)value, DateTimeKind.Utc).ToString("yyyy-MM-dd HH:mm:ss") + " UTC"
            });

            cellPanel.CreateFormTitle("主体 (账号)");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_USER_KEY));

            cellPanel.CreateFormTitle("主体 (会话)");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, CommonPersistence.FIELD_IDENTITY_ID));

            cellPanel.CreateFormTitle("客体类型");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_TARGET_TYPE));

            cellPanel.CreateFormTitle("客体标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_TARGET_ID))
                .SetColspan(5);

            cellPanel.CreateFormTitle("来源 IP");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, RequestPersistence.FIELD_IP_ADDRESS));

            cellPanel.CreateFormTitle("类别");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_CATEGORY)
            {
                ValueHandler = value => AuditList.GetCategoryText((int)value)
            });

            cellPanel.CreateFormTitle("结果");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_RESULT)
            {
                ValueHandler = value => AuditList.GetResultText((int)value)
            });

            cellPanel.CreateFormTitle("客户端");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_CLIENT)
            {
                ValueHandler = value => AuditList.GetClientText((int)value)
            });

            cellPanel.CreateFormTitle("客户端标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_CLIENT_KEY));

            cellPanel.CreateFormTitle("耗时(ms)");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_DURATION));

            cellPanel.CreateFormTitle("表");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_ENTITY)
            {
                ValueHandler = value =>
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
                }
            });

            cellPanel.CreateFormTitle("操作");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_ACTION)
            {
                ValueHandler = value => AuditList.GetActionText((int)value)
            });

            cellPanel.CreateFormTitle("数据状态");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_DATA_STATUS)
            {
                ValueHandler = value =>
                {
                    int dataStatus = (int)value;
                    return dataStatus < 0 ? String.Empty : GetString(Enum.ToObject(typeof(DataStatus), dataStatus));
                }
            });

            cellPanel.CreateFormTitle("数量");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_QUANTITY));

            cellPanel.CreateFormTitle("数据ID");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_DATA_ID))
                .SetColspan(5);

            cellPanel.CreateFormTitleTop("细节");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, AuditPersistence.FIELD_DETAIL)).AddCss(HtmlPreCssName.Wrapable))
                .SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);
        }
    }
}
