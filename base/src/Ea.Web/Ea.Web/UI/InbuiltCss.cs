using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Other)]
    [XmlSerializable]
    [GuidAttribute("b4d77403-3d61-4145-a23d-355d8ef9c0c4")] //0374d7b4613d4541a23d355d8ef9c0c4
    public sealed class InbuiltCss: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public InbuiltCss()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="css"></param>
        public InbuiltCss(string css)
        {
            Css = css;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Css
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (String.IsNullOrEmpty(Css))
            {
                return;
            }

            writer.RenderBeginTag(HtmlTag.Style);
            writer.Write(Css);
            writer.RenderEndTag();
        }
    }
}
