using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Net;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Label)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("b1d77403-fc98-4b6c-8fbf-d5dd50a51471")] //0374d7b198fc6c4b8fbfd5dd50a51471
    public sealed class HtmlLabel : AbstractHtmlContainerElementControl
    {
        private Control forControl;

        /// <summary>
        /// 
        /// </summary>
        public HtmlLabel()
            : base(HtmlTag.Label)
        {
        }

        /// <summary>
        /// 绑定的目标控件DesignId
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(IDesignIdControl))]
        public Comb For
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Control ForControl
        {
            get { return forControl; }
            set
            {
                forControl = value;
                AbstractHtmlElementControl element = forControl as AbstractHtmlElementControl;
                if (element != null)
                {
                    element.IsShowClientId = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);
            if (forControl != null)
            {
                value.Add(HtmlAttribute.For, forControl.ClientId);
            }
            else
            {
                if (!For.IsEmpty)
                {
                    DesigningInformation designingInformation = GetDesigningInformation();
                    if (designingInformation != null)
                    {
                        DesigningControlInformation designingControlInformation = designingInformation.Get(For);
                        if (designingControlInformation != null)
                        {
                            value.Add(HtmlAttribute.For, designingControlInformation.Control.ClientId);
                        }
                    }
                }
            }
        }
    }
}
