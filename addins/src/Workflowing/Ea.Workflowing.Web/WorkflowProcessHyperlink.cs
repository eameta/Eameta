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
    /// 流程处理链接（处理：主办、协办、抄送，都不符合时隐藏）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Entity)]
    [GuidAttribute("07e09603-834e-489c-9922-13fe2c6cade9")] //0396e0074e839c48992213fe2c6cade9
    public sealed class WorkflowProcessHyperlink: AbstractHtmlA, IEntityControl, IDataControl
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
        protected override void PreRendering()
        {
            base.PreRendering();

            Visible = false;

            Edata data = DataContext.Get<Edata>(DataName);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            WorkflowInstanceStatus status = data.GetEnum<WorkflowInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);

            if (status == WorkflowInstanceStatus.Active)
            {
                Comb workflowId = data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
                Comb workflowInstanceId = data.Id;
                // 到处理页面
                WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, data);
                ActivityWorkItem activityWorkItem = workflowInstance.GetActivedUnfiredWorkItem(Principal.Current.Identity.UserKey);
                if (activityWorkItem != null)
                {
                    Visible = true;
                    Href = UrlBuilder.Create<ActivityInstanceProcess>(Kernel)
                        .Add(WebParms.WORKFLOW, workflowId)
                        .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                        .Add(WebParms.ACTIVITY, activityWorkItem.ActivityInstance.ActivityId)
                        .Add(WebParms.ACTIVITY_INSTANCE, activityWorkItem.ActivityInstance.Id)
                        .Add(WebParms.WORK_ITEM, activityWorkItem.Id)
                        .ToAbsoluteUrl(RunningContext, Request);
                    SetContent("主办");
                    return;
                }
            }
        }
    }
}
