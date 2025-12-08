using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [XmlSerializable]
    [ResponderExtension(typeof(SelectRoleResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("efd67403-c04c-4335-8312-7df246c23a56")] //0374d6ef4cc0354383127df246c23a56
    public sealed class SelectRole : AbstractDesignablePageControl<SelectRoleResponderExtension>
    {
    }
}
