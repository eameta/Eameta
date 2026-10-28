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
    /// 权限点权限编辑
    /// </summary>
    public class AuthorizePurviewPointPanel : Control
    {
        private readonly HtmlDiv labelEdit;
        private readonly HtmlLabel label;
        private readonly HtmlInputCheckBox checkBox;
        private readonly HtmlInputRadio radio;

        /// <summary>
        /// 
        /// </summary>
        public AuthorizePurviewPointPanel(): base(DataResourceCreatingType.InheritClearMulti)
        {
            // 权限点权限选取
            labelEdit = new HtmlDiv().AddCss(FormCssName.FormCheck, "ea-authorize-purviewpoint").AppendTo<HtmlDiv>(Controls);
            labelEdit.Controls.Add(checkBox = new ());
            labelEdit.Controls.Add(radio = new ());
            labelEdit.Controls.Add(label = Create<HtmlLabel>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Module module = DataContext.Get<Module>();
            PurviewPoint purviewPoint = DataContext.Get<PurviewPoint>();
            RoleRight roleRight = DataContext.Get<RoleRight>();

            if (purviewPoint.IsExclusive)
            {
                label.ForControl = radio;
                radio.Name = purviewPoint.Parent.Id.ToString();
                radio.Value = radio.UniqueId;
                checkBox.Visible = false;
            }
            else
            {
                label.ForControl = checkBox;
                radio.Visible = false;
            }

            labelEdit.AddAttribute("ea-id", purviewPoint.Id.ToString());
            labelEdit.AddAttribute("ea-parent-id", purviewPoint.Parent?.Id.ToString());

            ModuleRight moduleRight;
            if (roleRight.Modules.TryGet(module.Id, out moduleRight))
            {
                PurviewPointRight purviewPointRight;
                if (moduleRight.PurviewPoints.TryGet(purviewPoint.Id, out purviewPointRight))
                {
                    checkBox.InitialChecked = purviewPointRight.Value;
                    radio.InitialChecked = purviewPointRight.Value;
                }
            }

            label.SetContent(purviewPoint.DisplayName.Get(RunningContext))
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(FormCssName.FormCheckLabel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            PurviewPoint purviewPoint = DataContext.Get<PurviewPoint>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            PurviewPointRight purviewPointRight = roleRight.EnsurePurviewPoint(purviewPoint);
            if (purviewPoint.IsExclusive)
            {
                radio.Name = purviewPoint.Parent.Id.ToString();
                radio.Value = radio.UniqueId;
                purviewPointRight.Value = radio.IsChecked();
            }
            else
            {
                purviewPointRight.Value = checkBox.IsChecked();
            }
        }
    }
}
