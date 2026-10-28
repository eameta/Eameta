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
using System.Text;
using Ea.Authorization;
using Ea.Authorization.Data;
using Ea.Data;
using Ea.Operational;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 操作权限编辑
    /// </summary>
    public class AuthorizeOperationPanel: Control
    {
        private readonly HtmlDiv labelCheckBox;
        private readonly HtmlLabel label;
        private readonly HtmlInputCheckBox checkBox;

        /// <summary>
        /// 
        /// </summary>
        public AuthorizeOperationPanel() : base(Ea.Data.DataResourceCreatingType.Inherit)
        {
            // 权限选取
            labelCheckBox = new HtmlDiv().AddCss(FormCssName.FormCheck, "ea-authorize-operation").AppendTo<HtmlDiv>(Controls);
            labelCheckBox.Controls.Add(checkBox = new HtmlInputCheckBox());
            labelCheckBox.Controls.Add(label = Create<HtmlLabel>());
            label.ForControl = checkBox;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Module module = DataContext.Get<Module>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            Operation operation = DataContext.Get<Operation>();

            ModuleRight moduleRight;
            if (roleRight.Modules.TryGet(module.Id, out moduleRight))
            {
                OperationRight operationRight;
                if (moduleRight.Operations.TryGet(operation.Id, out operationRight))
                {
                    checkBox.InitialChecked = operationRight.Value;
                }
            }

            label.SetContent(operation.FullDisplayName.Get(RunningContext))
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(FormCssName.FormCheckLabel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Operation operation = DataContext.Get<Operation>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            roleRight.EnsureOperation(operation).Value = checkBox.IsChecked();
        }
    }
}
