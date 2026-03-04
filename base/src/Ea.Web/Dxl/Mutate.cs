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
    /// Api数据变更接口
    /// </summary>
    [Api(Ea.Net.WebRequestMethod.Post, typeof(Emls), typeof(ApiEmrReturn))]
    [GuidAttribute("280b7603-95e4-44cb-86fb-d1d465eecd6e")] //03760b28e495cb4486fbd1d465eecd6e
    public sealed class Mutate : AbstractApiHandler<ApiEmrReturn, Emrs>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Emrs Process()
        {
            Emls emls = DeserializeInput<Emls>();
            Emrs emrs;
            using (ITransactionalRunningContext trc = RunningContext.BeginTransaction($"执行{RunningContext.GetString(GetType())}。"))
            {
                emrs = emls.Do(trc);
                trc.CommitTransaction();
            }
            return emrs;
        }
    }
}
