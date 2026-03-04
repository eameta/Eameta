using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// втсирЁцФ
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [ResponderExtension(typeof(AnyResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("bbd37403-8623-4e5f-b904-7fe6c69fce25")] //0374d3bb23865f4eb9047fe6c69fce25
    public sealed class Any : AbstractDesignablePageControl<AnyResponderExtension>
    {
    }
}
