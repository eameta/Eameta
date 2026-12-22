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
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Web;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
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
    [QueryString(WebParms.DATA_KEY, typeof(DataKey), true)]
    [GuidAttribute("54be8903-e5b4-4bbb-8098-f7696d861cf8")] //0389be54b4e5bb4b8098f7696d861cf8
    public sealed class CreateWorkflowInstanceSelect: AbstractPageControl
    {
        private HtmlSelect<Comb> workflowSelect;
        private DataKey dataKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(dataKey = QueryString.Get<DataKey>(WebParms.DATA_KEY));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DataKey>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            FormPanel sheet = new FormPanel();
            body.Controls.Add(sheet.AddCss(LayoutCssName.Row, LayoutCssName.G2));
            
            FormGroup sheetItem = new FormGroup();
            sheetItem.Label.Add(new HtmlText("选择要发起的流程"));
            sheetItem.Body.Add(workflowSelect = new HtmlSelect<Comb>());
            workflowSelect.NonselectOptionEnable = true;
            workflowSelect.NonselectValueHandler = () => Comb.Empty;
            sheet.Controls.Add(sheetItem);

            // 填充可发起的流程（数据先决条件 + 重复发起限制）
            if (!dataKey.IsEmpty)
            {
                Edata data = Inquiry.Get(RunningContext, dataKey);
                if (data != null)
                {
                    WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
                    foreach (Workflow workflow in Service<IWorkflowService>().GetAll(WorkflowPublishingStatus.Released))
                    {
                        if (bentitySpec.CanStart(RunningContext, workflow, data))
                        {
                            workflowSelect.AddOption(workflow.DisplayName.Get(RunningContext), workflow.Id);
                        }
                    }
                }
            }

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.NextStep));
            bottom.Right.Add(button);
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Comb workflowId = workflowSelect.GetPostBackValue();
            if (workflowId.IsEmpty)
            {
                throw new ValidatingException("请选择要发起的流程！");
            }

            HttpContext.WriteJson4Redirect(RunningContext, UrlBuilder.Create<CreateWorkflowInstance>(Kernel)
                .Add(WebParms.WORKFLOW, workflowId)
                .Add(WebParms.DATA_KEY, DataContext.Get<DataKey>()));
        }
    }
}
