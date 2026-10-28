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
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 默认的Mdi桌面（主要用于宣传产品）
    /// </summary>
    [GuidAttribute("0ad77403-3f0a-4dfe-ab5a-d466db2eaa01")] //0374d70a0a3ffe4dab5ad466db2eaa01
    public sealed class MdiHomeDefault : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            body.Controls.Add(Create<HtmlH5>(new HtmlText("配置说明")).AddCss(SpacingCssName.MB4));
            body.Controls.Add(Create<HtmlP>(new Literal("这是一个默认页面，您可以配置新的桌面页面来替换本页面。")).AddCss(TypographyCssName.Lead));

            // 警告信息区
            HtmlDiv designableAlert = new HtmlDiv();
            body.Controls.Add(designableAlert);
            designableAlert.AddCss(AlertCssName.Alert)
                .AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    HtmlDiv div = control.As<HtmlDiv>();
                    if (!control.Kernel.Properties.ConfigurationSection.Designable)
                    {
                        div.SetContent("由于配置文件（web.config）未开启设计功能，当前设计功能已禁用。");
                    }
                    else if (GetDesignEntryType(control.Kernel) == null)
                    {
                        div.SetContent("由于插件加载未设置加载设计插件，当前设计功能已禁用。");
                    }
                    else
                    {
                        div.Visible = false;
                    }
                });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static Type GetDesignEntryType(Kernel kernel)
        {
            IList<Type> types = kernel.Extension.SimpleClass(AddinTypes.Web, typeof(IDesignEntry)).Types;
            if (types.Count == 0)
            {
                return null;
            }
            return types[0];
        }
    }
}