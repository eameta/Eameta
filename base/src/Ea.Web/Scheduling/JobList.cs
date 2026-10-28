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

using System;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Scheduling;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("84257c03-bcf2-4873-9d70-362eb458b522")] //037c2584f2bc73489d70362eb458b522
    internal sealed class JobList : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);
            TableClientFilterInput.CreateInline().AppendTo(head.Right);
            new ResumeAllButton().SetFollowupAction(ButtonFollowupAction.None).AppendTo(head.Right);
            new PauseAllButton().SetFollowupAction(ButtonFollowupAction.None).AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            RequestedTabControl tabControl = new RequestedTabControl() { EnablePostBack = true};
            tabControl.Create(GetString(UsualJobGroup.Polling), new PollingJobPane());
            tabControl.Create(GetString(UsualJobGroup.Schedule), new ScheduleJobPane());

            body.Controls.Add(tabControl);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
        }

        #region 内嵌类

        /// <summary>
        /// 
        /// </summary>
        private sealed class PauseAllButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public PauseAllButton()
            {
                AddCss(BtnCssName.Btn, BtnCssName.BtnDanger);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();
                SetContent("暂停所有");
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);
                Service<ISchedulerService>().PauseAll();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ResumeAllButton : HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public ResumeAllButton()
            {
                AddCss(BtnCssName.Btn, BtnCssName.BtnSuccess);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();
                SetContent("恢复所有运行");
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);
                Service<ISchedulerService>().ResumeAll();
            }
        }

        #endregion
    }
}