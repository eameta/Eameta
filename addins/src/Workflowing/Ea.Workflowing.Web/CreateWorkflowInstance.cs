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
using Ea.Expressive;
using Ea.Web;
using Ea.Web.Mold.Data;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using log4net.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(CreateWorkflowInstanceResponderExtension))]
    [XmlSerializable]
    [QueryString(WebParms.WORKFLOW, typeof(Comb), true)]
    [QueryString(WebParms.DATA_KEY, typeof(DataKey), false)]
    [GuidAttribute("f9bc8903-c747-4e4c-bed8-2e3c3024469e")] //0389bcf947c74c4ebed82e3c3024469e
    public class CreateWorkflowInstance : AbstractAdd<CreateWorkflowInstanceResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Workflow workflow = Service<IWorkflowService>().Get(QueryString.Get<Comb>(WebParms.WORKFLOW));
            current.Set(workflow);

            WorkflowBentitySpec workflowBentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);

            // 填初始值
            Edata workflowData = current.Get<Edata>();

            workflowData[workflowBentitySpec.WorkflowIdBfield.EntityFieldName] = workflow.Id;
            workflowData[workflowBentitySpec.WorkflowOriginalIdBfield.EntityFieldName] = workflow.OriginalId;
            workflowData.SetDataKey(workflowBentitySpec.SponsorBfield.EntityBicite, Principal.Current.Identity.UserKey);
            workflowData[workflowBentitySpec.SponsorNameBfield.EntityFieldName] = Inquiry.GetToken(RunningContext, Principal.Current.Identity.UserKey);
            // 启动实例
            workflowData[workflowBentitySpec.TriggerStartBfield.EntityFieldName] = 1;

            // 获取表单
            DataKey dataDataKey;
            if (QueryString.TryGet(WebParms.DATA_KEY, out dataDataKey))
            {
                workflowData.SetDataKey(workflowBentitySpec.DataBfield.EntityBicite, dataDataKey);
            }

            // 标题
            if (workflow.SubjectBuilding != null && !workflow.SubjectBuilding.IsEmpty)
            {
                ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, workflow.ExpressionResource);
                if (!dataDataKey.IsEmpty)
                {
                    expressionContext.VariableSources.Set(workflow.Data.GlobalName, Inquiry.Get(RunningContext, dataDataKey));
                    workflowData[workflowBentitySpec.SubjectBfield.EntityFieldName] = workflow.SubjectBuilding.Build(RunningContext, expressionContext);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Workflow>();
        }
    }
}
