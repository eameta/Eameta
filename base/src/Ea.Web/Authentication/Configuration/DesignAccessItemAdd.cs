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
    [GuidAttribute("3d727903-6061-491a-8ff8-6077fb6dc90d")] //0379723d61601a498ff86077fb6dc90d
    internal sealed class DesignAccessItemAdd : AbstractConfigurationSectionPage<AuthenticationConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new DesignAccessItem());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DesignAccessItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Add0, GetString<DesignAccessItem>());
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

            cellPanel.CreateFormTitle(GetPropertyString<DesignAccessItem>(nameof(DesignAccessItem.BeginIp)));
            cellPanel.CreateFormContent(new PropertyIpAddressInput<DesignAccessItem>(nameof(DesignAccessItem.BeginIp)));

            cellPanel.CreateFormTitle(GetPropertyString<DesignAccessItem>(nameof(DesignAccessItem.EndIp)));
            cellPanel.CreateFormContent(new PropertyIpAddressInput<DesignAccessItem>(nameof(DesignAccessItem.EndIp))
            {
                EmptyInputEnable = true,
                EmptyInputValue = IPAddress.None
            });

            cellPanel.CreateFormTitle(GetPropertyString<DesignAccessItem>(nameof(DesignAccessItem.Comment)));
            cellPanel.CreateFormContent(new PropertyStringInput<DesignAccessItem>(nameof(DesignAccessItem.Comment)));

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
            DesignAccessItem item = DataContext.Get<DesignAccessItem>();
            if (item.EndIp == IPAddress.None)
            {
                item.EndIp = item.BeginIp;
            }
            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            ac.DesignAccess.Items.Add(item);
            Transact($"设置配置：为“{GetString<AuthenticationConfiguration>()}”添加“{GetString<DesignAccessItem>()}({item.BeginIp})”。", ac.Save);
        }
    }
}