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
                    builder.Append(".open(").String(item.HRef).Comma(new JsonDictionary().Add("region", region.ToString())).Append(")");
                }

                // 加入反激活调用
                builder.Append(";Ea.Mdi.inactiveNavMenu(this)");

                writer.AddAttribute(HtmlAttribute.Onclick, builder.ToString());
            }
        }
    }
}
