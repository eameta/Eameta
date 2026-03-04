using Ea.Web.Iconic;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 全屏和退出全屏按钮
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("813e9503-7b5b-460c-b719-6fbfc02e6254")] //03953e815b7b0c46b7196fbfc02e6254
    public sealed class FullscreenButton: HtmlClientButton
    {
        /// <summary>
        /// 退出全屏图标
        /// </summary>
        [AdvancedProperty]
        public IconKey ExitIconKey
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

            JavascriptBuilder builder = new JavascriptBuilder("screenfull.toggle().then(function(){$(this).toggleClass('active',screenfull.isFullscreen);}.bind(this))");
            AddAttribute(HtmlAttribute.Onclick, builder.ToString());
            AddAttribute(HtmlAttribute.Title, "全屏/退出全屏");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderIcon(HtmlWriter writer)
        {
            if (IconKey != null && Service<IIconService>().TryGet(IconKey, out Icon icon))
            {
                writer.AddAttribute(HtmlAttribute.Class, "icon");
                writer.RenderBeginTag(HtmlTag.I);
                writer.Write(icon.GetHtml());
                if (ExitIconKey != null && Service<IIconService>().TryGet(ExitIconKey, out Icon exitIcon))
                {
                    writer.Write(exitIcon.GetHtml());
                }
                writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(FullscreenButtonCssName.Normal);
            IconKey = new SymbolIconKey("fullscreen", "bootstrap-icons");
            ExitIconKey = new SymbolIconKey("fullscreen-exit", "bootstrap-icons");
        }
    }
}
