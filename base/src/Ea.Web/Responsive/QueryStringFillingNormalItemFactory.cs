using Ea.Web.Responsive.RequestParams;
using Microsoft.AspNetCore.Http;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class QueryStringFillingNormalItemFactory : QueryStringFillingItemFactory<QueryStringFillingNormalItem>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, QueryString queryString)
        {
            return BaseTypeUtil.GetBaseType(queryString.NetType) != BaseType.Other;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, RequestParameter requestParameter)
        {
            return BaseTypeUtil.GetBaseType(requestParameter.DataNetType) != BaseType.Other;
        }
    }
}
