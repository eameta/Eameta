using Ea.Data;
using Ea.Expressive;
using Ea.Web;
using Microsoft.AspNetCore.Routing.Matching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 获取参与人
    /// </summary>
    [QueryString(nameof(PARAM_ENTITY), typeof(string), true)]
    [QueryString(nameof(PARAM_FIELD), typeof(string), false)]
    [QueryString(nameof(PARAM_KEYWORD), typeof(string), false)]
    [QueryString(nameof(WebParms.ACTIVITY_INSTANCE), typeof(Comb), true)]
    [QueryString(nameof(WebParms.WORKFLOW_INSTANCE), typeof(Comb), true)]
    [GuidAttribute("f2989603-4773-4be5-a6f3-745bea43b202")] //039698f27347e54ba6f3745bea43b202
    internal sealed class GetParticipants: AbstractApiHandler<IdTokenArrayApiReturn, IdTokenArray>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "entity";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_FIELD = "f";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_KEYWORD = "k";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override IdTokenArray Process()
        {
            string entityName = QueryString.GetString(PARAM_ENTITY);
            string queryBfieldValue = QueryString.Get(PARAM_FIELD, string.Empty);
            string keyword = QueryString.Get(PARAM_KEYWORD, string.Empty);

            // 需要排除实例上的已选人员

            WorkflowSpecUser user = Service<IWorkflowSpecService>().Model.Users.Get(entityName);

            List<IdToken> list = new List<IdToken>();
            foreach(Edata data in user.Inquire(RunningContext, queryBfieldValue, keyword))
            {
                list.Add(new IdToken(data.Id, data.GetToken(Kernel)));
            }

            IdTokenArray results = new IdTokenArray();
            results.Items = list.ToArray();
            results.Total = list.Count;
            results.Count = list.Count;
            return results;
        }
    }
}
