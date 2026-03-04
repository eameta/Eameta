using Ea.Data;
using Ea.Web.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 获取字典整数键和标志数组
    /// </summary>
    [QueryString(PARAM_ENTITY, typeof(int), true, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_GetIntIdTokens_entity))]
    [GuidAttribute("5bf06c03-05af-426b-b819-3815b391d0f6")] //036cf05baf056b42b8193815b391d0f6
    public sealed class GetIntIdTokens : AbstractApiHandler<IntIdTokenArrayApiReturn, IntIdTokenArray>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "entity";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override IntIdTokenArray Process()
        {
            int entitySn = QueryString.Get<int>(PARAM_ENTITY);
            return IntIdUtil.GetIntIdTokenArray(RunningContext, GetEntity(entitySn).Name);
        }
    }
}
