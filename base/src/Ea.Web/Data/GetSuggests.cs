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

using Ea.Api;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_OPERATION, typeof(Comb), true)]
    [QueryString(PARAM_BFIELD, typeof(string), true)]
    [QueryString(PARAM_VALUE, typeof(string), true)]
    [QueryString(PARAM_LIMIT, typeof(int), false)]
    [GuidAttribute("9fa78503-71b9-4c6d-a8ca-d401ddd926c1")] //0385a79fb9716d4ca8cad401ddd926c1
    public sealed class GetSuggests : AbstractApiHandler<ApiStringArrayReturn, string[]>
    {
        /// <summary>
        /// 操作
        /// </summary>
        public const string PARAM_OPERATION = "operation";
        /// <summary>
        /// 匹配字段
        /// </summary>
        public const string PARAM_BFIELD = "bfield";
        /// <summary>
        /// 条件
        /// </summary>
        public const string PARAM_CONDITION = "condition";
        /// <summary>
        /// 当前值
        /// </summary>
        public const string PARAM_VALUE = "value";
        /// <summary>
        /// 显示建议条数
        /// </summary>
        public const string PARAM_LIMIT = "limit";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string[] Process()
        {
            Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION);
            string bfieldName = QueryString.Get<string>(PARAM_BFIELD);
            Expression condition = QueryString.Get<Expression>(PARAM_CONDITION, null);
            int limit = Math.Max(QueryString.Get<int>(PARAM_LIMIT, 10), 1);
            string value = QueryString.Get<string>(PARAM_VALUE);

            if (string.IsNullOrEmpty(value))
            {
                return CUtil.EmptyStrings;
            }

            BentityOperation operation = Service<IOperationService>().Get<BentityOperation>(operationId);
            string fieldName = operation.Bentity.Get(bfieldName).EntityFields[0].Name;
            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(operation.EntityName)
                .Add(condition, true)
                .Add(new LikeExpression(fieldName, LikeMatchMode.Any, value))
                .SetMaxResults(limit);
            operation.ProcessCriteria(RunningContext, Principal.Current, criteria, false);
            List<string> results = criteria.ExecuteScalars<string>(new VariableExpression(fieldName), false);
            return results.ToArray();
        }
    }
}
