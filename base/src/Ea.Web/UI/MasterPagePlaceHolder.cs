using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 母版页占位控件
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b7d77403-bd41-46ac-a793-accc0523ad75")] //0374d7b741bdac46a793accc0523ad75
    public sealed class MasterPagePlaceHolder: AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 母版页占位控件
        /// </summary>
        public MasterPagePlaceHolder(): base(HtmlTag.Div)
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
        /// <param name="root"></param>
        /// <returns></returns>
        public static MasterPagePlaceHolder Find(Control root)
        {
            MasterPagePlaceHolder target = null;
            root.Recursive(control =>
            {
                if (control is MasterPagePlaceHolder placeHolder)
                {
                    target = placeHolder;
                    return false;
                }
                return true;
            });
            return target;
        }
    }
}
