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
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Operational;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 字段权限范围编辑
    /// </summary>
    public class AuthorizeBfieldPurviewRightEdit : Control
    {
        private readonly HtmlDiv container;
        private readonly HtmlLabel bfieldNameLabel;
        private readonly HtmlInputCheckBox readCheckBox;
        private readonly HtmlInputCheckBox addCheckBox;
        private readonly HtmlInputCheckBox modifyCheckBox;

        /// <summary>
        /// 
        /// </summary>
        public AuthorizeBfieldPurviewRightEdit()
        {
            container = new HtmlDiv().AddCss(FormCssName.FormCheck, FormCssName.FormCheckInline, "ea-authorize-bfield").AppendTo<HtmlDiv>(Controls);
            container.Controls.Add(bfieldNameLabel = Create<HtmlLabel>().AddCss(FormCssName.FormCheckLabel, SpacingCssName.ME3).As<HtmlLabel>());
            container.Controls.Add((readCheckBox = new HtmlInputCheckBox()).WrapLabel("读", true).AddCss(SpacingCssName.ME3));
            container.Controls.Add((addCheckBox = new HtmlInputCheckBox()).WrapLabel("新增", true).AddCss(SpacingCssName.ME3));
            container.Controls.Add((modifyCheckBox = new HtmlInputCheckBox()).WrapLabel("修改", true).AddCss(SpacingCssName.ME3));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Module module = DataContext.Get<Module>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            Bfield bfield = DataContext.Get<Bfield>();

            ModuleRight moduleRight;
            if (roleRight.Modules.TryGet(bfield.Parent.Module.Id, out moduleRight))
            {
                BentityPurviewValue bentityPurviewValue;
                if (moduleRight.BentityPurviews.TryGet(bfield.Parent.EntityName, out bentityPurviewValue))
                {
                    BfieldPurviewValue bfieldPurviewView;
                    if (bentityPurviewValue.Fields.TryGet(bfield.Name, out bfieldPurviewView))
                    {
                        readCheckBox.InitialChecked = (bfieldPurviewView.Types & BfieldPurviewTypes.Read) > 0;
                        addCheckBox.InitialChecked = (bfieldPurviewView.Types & BfieldPurviewTypes.Add) > 0;
                        modifyCheckBox.InitialChecked = (bfieldPurviewView.Types & BfieldPurviewTypes.Modify) > 0;
                    }
                }
            }

            bfieldNameLabel.SetContent(bfield.DisplayName.Get(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Bfield bfield = DataContext.Get<Bfield>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            BfieldPurviewTypes bfieldPurviewTypes = BfieldPurviewTypes.None;
            if (readCheckBox.IsChecked())
            {
                bfieldPurviewTypes |= BfieldPurviewTypes.Read;
            }
            if (addCheckBox.IsChecked())
            {
                bfieldPurviewTypes |= BfieldPurviewTypes.Add;
            }
            if (modifyCheckBox.IsChecked())
            {
                bfieldPurviewTypes |= BfieldPurviewTypes.Modify;
            }
            roleRight.EnsureBfieldPurivewValue(bfield).Types = bfieldPurviewTypes;
        }
    }
}
