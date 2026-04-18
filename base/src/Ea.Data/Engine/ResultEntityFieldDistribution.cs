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
using System.Data;
using Ea.Data.Driver;
using Ea.Data.Expressive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 实体项分配
    /// </summary>
    internal sealed class ResultEntityFieldDistribution : ResultItemDistribution
    {
        private readonly DataType dataType;
        private readonly string fieldName;
        private readonly string criteriaKey;

        private readonly string tableAlias;
        private readonly string columnName;

        /// <summary>
        /// 实体字段分配（仅用于在主查询上的实体字段）
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="field"></param>
        /// <param name="tableAlias"></param>
        /// <param name="columnAlias"></param>
        public ResultEntityFieldDistribution(AbstractDriver driver, EntityField field, string tableAlias, string columnAlias)
            : base(columnAlias)
        {
            fieldName = field.Name;
            columnName = field.Name;
            this.tableAlias = tableAlias;
            dataType = field.DataType;
        }

        /// <summary>
        /// 实体字段分配
        /// </summary>
        /// <param name="fieldExpression"></param>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="columAlias"></param>
        public ResultEntityFieldDistribution(VariableExpression fieldExpression, IDaoFactory factory, ICriteria criteria, string columAlias)
            : base(columAlias)
        {
            VariableName variableName = new VariableName(fieldExpression.Name);
            ICriteria ownerCriteria;
            EntityVariable.ParseField(factory, criteria, variableName, out ownerCriteria);
            fieldName = variableName.FieldName;

            // 处理实体项位于主查询接口的情况
            // 以及Join子查询接口（非内嵌查询）的情况
            if (ownerCriteria.EntityName != null)
            {
                // 处理实体项位于主查询接口的情况
                EntityPersister persister = ((DaoFactoryImpl) factory).GetPersister(ownerCriteria.EntityName);
                EntityField field = persister.Entity.Fields[fieldName];

                dataType = field.DataType;
                criteriaKey = ownerCriteria.Key;
                tableAlias = ownerCriteria.Alias;
                columnName = field.Name;
                return;
            }

            // 处理Join子查询接口再内嵌查询接口的情况
            if (ownerCriteria is IJoinCriteria && ((IJoinCriteria) ownerCriteria).InbuiltCriteria != null)
            {
                // 处理实体项来自Join子句上的情况
                criteriaKey = ownerCriteria.Key;
                tableAlias = ownerCriteria.Alias;
                columnName = fieldName;

                // 注意这里的fieldName并不是真正的实体字段，而是内嵌查询选择项的别名，如：
                // SELECT t1.*, t2.f1, t2.f2 FROM [T1] AS t1
                //     INNER JOIN (SELECT F1 AS f1, F2 AS f2 FROM [T2]) AS t2 ON ...
                // 其中 t2.f1, t2.f2 中的f1和f2就不是实体项名，而是查询选择项别名。

                CriteriaImpl inbuiltCriteria = (CriteriaImpl) ((IJoinCriteria) ownerCriteria).InbuiltCriteria;
                dataType = inbuiltCriteria.SelectList[fieldName].DataType;
                return;
            }

            // 处理内嵌查询的情况
            if (ownerCriteria is CriteriaImpl && ((CriteriaImpl) ownerCriteria).InbuiltCriteria != null)
            {
                // 处理实体项来自Join子句上的情况
                criteriaKey = ownerCriteria.Key;
                tableAlias = ownerCriteria.Alias;
                columnName = fieldName;

                // 注意这里的itemName并不是真正的实体项，而是内嵌查询选择项的别名，如：
                // SELECT t1.f1, t1.f2 FROM (SELECT F1 AS f1, F2 AS f2 FROM [T2]) AS t1
                // 其中 t1.f1, t1.f2 中的f1和f2就不是实体项名，而是查询选择项别名。

                CriteriaImpl inbuiltCriteria = ((CriteriaImpl) ownerCriteria).InbuiltCriteria;
                dataType = inbuiltCriteria.SelectList[fieldName].DataType;
                return;
            }

            throw new NotSupportedException();
        }

        /// <summary>
        /// 实体项名
        /// </summary>
        public string FieldName
        {
            get { return fieldName; }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public override DataType DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 装填数据
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="data"></param>
        /// <param name="reader"></param>
        public override void Fill(DaoImpl daoImpl, Edata data, IDataReader reader)
        {
            Edata target = GetTarget(daoImpl, data);
            target.GetInternal()[target.Entity.Fields[FieldName].Index] = daoImpl.Driver.DataTypes.NullSafeGet(DataType, reader, Index);
        }

        /// <summary>
        /// 获取目标表
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private Edata GetTarget(DaoImpl daoImpl, Edata data)
        {
            if (String.IsNullOrEmpty(criteriaKey))
            {
                return data;
            }

            return GetOrCreateByVariablePrefix(daoImpl, data, criteriaKey);
        }

        /// <summary>
        /// 根据变量前缀获取或创建待装填的目标数据
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="root"></param>
        /// <param name="variablePrefix"></param>
        /// <returns></returns>
        private static Edata GetOrCreateByVariablePrefix(DaoImpl daoImpl, Edata root, string variablePrefix)
        {
            string sourcePrefix, joinPrefix;
            VariableName.Split(variablePrefix, out sourcePrefix, out joinPrefix);

            if (!String.IsNullOrEmpty(sourcePrefix))
            {
                throw new NotSupportedException("目前尚未支持多数据源的目标数据装载。");
            }

            Edata result = root.GetJoin(joinPrefix, () =>
            {
                JoinSequence sequence = JoinSequence.Parse(daoImpl.EntityConfigurator, root.EntityName, joinPrefix);
                Entity endEntity = sequence.EndEntity;
                return new Edata(endEntity) { Status = DataStatus.Existing};
            });

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="selectFragment"></param>
        /// <param name="sqlOptions"></param>
        public override void AddToFragment(SelectFragment selectFragment, SqlOptions sqlOptions)
        {
            selectFragment.AddColumn(sqlOptions.DisableTableAlias ? null : tableAlias, columnName, GetFieldAlias());
        }
    }
}