using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Xml;
using Ea.Json;
using Ea.Dxl;
using Ea.Web.Api;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MutateInputPanel : AbstractApiInputOutputPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary GetJson()
        {
            Emls emls = DataContext.Get<Emls>();
            return JsonUtil.Serialize(Kernel, true, emls);
        }
    }
}
