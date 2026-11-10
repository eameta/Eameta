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
