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

using Ea.Web.Responsive;
using Ea.Web;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Data;
using Ea.Workflowing.Runtime;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Web.Properties;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(WebParms.WORKFLOW_INSTANCE, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Workflowing_Web_WebParams_wi))]
    [QueryString(WebParms.WORKFLOW, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Workflowing_Web_WebParams_w))]
    public abstract class AbstractWorkflowInstancePage<T> : AbstractDesignablePageControl<T> where T: WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected Workflow GetWorkflow()
        {
            if (IsDesigningControl)
            {
                // 设计时没有QueryString，故而新建流程作为设计替代用
                Workflow workflow = Workflow.CreateSample(RunningContext);
                return workflow;
            }
            return Service<IWorkflowService>().Get(QueryString.Get<Comb>(WebParms.WORKFLOW));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            Edata data = Inquiry.Get(RunningContext, bentitySpec.EntityName, QueryString.Get<Comb>(WebParms.WORKFLOW_INSTANCE));
            current.Set(data);
            WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, data);
            current.Set(workflowInstance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            current.Add<WorkflowInstance>(GetWorkflow()).Add<Edata>(string.Empty, bentitySpec.Bentity.DisplayName, bentitySpec.Bentity.ToSpecs()); 
        }
    }
}
