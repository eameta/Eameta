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
using System.Linq;
using Ea.Data.Properties;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public static class EntityVariable
    {
        #region 根据字段名及表达式资源获取字段模型

        /// <summary>
        /// 根据字段名及表达式资源获取字段模型
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static EntityField GetField(EntityConfigurator configurator, ExpressionResource expressionResource, VariableName variableName)
        {
            ArgumentValidation.CheckNull(nameof(configurator), configurator);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            ArgumentValidation.CheckNull(nameof(variableName), variableName);

            DataItemResource dataItemResource = expressionResource.GetBySourcePrefix(variableName.SourcePrefix);

            Entity endEntity;
            if (string.IsNullOrEmpty(variableName.JoinPrefix))
            {
                endEntity = configurator.Get(dataItemResource.GetSpec<Entity>().Name);
            }
            else
            {
                JoinSequence joinSequence = JoinSequence.Parse(configurator, dataItemResource.GetSpec<Entity>().Name, variableName.JoinPrefix);
                endEntity = joinSequence.EndEntity;
            }

            return endEntity.Fields[variableName.FieldName];
        }

        #endregion

        /// <summary>
        /// 分析实体字段变量名称（如果有关系前缀的话，自动生成关系前缀对应的JOIN子句）
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="variableName"></param>
        /// <param name="ownerCriteria"></param>
        internal static void ParseField(IDaoFactory factory, ICriteria criteria, VariableName variableName, out ICriteria ownerCriteria)
        {
            if (criteria.TryGetJoinedCriteria(variableName.SourcePrefix, variableName.JoinPrefix, out ownerCriteria))
            {
                return;
            }

            // 创建关联子句
            if (!String.IsNullOrEmpty(variableName.JoinPrefix))
            {
                Entity entity = factory.EntityConfigurator.Get(criteria.EntityName);
                JoinSequence joinSequence = JoinSequence.Parse(factory.EntityConfigurator, entity.ViewPrimaryEntityName ?? entity.Name, variableName.JoinPrefix);
                ownerCriteria = joinSequence.EnsureJoinCriteria(criteria, variableName.SourcePrefix);
                return;
            }

            throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Expressive_EntityVariable_SourceNotExisted, variableName.SourcePrefix));
        }

        /// <summary>
        /// 是否存在关联关系
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static bool HasJoin(ICriteria criteria, Expression expression)
        {
#if DEBUG
            Debug.AssertIsNotNull(criteria);
#endif

            if (expression == null)
            {
                return false;
            }

            foreach (Expression member in expression)
            {
                VariableExpression variableExpression = member as VariableExpression;
                if (variableExpression != null && !String.IsNullOrEmpty(new VariableName(variableExpression.Name).JoinPrefix))
                {
                    return true;
                }
            }
            return false;
        }

        #region 判断当前表达式是否存在发散关系（负向的非一一对应关系）

        /// <summary>
        /// 判断当前表达式是否存在发散关系（负向的非一一对应关系）
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static bool IsRadiant(ICriteria criteria, Expression expression)
        {
#if DEBUG
            Debug.AssertIsNotNull(criteria);
#endif
            return IsRadiant(criteria.Dao.EntityConfigurator, criteria.ExpressionContext.Resource, expression);
        }

        /// <summary>
        /// 判断当前表达式是否存在发散关系
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static bool IsRadiant(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(resource), resource);
            return IsRadiant(runningContext.Service<IEntityService>().Configurator, resource, expression);
        }

        /// <summary>
        /// 判断当前表达式是否存在发散关系
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        private static bool IsRadiant(EntityConfigurator entityConfigurator, ExpressionResource resource, Expression expression)
        {
            if (expression == null)
            {
                return false;
            }

            foreach (Expression member in expression)
            {
                VariableExpression variableExpression = member as VariableExpression;
                if (variableExpression == null)
                {
                    continue;
                }

                VariableName variableName = new VariableName(variableExpression.Name);
                if (String.IsNullOrEmpty(variableName.JoinPrefix) || !resource.Queriables.Contains(variableName.SourcePrefix))
                {
                    // 无连接关系或不是查询量时，跳过分析
                    continue;
                }

                Entity entity = entityConfigurator.Get(resource.Queriables.Get(variableName.SourcePrefix).GetSpec<Entity>().Name);
                JoinSequence sequence = JoinSequence.Parse(entityConfigurator, entity.ViewPrimaryEntityName ?? entity.Name, variableName.JoinPrefix);
                if (sequence.IsRadiant)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 获取指定数据源的字段范围

        /// <summary>
        /// 获取指定数据源的字段范围
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static JoinFieldBits GetFieldBits(EntityConfigurator configurator, ExpressionResource expressionResource, string sourcePrefix, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(configurator), configurator);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);
            ArgumentValidation.CheckNull(nameof(expression), expression);

            DataItemResource dataItemResource = expressionResource.GetBySourcePrefix(sourcePrefix);
            JoinFieldBits root = new JoinFieldBits(configurator.Get(dataItemResource.GetSpec<Entity>().Name));

            foreach (Expression item in expression)
            {
                VariableName variableName;
                if (!VariableName.TryParse(item, out variableName))
                {
                    continue;
                }

                if (variableName.SourcePrefix != sourcePrefix && variableName.SourcePrefix != dataItemResource.Alias)
                {
                    continue;
                }

                // 关系字段本身
                if (!String.IsNullOrEmpty(variableName.JoinPrefix))
                {
                    JoinSegment firstSegment = JoinSequence.Parse(configurator, root.Entity.Name, variableName.JoinPrefix).First;
                    if (!firstSegment.IsNegative)
                    {
                        JoinEntityFieldBits rootFieldBits = root.EnsureRoot();
                        if (firstSegment.Sicite != null)
                        {
                            rootFieldBits.Add(firstSegment.Sicite.LocalIdField);
                        }
                        else if (firstSegment.Bicite != null)
                        {
                            rootFieldBits.Add(firstSegment.Bicite.LocalIdField);
                            rootFieldBits.Add(firstSegment.Bicite.LocalTargetField);
                        }
                        else
                        {
                            rootFieldBits.Add(firstSegment.IntCite.LocalIdField);
                        }
                    }
                }

                // 关系关联表中的字段
                JoinEntityFieldBits joinEntityFieldBits = root.EnsureJoinEntity(configurator, variableName.JoinPrefix);
                joinEntityFieldBits.Add(variableName.FieldName);
            }
            return root;
        }

        #endregion

        #region 获取指定数据源的字段

        /// <summary>
        /// 获取指定数据源的字段
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static List<EntityField> GetFields(EntityConfigurator configurator, ExpressionResource expressionResource, string sourcePrefix, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(configurator), configurator);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);
            ArgumentValidation.CheckNull(nameof(expression), expression);

            DataItemResource dataItemResource = expressionResource.GetBySourcePrefix(sourcePrefix);

            List<EntityField> root = new ();

            foreach (Expression item in expression)
            {
                VariableName variableName;
                if (!VariableName.TryParse(item, out variableName))
                {
                    continue;
                }

                if (variableName.SourcePrefix != sourcePrefix && variableName.SourcePrefix != dataItemResource.Alias)
                {
                    continue;
                }

                Entity entity = dataItemResource.GetSpec<Entity>();

                // 关系字段本身
                if (!String.IsNullOrEmpty(variableName.JoinPrefix))
                {
                    JoinSegment firstSegment = JoinSequence.Parse(configurator, entity.Name, variableName.JoinPrefix).First;
                    if (!firstSegment.IsNegative)
                    {
                        if (firstSegment.Sicite != null)
                        {
                            root.Add(firstSegment.Sicite.LocalIdField);
                        }
                        else if (firstSegment.Bicite != null)
                        {
                            root.Add(firstSegment.Bicite.LocalIdField);
                            root.Add(firstSegment.Bicite.LocalTargetField);
                        }
                        else
                        {
                            root.Add(firstSegment.IntCite.LocalIdField);
                        }
                    }
                }

                // 关系关联表中的字段
                root.Add(entity.Fields[variableName.FieldName]);
            }

            return root;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(string fieldName, object value)
        {
            return new EqExpression(new VariableExpression(fieldName), ValueExpression.Create(value));
        }
    }
}