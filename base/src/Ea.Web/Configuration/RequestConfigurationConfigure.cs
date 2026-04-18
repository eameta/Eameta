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
using Ea.Authentication.Configuration;
using Ea.Extensive;
using Ea.Web.UI;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(RequestConfiguration))]
    [GuidAttribute("6dcd7103-c304-4145-a210-f7696ca22ca4")] //0371cd6d04c34541a210f7696ca22ca4
    sealed class RequestConfigurationConfigure : AbstractConfigurationConfigure<RequestConfiguration>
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

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.EnableLog)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<RequestConfiguration>(nameof(RequestConfiguration.EnableLog)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.IsLogRequestHeaders)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<RequestConfiguration>(nameof(RequestConfiguration.IsLogRequestHeaders)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.IsLogRequestBody)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<RequestConfiguration>(nameof(RequestConfiguration.IsLogRequestBody)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.LogRequestBodyMaxLength)));
            cellPanel.CreateFormContent(new PropertyInt32Input<RequestConfiguration>(nameof(RequestConfiguration.LogRequestBodyMaxLength)));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.IsLogResponseHeaders)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<RequestConfiguration>(nameof(RequestConfiguration.IsLogResponseHeaders)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.IsLogResponseBody)));
            cellPanel.CreateFormContent(new PropertyBooleanCheckBox<RequestConfiguration>(nameof(RequestConfiguration.IsLogResponseBody)).WrapLabel(String.Empty, true, true));

            cellPanel.CreateFormTitle(GetPropertyString<RequestConfiguration>(nameof(RequestConfiguration.LogResponseBodyMaxLength)));
            cellPanel.CreateFormContent(new PropertyInt32Input<RequestConfiguration>(nameof(RequestConfiguration.LogResponseBodyMaxLength)));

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
            RequestConfiguration rc = DataContext.Get<RequestConfiguration>();
            Transact($"设置配置：{GetString<RequestConfiguration>()}。", rc.Save);
        }
    }
}
