using System;
using System.CodeDom;
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Data;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.Data.Operational;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [ResponderExtension(typeof (AddResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("aed37403-7faf-43fe-a734-fcc27196d0fb")] //0374d3aeaf7ffe43a734fcc27196d0fb
    public sealed class Add : AbstractAdd<AddResponderExtension>
    {
    }
}