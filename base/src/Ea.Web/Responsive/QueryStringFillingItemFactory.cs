using Ea.Web.Responsive.RequestParams;
using System;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryStringFillingItemFactory<T>: QueryStringFillingItemFactory where T : QueryStringFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type ItemType => typeof(T);
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryStringFillingItemFactory
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract Type ItemType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public abstract bool IsMatch(IRunningContext runningContext, QueryString queryString);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public abstract bool IsMatch(IRunningContext runningContext, RequestParameter requestParameter);
    }
}
