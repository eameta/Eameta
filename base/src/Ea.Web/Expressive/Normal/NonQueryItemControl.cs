using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 非查询项控件，用于在查询面板中插入其它任意控件
    /// </summary>
    [Children]
    [XmlSerializable]
    [GuidAttribute("399f8a03-8e17-4d01-a151-a53772d285ba")] //038a9f39178e014da151a53772d285ba
    [ControlTag(ControlTag.Query)]
    public sealed class NonQueryItemControl: AbstractQueryItemControl
    {
        /// <summary>
        /// 主体区
        /// </summary>
        [Children]
        public override ControlCollection Body
        {
            get => base.Body;
        }
    }
}
