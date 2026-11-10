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
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 流程实例数据面板（动态）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [Children]
    [GuidAttribute("7dd18903-20dc-4694-9c31-c2cd855cd123")] //0389d17ddc2094469c31c2cd855cd123
    public sealed class WorkflowInstanceDataPanel: AbstractHtmlElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public WorkflowInstanceDataPanel(): base(HtmlTag.Div, DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 用于设计时获取对应流程
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Workflow))]
        public Comb WorkflowId
        {
            get;
            set;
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
            if (!workflowInstance.DataKey.IsEmpty)
            {
                Edata data = Inquiry.Get(RunningContext, workflowInstance.DataKey);
                current.Set(data);
            }
            current.Set(workflowInstance.Workflow.BentityRuntimeAccess);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            Workflow workflow = GetWorkflow(parent);
            BentityAppearance bentityAppearance = Service<IBentityAppearanceService>().Get(workflow.EntityName);
            current.Add<Edata>(bentityAppearance.Bentity.ToSpecs());
            current.Add<BentityRuntimeAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResource"></param>
        /// <returns></returns>
        private Workflow GetWorkflow(DataResource dataResource)
        {
            Workflow workflow;
            if (dataResource != null && dataResource.Items.Contains<WorkflowInstance>(string.Empty))
            {
                workflow = dataResource.Items.Get<WorkflowInstance>(String.Empty).GetSpec<Workflow>();
            }
            else
            {
                workflow = Service<IWorkflowService>().Get(WorkflowId);
            }
            return workflow;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRender()
        {
            base.PreRender();

            WorkflowInstance workflowInstance = DataContext.Get<WorkflowInstance>();
            if (workflowInstance.DataKey.IsEmpty)
            {
                SetVisible(false);
                return;
            }

            EnsureChildControls();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateChildControls()
        {
            // 自定义控件布局的设计情况下已经加载过布局，所以不重复加载
            // 但在页面布局设计时，需要加载，所以这里判断是否为空
            if (IsDesigningControl && Controls.Count > 0)
            {
                return;
            }

            Workflow workflow = GetWorkflow(DataResource);

            // 加载布局
            SnippetPresence snippetPresence = workflow.GetDataPresence(RunningContext);
            snippetPresence.Load(RunningContext, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModels"></param>
        protected override void FindMetaModels(IRunningContext runningContext, List<IMetaModel> metaModels)
        {
            base.FindMetaModels(runningContext, metaModels);

            Workflow workflow = GetWorkflow(DataResource);
            metaModels.Add(workflow);

            SnippetPresence snippetPresence = workflow.GetDataPresence(RunningContext);
            metaModels.Add(snippetPresence);
        }
    }
}
