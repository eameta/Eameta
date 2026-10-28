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
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 关联实体字段（带关联关系的实体字段）
    /// </summary>
    public sealed class JoinField
    {
        private readonly JoinSequence joinSequence;
        private readonly EntityField field;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSequence"></param>
        /// <param name="field"></param>
        public JoinField(JoinSequence joinSequence, EntityField field)
        {
            ArgumentValidation.CheckNull(nameof(joinSequence), joinSequence);
            ArgumentValidation.CheckNull(nameof(field), field);
            this.joinSequence = joinSequence;
            this.field = field;
        }

        /// <summary>
        /// 关系序列
        /// </summary>
        public JoinSequence JoinSequence
        {
            get { return joinSequence; }
        }

        /// <summary>
        /// 实体字段
        /// </summary>
        public EntityField Field
        {
            get { return field; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return new VariableName(null, JoinSequence == null ? String.Empty :JoinSequence.ToString(), Field.Name).FullName;
        }

        /// <summary>
        /// 找出所有的关系字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startSourcePrefix"></param>
        /// <param name="startEntityName"></param>
        /// <param name="expression"></param>
        /// <param name="unique">去掉重复项</param>
        /// <returns></returns>
        public static List<JoinField> FindFields(IRunningContext runningContext, string startSourcePrefix, string startEntityName, Expression expression, bool unique)
        {
            return FindFields(runningContext.Service<IEntityService>().Configurator, startSourcePrefix, startEntityName, expression, unique);
        }

        /// <summary>
        /// 找出所有的关系字段
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startSourcePrefix"></param>
        /// <param name="startEntityName"></param>
        /// <param name="expression"></param>
        /// <param name="unique">去掉重复项</param>
        /// <returns></returns>
        public static List<JoinField> FindFields(EntityConfigurator entityConfigurator, string startSourcePrefix, string startEntityName, Expression expression, bool unique)
        {
            ArgumentValidation.CheckNull(nameof(entityConfigurator), entityConfigurator);
            ArgumentValidation.CheckEmpty(nameof(startEntityName), startEntityName);

            List<JoinField> results = new List<JoinField>();
            if (Expression.IsNullOrEmpty(expression))
            {
                return results;
            }

            startSourcePrefix = startSourcePrefix ?? String.Empty;
            foreach (Expression member in expression)
            {
                VariableExpression variableExpression = member as VariableExpression;
                if (variableExpression == null || variableExpression.VariableName.SourcePrefix != startSourcePrefix)
                {
                    continue;
                }

                JoinSequence joinSequence = JoinSequence.Parse(entityConfigurator, startEntityName, variableExpression.VariableName.JoinPrefix);
                results.Add(new JoinField(joinSequence, joinSequence.EndEntity.Fields[variableExpression.VariableName.FieldName]));
            }

            return unique ? CUtil.Unique<JoinField>(results) : results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startEntityName"></param>
        /// <param name="joinFieldName"></param>
        /// <returns></returns>
        public static JoinField Create(IRunningContext runningContext, string startEntityName, string joinFieldName)
        {
            return Create(runningContext.Service<IEntityService>().Configurator, startEntityName, joinFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="joinFieldName"></param>
        /// <returns></returns>
        public static JoinField Create(EntityConfigurator entityConfigurator, string startEntityName, string joinFieldName)
        {
            string sourcePrefix, joinPrefix, fieldName;
            VariableName.Split(joinFieldName, out sourcePrefix, out joinPrefix, out fieldName);
            JoinSequence joinSequence = JoinSequence.Parse(entityConfigurator, startEntityName, joinPrefix);
            return new JoinField(joinSequence, joinSequence.EndEntity.Fields[fieldName]);
        }
    }
}
