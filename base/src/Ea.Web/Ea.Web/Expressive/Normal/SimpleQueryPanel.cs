using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 简单搜索面板
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [Children(typeof(AbstractQueryItemControl), true)]
    [XmlSerializable]
    [GuidAttribute("cb768203-1651-45b2-84cf-f72cae856c72")] //038276cb5116b24584cff72cae856c72
    public sealed class SimpleQueryPanel : AbstractQueryPanel
    {
    }
}
