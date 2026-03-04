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
    sealed class QueryOutputPanel : AbstractApiInputOutputPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary GetJson()
        {
            Eqrs eqrs = DataContext.Get<Eqrs>();
            return JsonUtil.Serialize(Kernel, true, ApiReturn.Create<ApiEqrReturn, Eqrs>(eqrs));
        }
    }
}
