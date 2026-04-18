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

using Ea.Authorization;
using Ea.Data;
using Ea.Web;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 发起前加签
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Entity)]
    [GuidAttribute("b1939603-0964-478a-9fba-99e27faeb557")] //039693b164098a479fba99e27faeb557
    public sealed class AddPreManualActivityHyperlink: AbstractHtmlA, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Edata data = DataContext.Get<Edata>(DataName);
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(RunningContext);
            if (data.EntityName != bentitySpec.EntityName)
            {
                SetVisible(false);
                return;
            }

            bool isActive = data.GetBoolean(bentitySpec.IsActiveBfield.EntityFieldName);
            bool isCompleted = data.GetBoolean(bentitySpec.IsCompletedBfield.EntityFieldName);
            bool isInvalid = data.GetBoolean(bentitySpec.IsInvalidBfield.EntityFieldName);
            Comb workflowInstanceId = data.GetComb(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName);
            Comb activityInstanceId = data.GetComb(bentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName);

            // 已激活、未失效且未完成
            if (isActive && !isInvalid && !isCompleted)
            {
                WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, workflowInstanceId);
                // 当前节点
                ActivityInstance activityInstance = workflowInstance.Activities.Get(activityInstanceId);
                if (activityInstance.IsPermitPreManualActivity(RunningContext))
                {
                    // 到前加签页面
                    Href = UrlBuilder.Create<AddPreManualActivity>(Kernel)
                        .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                        .Add(WebParms.ACTIVITY_INSTANCE, activityInstanceId)
                        .Add(WebParms.WORK_ITEM, data.Id)
                        .ToAbsoluteUrl(RunningContext, Request);
                }
            }

            if (string.IsNullOrEmpty(Href))
            {
                SetVisible(false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            SetContent(runningContext.GetString(ActivityType.PreManual));
        }
    }
}
