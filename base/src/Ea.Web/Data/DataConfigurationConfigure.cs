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
using Ea.Web.Configuration;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(DataConfiguration))]
    [GuidAttribute("fbb78c03-8caf-41f0-8402-ff43ada93bd0")] //038cb7fbaf8cf0418402ff43ada93bd0
    sealed class DataConfigurationConfigure : AbstractConfigurationConfigure<DataConfiguration>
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

            cellPanel.CreateFormTitle(GetPropertyString<DataConfiguration>(nameof(DataConfiguration.EnableLog)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<DataConfiguration>(nameof(DataConfiguration.EnableLog)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<DataConfiguration>(nameof(DataConfiguration.LogThresholdMilliseconds)));
            cellPanel.CreateFormContent(new PropertyInt32Input<DataConfiguration>(nameof(DataConfiguration.LogThresholdMilliseconds)));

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
            DataConfiguration configuration = DataContext.Get<DataConfiguration>();
            Transact($"设置配置：{GetString<DataConfiguration>()}。", configuration.Save);
        }
    }
}
