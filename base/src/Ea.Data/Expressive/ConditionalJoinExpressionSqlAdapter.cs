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

using System;
using System.Collections.Generic;
using System.Text;
using Antlr.Runtime;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof(ConditionalJoinExpression) )]
    sealed class ConditionalJoinExpressionSqlAdapter : AbstractExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType( IDaoFactory factory, ICriteria criteria, Expression expression )
        {
            return ObjectType.Default;
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override SqlString ToSqlString( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            ConditionalJoinExpression conditionalJoinExpression = (ConditionalJoinExpression)expression;

            if (Expression.IsNullOrEmpty(conditionalJoinExpression.JoinCondition))
            {
                // 无关联补充条件时，按标准关联使用
                return ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, conditionalJoinExpression.Condition);
            }
            else
            {
                // 有关联补充条件时，创建特殊关联
                string joinPrefix = conditionalJoinExpression.JoinPrefix.Value;
                JoinSequence joinSequence = JoinSequence.Parse(criteria.Dao.RunningContext, criteria.EntityName, joinPrefix);
                // 创建新数据源，用来代表特殊关联
                string newSourcePrefix = criteria.GenerateSourcePrefix();
                if (!criteria.ContainsJoin(newSourcePrefix, null))
                {
                    string sourcePrefix = criteria.ExpressionContext.Resource.Queriables.First().GetAliasOrGlobalName(criteria.ExpressionContext.Resource);
                    if (joinSequence.Count > 1)
                    {
                        // 确保前面的关联已生成
                        joinSequence.TrimEnd().EnsureJoinCriteria(criteria, sourcePrefix);
                    }
                    Expression joinCondition = Expression.And(joinSequence.Last.CreateJoinCondition(sourcePrefix), conditionalJoinExpression.JoinCondition);
                    joinCondition = joinCondition.Replace(expression =>
                                    {
                                        if (expression is VariableExpression variableExpression)
                                        {
                                            // 替换相同关系前缀的变量
                                            if (variableExpression.VariableName.JoinPrefix == joinPrefix)
                                            {
                                                return new VariableName(newSourcePrefix, null, variableExpression.VariableName.FieldName).CreateVariable();
                                            }
                                        }
                                        return expression;
                                    });

                    criteria.Join(joinSequence.Last.JoinType, joinSequence.EndEntity.Name, newSourcePrefix, joinCondition, out _);
                }

                Expression condition = conditionalJoinExpression.Condition.Replace(expression =>
                {
                    if (expression is VariableExpression variableExpression)
                    {
                        // 替换相同关系前缀的变量
                        if (variableExpression.VariableName.JoinPrefix == joinPrefix)
                        {
                            return new VariableName(newSourcePrefix, null, variableExpression.VariableName.FieldName).CreateVariable();
                        }
                    }
                    return expression;
                });
                return ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, condition);
            }
        }


        /// <summary>
        /// 获取用于计算空引用的字段
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private static EntityField GetAnyIsNullField(Entity entity)
        {
            EntityField isNullField = null;
            if (entity.HasIdField)
            {
                isNullField = entity.IdField;
            }
            else
            {
                foreach (EntityField field in entity.Fields)
                {
                    if (!isNullField.IsLob)
                    {
                        isNullField = field;
                        break;
                    }
                }
            }

            if (isNullField == null)
            {
                throw new NotSupportedException($"Can't support JoinCondition, because join target {entity.Name} hasn't any is null field.");
            }
            return isNullField;
        }


        /// <summary>
        /// 获取用于Left Outer Join的On表达式，先只考虑单层
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="joinSequence"></param>
        /// <param name="joinSourcePrefix"></param>
        /// <param name="joinEntity"></param>
        /// <param name="joinExcludeExpression"></param>
        /// <returns></returns>
        private Expression GetJoinOnExpression(IDaoFactory factory, ICriteria criteria, JoinSequence joinSequence, string joinSourcePrefix, Entity joinEntity, ConditionalJoinExpression joinExcludeExpression)
        {
            JoinSegment reverseFirstSegment = joinSequence.Reverse().First;

            EntityCite anyCiting = (EntityCite)joinEntity.GetItem(reverseFirstSegment.CiteName);
            Expression joinBaseExpression;
            if (anyCiting is EntityIntCite intCite)
            {
                joinBaseExpression = new EqExpression(
                   new VariableExpression(new VariableName(joinSourcePrefix, null, intCite.LocalIdField.Name)),
                   new VariableExpression(new VariableName(joinEntity.IntIdFieldName)));
            }
            else
            {
                // EntityIdCite
                EntityIdCite idCite = (EntityIdCite)anyCiting;
                joinBaseExpression = new EqExpression(
                   new VariableExpression(new VariableName(joinSourcePrefix, null, idCite.LocalIdField.Name)),
                   new VariableExpression(new VariableName(factory.EntityConfigurator.Get(criteria.EntityName).IdField.Name)));
            }

            if (Expression.IsNullOrEmpty(joinExcludeExpression.JoinCondition))
            {
                return joinBaseExpression;
            }

            // 转换条件表达式
            Expression condition = joinExcludeExpression.JoinCondition;
            string joinPrefix = joinSequence.ToString();
            Dictionary<Expression, VariableExpression> dict = new Dictionary<Expression, VariableExpression>();
            foreach (Expression expression in condition)
            {
                VariableExpression originalExpression = expression as VariableExpression;
                if (originalExpression == null || dict.ContainsKey(originalExpression))
                {
                    continue;
                }

                if (String.IsNullOrEmpty(originalExpression.VariableName.SourcePrefix) && originalExpression.VariableName.JoinPrefix == joinPrefix)
                {
                    VariableExpression replacedExpression = new VariableExpression(new VariableName(joinSourcePrefix, null, originalExpression.VariableName.FieldName));
                    dict.Add(expression, replacedExpression);
                }
            }

            foreach (KeyValuePair<Expression, VariableExpression> keyValue in dict)
            {
                condition.Replace(expression => expression == keyValue.Key, keyValue.Value);
            }

            return Expression.And(joinBaseExpression, condition);
        }
    }
}
