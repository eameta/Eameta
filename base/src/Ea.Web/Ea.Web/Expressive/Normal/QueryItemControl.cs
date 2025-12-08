using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryItemControl: AbstractQueryItemControl
    {
        private QueryItem queryItem;

        /// <summary>
        /// 
        /// </summary>
        protected QueryItemControl(): base()
        {
        }

        /// <summary>
        /// 查询项标识
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(QueryItem))]
        public Comb QueryItemId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected QueryItem QueryItem
        {
            get => queryItem ??= Service<IBentityQueryService>().GetItem(QueryItemId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <exception cref="NotImplementedException"></exception>
        protected override void RenderLabel(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(QueryItem.GetDisplayName(RunningContext), writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override sealed void CollectControl(bool prodromal)
        {
            QueryConditions queryConditions = DataContext.Get<QueryConditions>();

            // 当前条件
            Expression currentCondition = GetCurrentCondition();
            if (currentCondition != null)
            {
                queryConditions.Conditions.Add(UniqueId, currentCondition);
            }

            queryConditions.Conditions.SetDisplayName(UniqueId, "搜索条件");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract Expression GetCurrentCondition();
    }
}
