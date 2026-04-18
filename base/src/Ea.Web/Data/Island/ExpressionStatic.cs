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
using Ea.Data.Expressive;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Island;

/// <summary>
/// 
/// </summary>
public static class ExpressionStatic
{
    /// <summary>
    /// 转换当前表达式为朴素表达式（处理条件，不在数据岛中的变量和局部参数提前估值）
    /// </summary>
    /// <param name="expression"></param>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="dataIsland"></param>
    /// <param name="dataKeyFields"></param>
    /// <returns></returns>
    public static IslandCalcInstruction ToIslandCalc(this Expression expression, IRunningContext runningContext, ExpressionContext expressionContext, IDataIsland dataIsland, out Dictionary<DataKey, HashSet<string>> dataKeyFields)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
        ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);

        ExpressionResource expressionResource = expressionContext.Resource;
        IslandCalcInstruction instruction = new();
        Dictionary<DataKey, HashSet<string>> _dataKeyFields = new Dictionary<DataKey, HashSet<string>>();
        HashSet<string> sourcePrefixes = new();
        // 处理条件，不在数据岛中的变量和局部参数提前估值
        Expression replaced = expression.Replace(expr =>
        {
            if (expr is VariableExpression variable)
            {
                if (sourcePrefixes.Count == 0)
                {
                    sourcePrefixes.Add(variable.VariableName.SourcePrefix);
                }
                else
                {
                    if (!sourcePrefixes.Contains(variable.VariableName.SourcePrefix))
                    {
                        throw new NotSupportedException($"{variable.Name} is radiant, cannot be evaluated.");
                    }
                }

                Edata data = expressionContext.VariableSources.Get<Edata>(runningContext, variable.VariableName.SourcePrefix);
                DataIslandInquiry dataIslandInquiry = new DataIslandInquiry(dataIsland);
                if (dataIslandInquiry.TryGet(runningContext, data.DataKey, true, out Edata dataInIsland))
                {
                    data = dataInIsland;
                }
                string globalName = expressionResource.EnsureGetSourcePrefix(variable.VariableName.SourcePrefix);
                IslandCalcMapItem calcMapItem;
                if (!instruction.Map.TryGetBySourcePrefix(globalName, out calcMapItem))
                {
                    instruction.Map.Add(calcMapItem = new IslandCalcMapItem() { SourcePrefix = globalName, DataKey = data.DataKey });
                }
                if (globalName != variable.VariableName.SourcePrefix)
                {
                    calcMapItem.Alias = variable.VariableName.SourcePrefix;
                }

                if (!string.IsNullOrEmpty(variable.VariableName.JoinPrefix))
                {
                    JoinSequence joinSequence = JoinSequence.Parse(runningContext, data.EntityName, variable.VariableName.JoinPrefix);
                    if (joinSequence.IsRadiant)
                    {
                        throw new NotSupportedException($"{variable.Name} is radiant, cannot be evaluated.");
                    }
                    ICollection<Edata> joinings = dataIslandInquiry.GetJoinings(runningContext, data.DataKey, joinSequence);
                    data = joinings.First<Edata>();
                }

                HashSet<string> fields;
                if (!_dataKeyFields.TryGetValue(data.DataKey, out fields))
                {
                    _dataKeyFields.Add(data.DataKey, fields = new HashSet<string>());
                }
                fields.Add(variable.VariableName.FieldName);
                return variable;
            }
            else if (expr is ParameterExpression parameter)
            {
                if (!expressionResource.Parameters.Get(runningContext, parameter.Name).IsGlobal)
                {
                    object value = expr.Evaluate(runningContext, expressionContext, typeof(object));
                    return ValueExpression.Create(value);
                }
            }
            return expr;
        });

        dataKeyFields = _dataKeyFields;
        instruction.Expression = replaced;
        instruction.EnsureKey(runningContext.Kernel);
        return instruction;
    }
}
