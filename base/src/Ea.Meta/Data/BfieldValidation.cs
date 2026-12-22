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

using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 字段验证条件的求值工具
    /// </summary>
    internal static class BfieldValidation
    {
        /// <summary>
        /// 判断字段值是否满足验证条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield">字段</param>
        /// <param name="condition">验证条件（为空表示不验证）</param>
        /// <param name="data">当前数据行</param>
        /// <param name="value">字段值或候选值</param>
        /// <param name="candidate">为真时以 value 作为字段值求值（用于逐项判断），为假时直接使用数据行中的当前值</param>
        /// <returns></returns>
        public static bool IsValidated(IRunningContext runningContext, AbstractNativeBfield bfield, Expression condition, Edata data, object value, bool candidate)
        {
            if (Expression.IsNullOrEmpty(condition))
            {
                return true;
            }

            ExpressionResource expressionResource = bfield.Parent.GetDynamicExpressionResource(runningContext);
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, expressionResource);
            expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, candidate ? CreateCandidate(bfield, data, value) : data);
            return condition.Evaluate<bool>(runningContext, expressionContext);
        }

        /// <summary>
        /// 创建带候选值的临时数据，避免改动原数据的字段值与更新标记
        /// </summary>
        /// <param name="bfield">字段</param>
        /// <param name="data">当前数据行</param>
        /// <param name="value">候选值</param>
        /// <returns></returns>
        private static Edata CreateCandidate(AbstractNativeBfield bfield, Edata data, object value)
        {
            Edata candidate = data.Clone();
            // Clone 只复制字段值，关联数据需要沿用原数据行，否则条件中引用关联字段时会取不到值
            foreach (KeyValuePair<string, Edata> join in data.Joins)
            {
                candidate.Joins[join.Key] = join.Value;
            }
            bfield.SetValue(candidate, value);
            return candidate;
        }
    }
}
