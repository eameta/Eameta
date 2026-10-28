// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
            public Type Detect(Kernel kernel, JsonDeserializer deserializer, JsonNode json)
            {
                JsonObject dictJson = json as JsonObject;
                if (dictJson == null)
                {
                    return null;
                }

                if (dictJson.ContainsKey(nameof(EqlNumberPaging.Number)))
                {
                    return typeof(EqlNumberPaging);
                }
                else if (dictJson.ContainsKey(nameof(EqlOffsetPaging.Offset)))
                {
                    return typeof(EqlOffsetPaging);
                }
                else if (dictJson.ContainsKey(nameof(EqlKeyPaging.Next)))
                {
                    return typeof(EqlKeyPaging);
                }
                else if (dictJson.ContainsKey(nameof(EqlKeyPaging.Limit))){
                    return typeof(EqlKeyPaging);
                }
                return null;
            }
        }
    }
}
