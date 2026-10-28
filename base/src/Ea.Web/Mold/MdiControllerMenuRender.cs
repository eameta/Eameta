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
using Ea.Json;
using Ea.Web.Nav;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MdiControllerMenuRender: IMenuRender
    {
        private readonly string center;
        private readonly Comb region;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="region"></param>
        public MdiControllerMenuRender(string center, Comb region)
        {
            this.center = center;
            this.region = region;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item"></param>
        /// <param name="writer"></param>
        void IMenuRender.BeforeRenderHyperlink(IRunningContext runningContext, MenuItemInstance item, HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            if (!string.IsNullOrEmpty(item.HRef))
            {
                JavascriptBuilder builder = new JavascriptBuilder(center);
                if (region.IsEmpty)
                {
                    // 单区域
                    builder.Append(".open(").String(item.HRef).Append(")");
                }
                else
                {
                    // 多区域
                    builder.Append(".open(").String(item.HRef).Comma(new JsonObject().AddValue("region", region.ToString())).Append(")");
                }

                // 加入反激活调用
                builder.Append(";Ea.Mdi.inactiveNavMenu(this)");

                writer.AddAttribute(HtmlAttribute.Onclick, builder.ToString());
            }
        }
    }
}
