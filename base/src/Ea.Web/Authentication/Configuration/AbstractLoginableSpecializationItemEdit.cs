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

using System.Runtime.InteropServices;
using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Configuration;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractLoginableSpecializationItemEdit : AbstractConfigurationSectionPage<AuthenticationConfiguration>
    {
        PropertyBooleanCheck<LoginableSpecializationItem> isDesignersEdit;
        HtmlDiv isDesignerText;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<LoginableSpecializationItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            if (Principal.Current.IsInRole(SystemRoles.Diagnosticians))
            {
                isDesignersEdit.Visible = true;
                isDesignerText.Visible = false;
            }
            else
            {
                isDesignersEdit.Visible = false;
                isDesignerText.Visible = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.LoginableId)));
            cellPanel.CreateFormContent(new PropertyUserKeySelect<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.LoginableId)));

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsAdministrators)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsAdministrators)) { UsualMeaning = BooleanMeaning.YesNo });

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsSuperAdministrators)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsSuperAdministrators)) { UsualMeaning = BooleanMeaning.YesNo });

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsDesigners)));
            cellPanel.CreateFormContent(isDesignersEdit = new PropertyBooleanCheck<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsDesigners))
            {
                UsualMeaning = BooleanMeaning.YesNo
            },
            (isDesignerText = new HtmlDiv()).SetContent($"本项仅允许{GetString(SystemRoles.Diagnosticians)}设置").AddCss(FormCssName.FormText));

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.PasswordLocked)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.PasswordLocked)) { UsualMeaning = BooleanMeaning.YesNo });

            cellPanel.CreateFormTitle(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.SessionSharing)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.SessionSharing)) { UsualMeaning = BooleanMeaning.PermitForbid2 });

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AddSubmit(Save)
                .AppendTo(bottom.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected void Collect(LoginableSpecializationItem item)
        {
            if (!Principal.Current.IsInRole(SystemRoles.Diagnosticians))
            {
                item.IsDesigners = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        protected abstract void Save(object sender, ButtonEventArgs args);
    }
}