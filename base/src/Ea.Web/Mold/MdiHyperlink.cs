using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Web.Nav;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 在Mdi区打开指定页面
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("d9807f03-b654-4032-a92d-9e9b0c07e5f2")] //037f80d954b63240a92d9e9b0c07e5f2
    public sealed class MdiHyperlink : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 页面地址
        /// </summary>
        public ResponderKey ResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(MdiOpenMethod.ActiveNew)]
        public MdiOpenMethod MdiOpenMethod
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            if (ResponderKey.IsEmpty)
            {
                return;
            }

            MdiControllerOptions mdiControllerOptions = DataContext.Get<MdiControllerOptions>();

            JsonDictionary options = new JsonDictionary()
                .Add("region", Comb.Empty.ToString())
                .Add("method", MdiOpenMethod.ToString());

            Attributes.Add(HtmlAttribute.Onclick, new JavascriptBuilder()
                .Append(mdiControllerOptions.Center).Append(".open(")
                .String(UrlBuilder.Create(RunningContext, ResponderKey).ToAbsoluteUrl(RunningContext, Request))
                .Comma(options)
                .Append(");")
                .ToString());
        }
    }
}
