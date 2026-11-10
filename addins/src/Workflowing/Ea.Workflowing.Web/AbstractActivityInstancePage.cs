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
using Ea.Authentication;
using Ea.Web.Mold;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Web.Properties;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(WebParms.ACTIVITY_INSTANCE, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Workflowing_Web_WebParams_ai))]
    [QueryString(WebParms.ACTIVITY, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Workflowing_Web_WebParams_a))]
    public abstract class AbstractActivityInstancePage<T> : AbstractWorkflowInstancePage<T> where T: WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Activity GetActivity()
        {
            if (IsDesigningControl)
            {
                // 设计时没有QueryString，故而新建节点作为设计替代用
                ManualActivity activity = new ManualActivity();
                return activity;
            }
            return GetWorkflow().Activities.Get(QueryString.Get<Comb>(WebParms.ACTIVITY));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            WorkflowInstance workflowInstance = current.Get<WorkflowInstance>();
            current.Set(workflowInstance.Activities.Get(QueryString.Get<Comb>(WebParms.ACTIVITY_INSTANCE)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ActivityInstance>(GetActivity()); 
        }
    }
}
