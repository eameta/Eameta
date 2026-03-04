using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 局部刷新面板，获取环境数据后到服务器端执行，然后在客户端呈现返回的内容
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [Children]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("6af58803-41e5-49f6-94a9-81e6035a8288")] //0388f56ae541f64994a981e6035a8288
    public sealed class PartialPanel: AbstractHtmlElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public PartialPanel(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            AddAttribute("ea-partial", "on");
        }
    }
}
