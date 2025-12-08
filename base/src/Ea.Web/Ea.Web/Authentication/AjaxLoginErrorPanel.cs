using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 登录错误信息显示面板
    /// </summary>
    [Children]
    [ControlTag(ControlTag.Application)]
    [HtmlTag(HtmlTag.Div)]
    [XmlSerializable]
    [GuidAttribute("0ed58503-075d-4796-8f71-5827c643c125")] //0385d50e5d0796478f715827c643c125
    public sealed class AjaxLoginErrorPanel : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 登录错误信息显示面板
        /// </summary>
        public AjaxLoginErrorPanel()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            IsShowClientId = true;
            AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            ajaxLoginOptions.Javascript.Append(ajaxLoginOptions.Manager)
                .Append(".registerErrorElement(")
                .String(ClientId)
                .Append(");");
        }
    }
}
