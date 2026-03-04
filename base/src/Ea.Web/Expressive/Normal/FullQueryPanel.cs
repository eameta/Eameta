using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Data.Expressive.Normal;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 高级搜索面板
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [Children(typeof(AbstractQueryItemControl), true)]
    [XmlSerializable]
    [GuidAttribute("f5718203-5687-42dd-bb47-12226a3a5e44")] //038271f58756dd42bb4712226a3a5e44
    public sealed class FullQueryPanel: AbstractQueryPanel
    {
    }
}
