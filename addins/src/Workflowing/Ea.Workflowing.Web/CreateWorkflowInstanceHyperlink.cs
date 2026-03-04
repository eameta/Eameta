using Ea.Data;
using Ea.Web;
using Ea.Web.Data;
using Ea.Web.UI;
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
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Entity)]
    [GuidAttribute("f4bd8903-f564-4b93-b5d2-076c0c43cae3")] //0389bdf464f5934bb5d2076c0c43cae3
    public sealed class CreateWorkflowInstanceHyperlink: AbstractHtmlA, IEntityControl, IDataControl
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

            Edata data = DataContext.Get<Edata>(DataName);

            Workflow satisfied = null;
            bool more = false;
            foreach(Workflow workflow in Service<IWorkflowService>().GetAll(WorkflowPublishingStatus.Released))
            {
                if (workflow.IsSatisfied(RunningContext, data))
                {
                    if (satisfied == null)
                    {
                        satisfied = workflow;
                    }
                    else
                    {
                        more = true;
                        break;
                    }
                }
            }

            if (more)
            {
                // 多个流程符合条件，进入选择页面
                Href = UrlBuilder.Create<CreateWorkflowInstanceSelect>(Kernel)
                    .Add(WebParms.DATA_KEY, data.DataKey)
                    .ToAbsoluteUrl(RunningContext, Request);
            }
            else if (satisfied != null)
            {
                // 仅有一个符合
                Href = UrlBuilder.Create<CreateWorkflowInstance>(Kernel)
                    .Add(WebParms.WORKFLOW, satisfied.Id)
                    .Add(WebParms.DATA_KEY, data.DataKey)
                    .ToAbsoluteUrl(RunningContext, Request);
            }
            else
            {
                // 都不符合
                Visible = false;
            }
        }
    }
}
