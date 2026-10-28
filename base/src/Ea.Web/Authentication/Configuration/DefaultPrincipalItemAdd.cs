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

using System.Net;
using System.Runtime.InteropServices;
using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("b24a6f19-53c7-4d0e-9a71-8f2c6e05d3b8")] //19f6ab24c7530e4d9a718f2c6e05d3b8
    internal sealed class DefaultPrincipalItemAdd : AbstractConfigurationSectionPage<AuthenticationConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new DefaultPrincipalItem());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DefaultPrincipalItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Add0, GetString<DefaultPrincipalItem>());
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

            cellPanel.CreateFormTitle("当前访问IP");
            cellPanel.CreateFormContent(new HtmlText(Request.Ip.ToString()));

            // 登录账号（缺省身份以此账号免登录进入）
            cellPanel.CreateFormTitle(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.LoginableId)));
            cellPanel.CreateFormContent(new PropertyUserKeySelect<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.LoginableId)));

            cellPanel.CreateFormTitle(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.BeginIp)));
            cellPanel.CreateFormContent(new PropertyIpAddressInput<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.BeginIp)));

            cellPanel.CreateFormTitle(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.EndIp)));
            cellPanel.CreateFormContent(new PropertyIpAddressInput<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.EndIp))
            {
                EmptyInputEnable = true,
                EmptyInputValue = IPAddress.None
            });

            cellPanel.CreateFormTitle(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.Comment)));
            cellPanel.CreateFormContent(new PropertyStringInput<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.Comment)));

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AddSubmit(Save)
                .AppendTo(bottom.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Save(object sender, ButtonEventArgs args)
        {
            Collect();
            DefaultPrincipalItem item = DataContext.Get<DefaultPrincipalItem>();
            if (item.EndIp == null || item.EndIp.Equals(IPAddress.None))
            {
                item.EndIp = item.BeginIp;
            }

            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            ac.DefaultPrincipals.Items.Add(item);
            Transact($"设置配置：为“{GetString<AuthenticationConfiguration>()}”添加“{GetString<DefaultPrincipalItem>()}({item.Inspect})”。", ac.Save);
        }
    }
}
