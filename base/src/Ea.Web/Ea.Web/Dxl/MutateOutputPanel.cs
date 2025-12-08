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
using Ea.Api;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MutateOutputPanel : AbstractApiInputOutputPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary GetJson()
        {
            Emrs emrs = DataContext.Get<Emrs>();
            return JsonUtil.Serialize(Kernel, true, ApiReturn.Create<ApiEmrReturn, Emrs>(emrs));
        }
    }
}
