using Ea.Expressive;
using Ea.Web.Responsive.RequestParams;
using Microsoft.AspNetCore.Http;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class QueryStringFillingConditionItemFactory : QueryStringFillingItemFactory<QueryStringFillingConditionItem>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, QueryString queryString)
        {
            return queryString.NetType == typeof(Expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, RequestParameter requestParameter)
        {
            return requestParameter.DataNetType == typeof(Expression);
        }
    }
}
