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
using Ea.Extensive;
using Ea.Meta;
using Ea.Web.Configuration;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(KernelConfiguration))]
    [GuidAttribute("d86c9803-bf4d-47e4-8e20-8efef9fd1cca")] //03986cd84dbfe4478e208efef9fd1cca
    sealed class KernelConfigurationConfigure : AbstractConfigurationConfigure<KernelConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<KernelConfiguration>(nameof(KernelConfiguration.DesignStoreType)));
            cellPanel.CreateFormContent(new PropertyEnumSelect<KernelConfiguration, MetaStoreType>(nameof(KernelConfiguration.DesignStoreType)));

            cellPanel.CreateFormTitle(GetPropertyString<KernelConfiguration>(nameof(KernelConfiguration.DataIslandCacheSizeLimit)));
            cellPanel.CreateFormContent(new PropertyInt64Input<KernelConfiguration>(nameof(KernelConfiguration.DataIslandCacheSizeLimit)));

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
            KernelConfiguration configuration = DataContext.Get<KernelConfiguration>();
            Transact($"设置配置：{GetString<KernelConfiguration>()}。", configuration.Save);
        }
    }
}
