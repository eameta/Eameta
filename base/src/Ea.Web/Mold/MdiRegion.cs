using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Responsive;
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Json;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(IsShowClientId)})]
    [GuidAttribute("086c8303-2e5f-403b-9b54-79b37b8bbcf3")] //03836c085f2e3b409b5479b37b8bbcf3
    [ControlTag(ControlTag.Scaffolding)]
    public sealed class MdiRegion: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiRegion()
            : base(HtmlTag.Div)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MdiControllerOptions options = DataContext.Get<MdiControllerOptions>();
            MenuRegionInstance mri = DataContext.Get<MenuRegionInstance>();
            string region = mri.Item.Id.ToString();

            ResponderKey currentHomeResponderKey = ((IMenuRegion)mri.Item).StartResponderKey;
            if (currentHomeResponderKey.IsEmpty)
            {
                currentHomeResponderKey = Responder.Get<MdiHomeDefault>(RunningContext).Key;
            }
            string homeUrl = UrlBuilder.Create(RunningContext, currentHomeResponderKey).ToAbsoluteUrl(RunningContext, Request);

            JsonDictionary regionOptions = new JsonDictionary()
                .Add("id", region.ToString())
                .Add("homeUrl", homeUrl);

            Script.RegisterAfterJs(new JavascriptBuilder("new Ea.Mdi.Region(")
                .Append(options.Center)
                .CommaString(ClientId)
                .Comma(regionOptions).Append(");"));
        }
    }
}
