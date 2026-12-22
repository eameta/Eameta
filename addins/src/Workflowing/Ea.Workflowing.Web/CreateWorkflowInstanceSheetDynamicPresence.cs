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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 发起流程实例基础表单
    /// </summary>
    [GuidAttribute("37c28903-7559-4b96-8368-26f787ce7147")] //0389c2375975964b836826f787ce7147
    sealed class CreateWorkflowInstanceSheetDynamicPresence : AbstractDynamicPresence<FormPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, FormPanel root)
        {
            Kernel kernel = runningContext.Kernel;
            root.AddCss(SpacingCssName.MB2, LayoutCssName.Row, LayoutCssName.G2);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            // 标题
            FormGroup subjectFormGroup = new FormGroup()
                .SetColspanXl(12)
                .AppendTo<FormGroup>(root.Controls);
            subjectFormGroup.Label.Add(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.SubjectBfieldName));
            subjectFormGroup.Body.Add(new TextBfieldInput() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.SubjectBfieldName });

            // 发起人
            FormGroup sponsorFormGroup = new FormGroup()
                .SetColspanXl(12)
                .AppendTo<FormGroup>(root.Controls);
            sponsorFormGroup.Label.Add(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.SponsorBfieldName));
            sponsorFormGroup.Body.Add(new BiciteBfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.SponsorBfieldName });
        }
    }
}
