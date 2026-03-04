using Ea.Dxl;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// Api数据查询接口
    /// </summary>
    [Api(Ea.Net.WebRequestMethod.Post, typeof(Eqls), typeof(ApiEqrReturn))]
    [GuidAttribute("c2d77003-121d-4bf8-ba61-4b049ec77dc5")] //0370d7c21d12f84bba614b049ec77dc5
    public sealed class Query : AbstractApiHandler<ApiEqrReturn, Eqrs>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Eqrs Process()
        {
            Eqls eqls = DeserializeInput<Eqls>();
            return eqls.DoQuery(RunningContext);
        }
    }
}
