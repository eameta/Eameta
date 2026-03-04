using Ea.Data;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Dxl
{
    /// <summary>
    /// 查询分页参数基类
    /// </summary>
    [JsonDeserializingTypeDetector(typeof(TypeDetector))]
    public abstract class EqlPaging
    {
        /// <summary>
        /// 
        /// </summary>
        internal const int MAX_LIMIT = 10000;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="eqr"></param>
        /// <returns></returns>
        internal IList<Edata> Process(IRunningContext runningContext, ICriteria criteria, Action<IDao, ICriteria> viewCriteriaCreated, Eqr eqr)
        {
            return ProcessImpl(runningContext, criteria, viewCriteriaCreated, eqr);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="eqr"></param>
        /// <returns></returns>
        protected abstract IList<Edata> ProcessImpl(IRunningContext runningContext, ICriteria criteria, Action<IDao, ICriteria> viewCriteriaCreated, Eqr eqr);

        /// <summary>
        /// 
        /// </summary>
        private sealed class TypeDetector : IJsonDeserializingTypeDetector
        {
            public Type Detect(Kernel kernel, JsonDeserializer deserializer, JsonObject json)
            {
                JsonDictionary dictJson = json as JsonDictionary;
                if (dictJson == null)
                {
                    return null;
                }

                if (dictJson.Contains(nameof(EqlNumberPaging.Number)))
                {
                    return typeof(EqlNumberPaging);
                }
                else if (dictJson.Contains(nameof(EqlOffsetPaging.Offset)))
                {
                    return typeof(EqlOffsetPaging);
                }
                else if (dictJson.Contains(nameof(EqlKeyPaging.Next)))
                {
                    return typeof(EqlKeyPaging);
                }
                else if (dictJson.Contains(nameof(EqlKeyPaging.Limit))){
                    return typeof(EqlKeyPaging);
                }
                return null;
            }
        }
    }
}
