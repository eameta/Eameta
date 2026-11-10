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
using Ea;
using Ea.Data;
using Ea.Workflowing.Runtime;
using Ea.Authentication;
using Ea.Web.Mold;
using Ea.Workflowing.Persistent;
using Ea.Authorization;
using Ea.Workflowing.Web.Properties;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [QueryString(WebParms.WORK_ITEM, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Workflowing_Web_WebParams_wit))]
    [ResponderExtension(typeof(ActivityInstanceProcessResponderExtension))]
    [XmlSerializable]
    [GuidAttribute("e2109103-6bf5-4b7a-9ba6-a3fc65d62f88")] //039110e2f56b7a4b9ba6a3fc65d62f88
    public sealed class ActivityInstanceProcess : AbstractActivityInstancePage<ActivityInstanceProcessResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Comb workItemId = QueryString.Get<Comb>(WebParms.WORK_ITEM);
            ActivityInstance activityInstance = current.Get<ActivityInstance>();
            ActivityWorkItem workItem = activityInstance.WorkItems.Get(workItemId);
            current.Set<ActivityWorkItem>(workItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ActivityWorkItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRender()
        {
            base.PreRender();

            ActivityWorkItem activityWorkItem = DataContext.Get<ActivityWorkItem>();

            if (activityWorkItem is ActivityExecutor)
            {
                PageTitle = string.Format(Resources.TypeRes_Ea_Workflowing_Web_ActivityInstanceProcess0, GetString(WorkflowUsualText.ActivityExecute));
            }
            else
            {
                PageTitle = string.Format(Resources.TypeRes_Ea_Workflowing_Web_ActivityInstanceProcess0, GetString(WorkflowUsualText.ActivityCc));
            }

            ActivityInstance activityInstance = DataContext.Get<ActivityInstance>();
            PageSubtitle = activityInstance.Activity.DisplayName.Get(RunningContext);

            if (!activityInstance.Executors.Contains(Principal.Current.Identity.UserKey))
            {
                // 不是相关人员

            }

            if (activityInstance.Status != ActivityInstanceStatus.Active)
            {
                //
            }

        }
    }
}
