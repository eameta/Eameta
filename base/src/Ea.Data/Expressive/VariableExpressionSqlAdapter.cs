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
using Ea.Data.Engine;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter(typeof (VariableExpression))]
    internal sealed class VariableExpressionSqlAdapter : AbstractExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType(IDaoFactory factory, ICriteria criteria, Expression expression)
        {
            VariableName variableName = new VariableName(((VariableExpression) expression).Name);

            // 区别处理查询量和变量
            if (!criteria.ExpressionContext.Resource.Queriables.Contains(variableName.SourcePrefix))
            {
                // 按变量处理
                string variableEntityName = criteria.ExpressionContext.Resource.Variables.Get(variableName.SourcePrefix).GetSpec<Entity>().Name;
                return factory.EntityConfigurator.Get(variableEntityName).Fields[variableName.FieldName].DataType;
            }

            ICriteria ownerCriteria;
            EntityVariable.ParseField(factory, criteria, variableName, out ownerCriteria);

            // 主查询接口 或 Join子查询接口，直接获取实体字段的数据类型
            if (!String.IsNullOrEmpty(ownerCriteria.EntityName))
            {
                EntityPersister persister = ((DaoFactoryImpl) factory).GetPersister(ownerCriteria.EntityName);
                return persister.Entity.Fields[variableName.FieldName].DataType;
            }

            // Join子查询的内嵌查询，去内嵌查询的选区项数据类型
            if (ownerCriteria is IJoinCriteria && ((IJoinCriteria) ownerCriteria).InbuiltCriteria != null)
            {
                CriteriaImpl inbuiltCriteria = (CriteriaImpl) ((IJoinCriteria) ownerCriteria).InbuiltCriteria;
                // 对于内嵌查询，这里的FieldName是Alias，而不是实际的字段
                return inbuiltCriteria.SelectList[variableName.FieldName].DataType;
            }

            // 主查询的内嵌查询，取内嵌查询接口的选区项数据类型
            if (criteria is CriteriaImpl && ((CriteriaImpl) criteria).InbuiltCriteria != null)
            {
                // 对于内嵌查询，这里的FieldName是Alias，而不是实际的字段
                return ((CriteriaImpl) criteria).InbuiltCriteria.SelectList[variableName.FieldName].DataType;
            }

            // 其他情况，不支持
            throw new NotSupportedException();
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override SqlString ToSqlString(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            VariableName variableName = new VariableName(((VariableExpression) expression).Name);

            // 区别处理查询量和变量，变量作为参数处理
            if (!criteria.ExpressionContext.Resource.Queriables.Contains(variableName.SourcePrefix))
            {
                // 按变量处理
                string variableEntityName = criteria.ExpressionContext.Resource.Variables.Get(variableName.SourcePrefix).GetSpec<Entity>().Name;
                Entity endEntity;
                if (String.IsNullOrEmpty(variableName.JoinPrefix))
                {
                    endEntity = factory.EntityConfigurator.Get(variableEntityName);
                }
                else
                {
                    JoinSequence joinSequence = JoinSequence.Parse(factory.EntityConfigurator, variableEntityName, variableName.JoinPrefix);
                    endEntity = joinSequence.EndEntity;
                }

                EntityField field = endEntity.Fields[variableName.FieldName];
                SqlParameter sqlParameter = SqlParameter.GenerateParameter(null, field.DataType);
                return new SqlStringBuilder().Add(sqlParameter).ToSqlString();
            }

            // 否则按查询量处理
            ICriteria ownerCriteria;
            EntityVariable.ParseField(factory, criteria, variableName, out ownerCriteria);

            // Join子句的内嵌查询
            IJoinCriteria joinCriteria = ownerCriteria as IJoinCriteria;
            if (joinCriteria != null)
            {
                // 处理内嵌查询接口
                if (joinCriteria.InbuiltCriteria != null)
                {
                    return new SqlString(ownerCriteria.Alias, SqlString.DOT, new DbObjectName(factory.Driver, variableName.FieldName));
                }
            }

            // 主查询的内嵌查询
            if (ownerCriteria is CriteriaImpl && ((CriteriaImpl) ownerCriteria).InbuiltCriteria != null)
            {
                return new SqlString(ownerCriteria.Alias, SqlString.DOT, new DbObjectName(factory.Driver, variableName.FieldName));
            }

            return ((DaoFactoryImpl) factory).GetPersister(ownerCriteria.EntityName)
                .GetColumnName(options.DisableTableAlias ? null : ownerCriteria.Alias, variableName.FieldName);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override ICollection<TypedValue> GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            VariableName variableName = new VariableName(((VariableExpression)expression).Name);
            ExpressionContext expressionContext = criteria.ExpressionContext;

            // 区别处理查询量和变量
            if (expressionContext.Resource.Queriables.Contains(variableName.SourcePrefix))
            {
                // 按查询量处理
                return DataExpression.EmptyTypedValues;
            }

            // 按变量处理
            Edata variableData = expressionContext.VariableSources.Get<Edata>(criteria.Dao.RunningContext, variableName.SourcePrefix);
            Edata endData;
            Entity endEntity;
            if (String.IsNullOrEmpty(variableName.JoinPrefix))
            {
                endData = variableData;
                endEntity = endData.Entity;
            }
            else
            {
                JoinSequence joinSequence = JoinSequence.Parse(factory.EntityConfigurator, variableData.EntityName, variableName.JoinPrefix);
                endEntity = joinSequence.EndEntity;
                endData = joinSequence.InquiryFirst(criteria.Dao.RunningContext, variableData, null);
            }
            return new TypedValue[] {new TypedValue(endEntity.Fields[variableName.FieldName].DataType, endData != null ? endData[variableName.FieldName] : null)};
        }
    }
}