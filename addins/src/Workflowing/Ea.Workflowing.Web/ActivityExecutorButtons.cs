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

using Ea.Acting;
using Ea.Data;
using Ea.Globalization;
using Ea.Net;
using Ea.UI;
using Ea.Web;
using Ea.Web.Css;
using Ea.Web.Data;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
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
    /// 
    /// </summary>
    [XmlSerializable]
    [Childfree]
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Modify))]
    [GuidAttribute("7ce19603-9a00-47d3-978e-d8c94908ae0c")] //0396e17c009ad347978ed8c94908ae0c
    public sealed class ActivityExecutorButtons: ModifyOperationButton, INamingContainer, IPostBackEventHandler
    {
        private HtmlClientButton agreeButton;
        private HtmlClientButton refuseButton;
        private HtmlClientButton noneButton;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool ContentAsHtml { get => false; set => base.ContentAsHtml = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool ContentEvaluable { get => false; set => base.ContentEvaluable = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override HtmlContentPosition ContentPosition { get => base.ContentPosition; set => base.ContentPosition = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string DesigningContent { get => base.DesigningContent; set => base.DesigningContent = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsHiddenIfEmpty { get => false; set => base.IsHiddenIfEmpty = value; }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRender()
        {
            base.PreRender();

            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(RunningContext);
            Edata data = DataContext.Get<Edata>(DataName);

            Comb workflowId = data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
            Workflow workflow = Service<IWorkflowService>().Get(workflowId);
            Comb activityId = data.GetComb(bentitySpec.ActivityIdBfield.EntityFieldName);
            Activity activity = workflow.Activities.Get(activityId);

            // 非人工节点时隐藏控件
            if (!activity.IsManual())
            {
                SetVisible(false);
                return;
            }

            EnsureChildControls();

            if (activity is ManualActivity manualActivity)
            {
                if (manualActivity.ManualType == ManualType.AgreeOrRefuse)
                {
                    noneButton.Visible = false;
                }
                else if (manualActivity.ManualType == ManualType.Done)
                {
                    agreeButton.Visible = false;
                    refuseButton.Visible = false;
                }
            }
            else
            {
                // 前加签和后加签
                noneButton.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            RenderChildren(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildrenOnDesigning(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(GetString(GetType()), writer);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateChildControls()
        {
            Controls.Add(agreeButton = CreateButton(ActivityWorkItemResult.Agree, GetString(ActivityWorkItemResult.Agree)));
            agreeButton.AddCss(BtnCssName.BtnSuccess);
            Controls.Add(refuseButton = CreateButton(ActivityWorkItemResult.Refuse, GetString(ActivityWorkItemResult.Refuse)));
            refuseButton.AddCss(BtnCssName.BtnDanger);
            Controls.Add(noneButton = CreateButton(ActivityWorkItemResult.None, GetString(ManualType.Done)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void ValidateEventArgument(string eventArgument)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(RunningContext);
            ActivityWorkItemResult result = Plain.DeserializeEnum<ActivityWorkItemResult>(eventArgument);
            Edata data = DataContext.Get<Edata>(DataName);
            data[bentitySpec.ResultBfield.EntityFieldName] = result;

            base.OnPostBackEventRaised(eventArgument);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <param name="displayName"></param>
        /// <returns></returns>
        private HtmlClientButton CreateButton(ActivityWorkItemResult result, string displayName)
        {
            HtmlClientButton button = new HtmlClientButton();

            foreach (CssNameItem cssNameItem in CssName.Items)
            {
                button.CssName.Add(cssNameItem);
            }

            foreach (var styleItem in Style.Properties)
            {
                button.AddAttribute(styleItem.Name, styleItem.Value);
            }

            button.SetContent(displayName ?? GetString(result) ?? result.ToString());
            button.AddAttribute(HtmlAttribute.Onclick, Script.GetPostBackJs(Kernel.Plain.Serialize(result)));
            return button;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(new EnumText(WorkflowUsualText.ActivityComplete));
        }
    }
}
