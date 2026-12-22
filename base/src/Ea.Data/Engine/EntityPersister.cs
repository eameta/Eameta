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

using Ea.Data.Driver;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.Properties;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using Ea.Expressive;
using Quartz;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Threading.Tasks;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class EntityPersister
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractDriver driver;
        private readonly DaoFactoryImpl factory;
        private readonly Entity entity;
        private readonly SchemaTable schemaTable;
        private readonly string tableName;
        private readonly EntityField[] fields;
        private readonly Dictionary<string, (IList<string>, string)> uniqueFields;
        private readonly string[] fieldNames;
        private readonly string[] columnNames;
        private readonly string[] columnAliases;
        private readonly bool[] nullables;
        private readonly bool[] blobs;
        private readonly bool[] updatables;
        private readonly bool[] insertables;
        private readonly bool hasIdentifier;
        private readonly EntityField idField;
        private readonly string idColumnName;

        private readonly SqlString sqlStringOfDelete;
        private readonly SqlString sqlStringOfInsert;
        private readonly SqlString sqlStringOfUpdate;
        private readonly SqlString sqlStringOfExists;
        private readonly EntityLoader loader;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="factory"></param>
        /// <param name="entity"></param>
        internal EntityPersister(AbstractDriver driver, DaoFactoryImpl factory, Entity entity)
        {
#if DEBUG
            Debug.AssertIsNotNull(driver);
            Debug.AssertIsNotNull(factory);
            Debug.AssertIsNotNull(entity);
#endif

            this.driver = driver;
            this.factory = factory;
            this.entity = entity;

            schemaTable = new SchemaTable(entity.Name);

            tableName = entity.Name;
            fields = new EntityField[entity.Fields.Count];
            fieldNames = new string[fields.Length];
            columnNames = new string[fields.Length];
            columnAliases = new string[fields.Length];
            blobs = new bool[fields.Length];
            nullables = new bool[fields.Length];
            updatables = new bool[fields.Length];
            insertables = new bool[fields.Length];
            int index = 0;
            uniqueFields = new ();
            foreach (EntityField field in entity.Fields)
            {
                SchemaColumn column = new SchemaColumn(driver, field);
                schemaTable.Columns.Add(column);

                fields[index] = field;
                if (field.Unique)
                {
                    uniqueFields.Add(field.GetUniqueName(), (field.GetUniqueFieldNames(), field.Name));
                }
                fieldNames[index] = field.Name;
                columnNames[index] = field.Name;
                columnAliases[index] = column.Alias(driver);
                blobs[index] = column.IsBlob;
                nullables[index] = field.Nullable;
                updatables[index] = true;
                insertables[index] = true;
                index++;
            }

            hasIdentifier = entity.HasIdField;
            if (hasIdentifier)
            {
                idField = entity.IdField;
                idColumnName = idField.Name;
                schemaTable.KeyColumnName = idColumnName;
            }

            sqlStringOfInsert = BuildSqlStringOfInsert();
            sqlStringOfDelete = BuildSqlStringOfDelete();
            sqlStringOfUpdate = BuildSqlStringOfUpdate(insertables);
            sqlStringOfExists = BuildSqlStringOfContains();

            loader = new EntityLoader(factory, this, idColumnName, idField != null ? idField.DataType : null);
        }

        /// <summary>
        /// 
        /// </summary>
        public SchemaTable Table
        {
            get { return schemaTable; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField[] Fields
        {
            get { return fields; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] FieldNames
        {
            get { return fieldNames; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] ColumnNames
        {
            get { return columnNames; }
        }

        /// <summary>
        /// 唯一约束字段
        /// </summary>
        public Dictionary<string, (IList<string>, string)> UniqueFields
        {
            get { return uniqueFields; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool[] Nullables
        {
            get { return nullables; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool IsBlob(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return blobs[field.Index];
        }

        #region 生成Sql语句

        /// <summary>
        /// 生成INSERT语句
        /// </summary>
        /// <returns></returns>
        private SqlString BuildSqlStringOfInsert()
        {
            SqlStringOfInsertBuilder builder = new SqlStringOfInsertBuilder(tableName);

            for (int i = 0; i < fields.Length; i++)
            {
                EntityField field = fields[i];
                builder.AddColumn(columnNames[i], field.DataType);
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 生成 INSERT INTO ... SELECT 子句
        /// </summary>
        /// <param name="targetFieldNames"></param>
        /// <param name="selectSqlString"></param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfInsertSelect(IEnumerable<string> targetFieldNames, SqlString selectSqlString)
        {
            SqlStringOfInsertBuilder builder = new SqlStringOfInsertBuilder(tableName);

            if (targetFieldNames != null)
            {
                foreach (string fieldName in targetFieldNames)
                {
                    EntityField field = entity.Fields[fieldName];
                    builder.AddColumn(columnNames[field.Index], field.DataType);
                }
            }
            else
            {
                for (int i = 0; i < fields.Length; i++)
                {
                    EntityField field = fields[i];
                    builder.AddColumn(columnNames[i], field.DataType);
                }
            }

            return builder.ToSqlString(selectSqlString);
        }

        /// <summary>
        /// 生成 UPDATE...FROM...语句（对于不支持对视图进行更新的情况，简化为简单方式）
        /// </summary>
        /// <param name="criteriaImpl"></param>
        /// <param name="entityAlias"></param>
        /// <param name="targetFieldNames"></param>
        /// <param name="returnFieldNames"></param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfUpdateFrom(CriteriaImpl criteriaImpl, string entityAlias, string[] targetFieldNames, string[] returnFieldNames = null)
        {
            if (criteriaImpl.SelectList.Count != targetFieldNames.Length)
            {
                // 批量更新的目标字段数量与查询提供的字段数量不一致。
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_EntityPersister_BuildSqlStringOfUpdateFromFieldCountNotEqual, targetFieldNames.Length, criteriaImpl.SelectList.Count));
            }

            // 表达式是否省略表别名由 driver 决定，保持各数据库的既有行为
            SqlOptions sqlOptions = new SqlOptions(this.driver.UpdateFromExpressionWithoutTableAlias);

            UpdateFromContext context = new UpdateFromContext
            {
                TableName = tableName,
                TableAlias = entityAlias ?? tableName,
                KeyColumnName = hasIdentifier ? idColumnName : null,
                ReturnFieldNames = returnFieldNames,
            };

            for (int i = 0; i < targetFieldNames.Length; i++)
            {
                int index = entity.Fields[targetFieldNames[i]].Index;
                context.Columns.Add(new UpdateFromColumn(columnNames[index], criteriaImpl.GetSqlOfSelect(i, sqlOptions)));
            }

            if (driver.IsSupportJoinedBatchUpdate)
            {
                // 数据库能以自身语法表达"带关联的批量更新"：
                // SQL Server 用 UPDATE...FROM...，PostgreSQL 用 CTE（见 AbstractPostgreSqlDriver）。
                // 具体语句由 driver 生成，业务层不感知方言差异。
                context.FromPart = criteriaImpl.GetSqlStringOfList(false);
            }
            else if (criteriaImpl.Joins.Count > 0)
            {
                // 存在多个子句时，必须按UPDATE...FROM...JOIN...的形式。
                // 但当前数据库不支持这种格式的SQL语句。
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_EntityPersister_NotSupportUpdateFromStatement, driver.GetType().Name));
            }
            else
            {
                // 无关联的简化更新：仅拼接 WHERE 片段
                context.WherePart = criteriaImpl.GetSqlStringOfSelectWithoutFrom();
            }

            return driver.BuildUpdateFromSqlString(context);
        }

        /// <summary>
        /// 生成 DELETE...FROM... 子句
        /// </summary>
        /// <param name="criteriaImpl"></param>
        /// <param name="tableAlias"></param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfDeleteFrom(CriteriaImpl criteriaImpl, string tableAlias)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            if (driver.DeleteFromIsSupport)
            {
                if (driver.DeleteAliasIsSupport)
                {
                    builder.Add("DELETE ").Add(criteriaImpl.Alias).Add(criteriaImpl.GetSqlStringOfList(false));
                }
                else
                {
                    builder.Add("DELETE ").Add(criteriaImpl.GetSqlStringOfList(false));
                }
            }
            else
            {
                // 不支持复杂的针对视图（连接表）的删除
                if (criteriaImpl.Joins.Count > 0)
                {
                    throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_EntityPersister_NotSupportUpdateFromStatement, driver.GetType().Name));
                }
                builder.Add("DELETE ").Add(criteriaImpl.GetSqlStringOfList(false, true));
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 简单的UPDATE语句
        /// </summary>
        /// <param name="includeFields"></param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfUpdate(bool[] includeFields)
        {
            return BuildSqlStringOfUpdate(includeFields, null);
        }

        /// <summary>
        /// 简单的UPDATE语句
        /// </summary>
        /// <param name="includeFields"></param>
        /// <param name="checkVersions">本次需要强制版本检查的字段标志数组</param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfUpdate(bool[] includeFields, bool[] checkVersions)
        {
            return CreateSqlStringOfUpdateBuilder(includeFields, checkVersions).ToSqlString();
        }

        /// <summary>
        /// 生成 UPDATE 语句构建工具
        /// </summary>
        /// <param name="includeFields">本次更新涉及的字段标志数组</param>
        /// <param name="checkVersions">本次需要强制版本检查的字段标志数组</param>
        /// <returns></returns>
        private SqlStringOfUpdateBuilder CreateSqlStringOfUpdateBuilder(bool[] includeFields, bool[] checkVersions)
        {
            SqlStringOfUpdateBuilder builder = new SqlStringOfUpdateBuilder(tableName);

            if (HasIdentifier)
            {
                builder.SetIdentityColumn(idColumnName, idField.DataType);
            }

            for (int i = 0; i < fields.Length; i++)
            {
                if (includeFields[i])
                {
                    EntityField field = fields[i];
                    builder.AddColumn(columnNames[i], field.DataType, field.IsUpdatingWithOffset, false);
                }
            }

            // 版本检查条件统一按字段索引顺序加入 WHERE；
            // 显式指定检查的字段即使本次未发生变化（未 dirty）也要比较旧值。
            // 此顺序必须与 FillCommand 的参数绑定顺序保持一致。
            for (int i = 0; i < fields.Length; i++)
            {
                if (IsCheckVersionField(i, checkVersions))
                {
                    builder.AddWhereFragment(columnNames[i], fields[i].DataType, " = ");
                }
            }

            return builder;
        }

        /// <summary>
        /// 判断指定字段是否需要追加旧值比较条件
        /// </summary>
        /// <param name="index">字段索引</param>
        /// <param name="checkVersions">本次需要强制版本检查的字段标志数组</param>
        /// <returns></returns>
        private bool IsCheckVersionField(int index, bool[] checkVersions)
        {
            // 显式指定检查的字段或字段自身配置了版本检查：即使本次未发生变化也要比较旧值
            return fields[index].IsUpdatingWithCheckVersion
                || (checkVersions != null && checkVersions[index]);
        }

        /// <summary>
        /// 是否存在字段自身配置了版本检查
        /// </summary>
        /// <returns></returns>
        private bool HasConfiguredCheckVersionFields()
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i].IsUpdatingWithCheckVersion)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="useId">是否使用主键</param>
        /// <param name="fieldNameValues">待更新字段名和值列表</param>
        /// <param name="condition">条件表达式</param>
        /// <returns></returns>
        private SqlStringOfUpdateBuilder CreateSqlStringOfUpdateBuilder(DaoImpl daoImpl, bool useId, NameObjectCollection fieldNameValues, Expression condition)
        {
            SqlStringOfUpdateBuilder builder = new SqlStringOfUpdateBuilder(tableName);

            if (HasIdentifier && useId)
            {
                builder.SetIdentityColumn(idColumnName, idField.DataType);
            }

            foreach (string fieldName in fieldNameValues.Keys)
            {
                EntityField field = entity.Fields[fieldName];
                builder.AddColumn(columnNames[field.Index], field.DataType, false, false);
            }

            if (!Expression.IsNullOrEmpty(condition))
            {
                ICriteria criteria = daoImpl.CreateCriteria(entity.Name);
                builder.AddWhereFragment(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, new SqlOptions(true), condition));
            }

            return builder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private SqlString BuildSqlStringOfDelete()
        {
            return BuildSqlStringOfDelete(null);
        }

        /// <summary>
        /// 生成 DELETE 语句
        /// </summary>
        /// <param name="checkVersions">需要追加旧值比较条件的字段标志数组；为空时沿用基础删除语句</param>
        /// <returns></returns>
        private SqlString BuildSqlStringOfDelete(bool[] checkVersions)
        {
            if (checkVersions == null)
            {
                SqlStringOfDeleteBuilder baseBuilder = new SqlStringOfDeleteBuilder(tableName);

                if (HasIdentifier)
                {
                    baseBuilder.SetIdentityColumn(idColumnName, idField.DataType);
                }
                else
                {
                    for (int i = 0; i < fields.Length; i++)
                    {
                        baseBuilder.AddWhereFragment(columnNames[i], fields[i].DataType, "=");
                    }
                }

                return baseBuilder.ToSqlString();
            }

            SqlStringOfDeleteBuilder builder = new SqlStringOfDeleteBuilder(tableName);

            if (HasIdentifier)
            {
                builder.SetIdentityColumn(idColumnName, idField.DataType);
                // 顺序必须与 Delete 参数绑定顺序一致
                for (int i = 0; i < fields.Length; i++)
                {
                    if (IsCheckVersionField(i, checkVersions))
                    {
                        builder.AddWhereFragment(columnNames[i], fields[i].DataType, " = ");
                    }
                }
            }
            else
            {
                // 无标识表按所有字段比较，已经覆盖全部旧值条件
                for (int i = 0; i < fields.Length; i++)
                {
                    builder.AddWhereFragment(columnNames[i], fields[i].DataType, "=");
                }
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 生成判断数据是否存在的语句
        /// </summary>
        /// <returns></returns>
        private SqlString BuildSqlStringOfContains()
        {
            SqlStringOfSimpleSelectBuilder builder = new SqlStringOfSimpleSelectBuilder(tableName)
                .AddColumn(new SqlString("COUNT(1)"));

            if (HasIdentifier)
            {
                builder.SetIdentityColumn(idColumnName, idField.DataType);
            }
            else
            {
                for (int i = 0; i < fields.Length; i++)
                {
                    builder.AddWhereFragment(columnNames[i], fields[i].DataType, "=");
                }
            }

            return builder.ToSqlString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return entity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasIdentifier
        {
            get { return hasIdentifier; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField IdField
        {
            get { return idField; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdColumnName
        {
            get { return idColumnName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="alias"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public SqlString GetColumnName(string alias, string fieldName)
        {
            SchemaColumn column = Table.Columns[entity.Fields[fieldName].Index];
            return string.IsNullOrEmpty(alias)
                         ? new SqlString(new DbObjectName(driver, column.Name))
                         : new SqlString(alias, SqlString.DOT, new DbObjectName(driver, column.Name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="id"></param>
        /// <param name="includeFields"></param>
        /// <param name="values"></param>
        /// <param name="command"></param>
        /// <param name="originalValues"></param>
        /// <param name="checkVersions">本次需要强制版本检查的字段标志数组</param>
        private int FillCommand(Kernel kernel, Comb id, bool[] includeFields, object[] values, IDbCommand command, object[] originalValues, bool[] checkVersions = null)
        {
#if DEBUG
            Debug.AssertIsNotNull(command);
#endif

            DataTypeSqlAdapterManager dataTypeSqlAdapterManager = driver.DataTypes;
            int index = 0;

            if (values != null)
            {
                for (int i = 0; i < includeFields.Length; i++)
                {
                    if (includeFields[i])
                    {
                        EntityField field = fields[i];
                        object value;
                        if (field.IsUpdatingWithOffset && originalValues != null)
                        {
                            value = Eval.Subtract(kernel, values[i], originalValues[i]);
                        }
                        else
                        {
                            value = values[i];
                        }
                        dataTypeSqlAdapterManager.NullSafeSetParameter(field.DataType, command, index, value);
                        index++;
                    }
                }
            }

            if (id != Comb.Empty)
            {
                dataTypeSqlAdapterManager.NullSafeSetParameter(idField.DataType, command, index, id);
                index++;
            }

            // 版本检查条件（显式指定检查的字段即使本次未变化也要绑定旧值，顺序与 WHERE 一致）
            if (originalValues != null)
            {
                for (int i = 0; i < includeFields.Length; i++)
                {
                    if (IsCheckVersionField(i, checkVersions))
                    {
                        dataTypeSqlAdapterManager.NullSafeSetParameter(fields[i].DataType, command, index, originalValues[i]);
                        index++;
                    }
                }
            }

            return index;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="fieldNameValues"></param>
        /// <param name="condition"></param>
        private int FillCommand(DaoImpl daoImpl, Comb id, IDbCommand command, NameObjectCollection fieldNameValues, Expression condition)
        {
#if DEBUG
            Debug.AssertIsNotNull(command);
#endif

            DataTypeSqlAdapterManager dataTypeSqlAdapterManager = driver.DataTypes;
            int index = 0;

            foreach (string fieldName in fieldNameValues.Keys)
            {
                EntityField field = entity.Fields[fieldName];
                dataTypeSqlAdapterManager.NullSafeSetParameter(field.DataType, command, index, fieldNameValues[fieldName]);
                index++;
            }

            if (HasIdentifier && !id.IsEmpty)
            {
                dataTypeSqlAdapterManager.NullSafeSetParameter(idField.DataType, command, index, id);
                index++;
            }

            // 查询条件
            if (!Expression.IsNullOrEmpty(condition))
            {
                ICriteria criteria = daoImpl.CreateCriteria(entity.Name);
                ICollection<TypedValue> typedValues = ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, SqlOptions.Empty, condition);
                foreach(TypedValue typedValue in typedValues)
                {
                    dataTypeSqlAdapterManager.NullSafeSetParameter(typedValue.Type, command, index, typedValue.Value);
                    index++;

                }
            }

            return index;
        }

        #region 查询

        #region 数据载入

        /// <summary>
        /// 载入数据实体
        /// </summary>
        /// <param name="id">数据标识</param>
        /// <param name="daoImpl">数据访问对象</param>
        /// <returns></returns>
        public Edata Load(DaoImpl daoImpl, Comb id)
        {
            return loader.Load(daoImpl, id);
        }

        /// <summary>
        /// 载入数据实体
        /// </summary>
        /// <param name="id">数据标识</param>
        /// <param name="daoImpl">数据访问对象</param>
        /// <returns></returns>
        public async Task<Edata> LoadAsync(DaoImpl daoImpl, Comb id)
        {
            return loader.Load(daoImpl, id);
        }

        #region 数据载入子句的生成

        /// <summary>
        /// 得到 FROM 子句中的表名称片断
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="alias"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public SqlString FromTableFragment(DaoImpl daoImpl, string alias, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            if (Entity.IsView)
            {
                CriteriaImpl inbuiltCriteria = GetViewCriteria(daoImpl, viewCriteriaCreated);
                if (String.IsNullOrEmpty(alias))
                {
                    return new SqlString(SqlString.OpenParen)
                        .Append(inbuiltCriteria.GetSqlStringOfList(true, false))
                        .Append(SqlString.ClosedParen);
                }
                return new SqlString(SqlString.OpenParen)
                    .Append(inbuiltCriteria.GetSqlStringOfList(true, false))
                    .Append(SqlString.ClosedParen)
                    .Append(SqlString.WHITESPACE)
                    .Append(alias);
            }

            return String.IsNullOrEmpty(alias)
                         ? new SqlString(new DbObjectName(driver, TableName))
                         : new SqlString(new DbObjectName(driver, TableName), SqlString.WHITESPACE, alias);
        }

        /// <summary>
        /// 创建视图的基本SQL语句
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal CriteriaImpl GetViewCriteria(DaoImpl daoImpl, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            if (!Entity.HasAggregation)
            {
                // 不含聚合时，直接按普通SELECT查询处理
                ICriteria criteria = daoImpl.CreateCriteria(Entity.ViewPrimaryEntityName);
                if (!Expression.IsNullOrEmpty(Entity.ViewPrimaryCondition))
                {
                    criteria.Add(Entity.ViewPrimaryCondition);
                }
                foreach (EntityField field in Entity.Fields)
                {
                    criteria.AddSelect(field.Expression, field.Name);
                }

                viewCriteriaCreated?.Invoke(daoImpl, criteria);
                return (CriteriaImpl) criteria;
            }

            // 含有聚合时，需要特别处理，因为如果存在发散型子表查询，则数据就可能发生错误
            // 所以需要使用带有DISTINCT的内嵌查询，然后对内嵌查询进行聚合

            ICriteria inbuiltCriteria = daoImpl.CreateCriteria(Entity.ViewPrimaryEntityName).Distinct();
            if (!Expression.IsNullOrEmpty(Entity.ViewPrimaryCondition))
            {
                inbuiltCriteria.Add(Entity.ViewPrimaryCondition);
            }
            // 1. 分析出视图实体项使用的所有原生实体项，并按显示名称建立别名和原生实体项表达式的映射
            Dictionary<string, string> viewOriginalFieldAliasMap = new Dictionary<string, string>();
            foreach (EntityField field in Entity.Fields)
            {
                foreach (VariableExpression variableExpression in VariableExpression.FindAll(field.Expression))
                {
                    if (!viewOriginalFieldAliasMap.ContainsKey(variableExpression.Name))
                    {
                        viewOriginalFieldAliasMap.Add(variableExpression.Name, inbuiltCriteria.GenerateSelectAlias());
                    }
                }
            }

            // 2. 将原生实体项作为内嵌查询的选择项
            foreach (KeyValuePair<string, string> pair in viewOriginalFieldAliasMap)
            {
                inbuiltCriteria.AddSelect(new VariableExpression(pair.Key), pair.Value);
            }
            // 特别注意将原生实体的标识实体项加入，这样使用DISTINCT才正确
            Entity viewPrimaryEntity = daoImpl.EntityConfigurator.Get(inbuiltCriteria.EntityName);
            if (viewPrimaryEntity.HasIdField)
            {
                inbuiltCriteria.AddSelect(viewPrimaryEntity.IdField.ToExpression());
            }

            // 3. 对内嵌查询调用外部委托方法
            viewCriteriaCreated?.Invoke(daoImpl, inbuiltCriteria);

            // 4. 创建针对内嵌查询的聚合查询
            ICriteria convergingCriteria = daoImpl.CreateCriteria((CriteriaImpl) inbuiltCriteria);
            foreach (EntityField field in Entity.Fields)
            {
                Expression expression = field.Expression;
                expression = expression.Replace(iterator =>
                    {
                        if (iterator is VariableExpression variableExpression)
                        {
                            return new VariableExpression(viewOriginalFieldAliasMap[variableExpression.Name]);
                        }
                        return iterator;
                    });

                if (field.HasAggregation)
                {
                    convergingCriteria.AddSelect(expression, field.Name);
                }
                else
                {
                    convergingCriteria.AddGroupBy(expression, field.Name);
                }
            }

            ExpressionContext expressionContext = new(inbuiltCriteria.ExpressionContext, inbuiltCriteria.ExpressionContext.Resource);
            expressionContext.VariableSources.Remove(String.Empty);
            //expressionContext.Resource.RemoveVariable(String.Empty);
            return (CriteriaImpl) convergingCriteria;
        }

        /// <summary>
        /// 表名称
        /// </summary>
        public string TableName
        {
            get { return tableName; }
        }

        #endregion

        #endregion

        /// <summary>
        /// 判断具有指定值的数据是否存在
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="id">数据标识</param>
        /// <returns></returns>
        public bool Contains(DaoImpl dao, Comb id)
        {
            try
            {
                IDbCommand command = dao.Batcher.PrepareCommand(sqlStringOfExists);
                try
                {
                    Kernel kernel = dao.RunningContext.Kernel;

                    FillCommand(kernel, id, null, null, command, null);

                    Edata data;
                    if (dao.Cache.Edata.TryGet(new DataKey(Entity.Sn, id), out data))
                    {
                        return true;
                    }

                    int count = Convert.ToInt32(dao.Batcher.ExecuteScalar(command));
                    return count > 0;
                }
                finally
                {
                    dao.Batcher.CloseCommand(command);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute scalar with sql: {sqlStringOfExists}", ex);
                throw new QueryException("Fail to execute scalar.", ex);
            }
        }

        #endregion

        #region 数据新增、删除、修改

        #region 新增

        /// <summary>
        /// 插入数据实体
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="values">进行操作的字段列表</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public int Insert(DaoImpl daoImpl, object[] values, Edata data)
        {
            if (!Entity.Writable)
            {
                throw new NotSupportedException("实体不允许写入动作，不支持数据插入。");
            }

            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlStringOfInsert);
            FillCommand(daoImpl.RunningContext.Kernel, Comb.Empty, insertables, values, command, null);
            try
            {
                return daoImpl.Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to insert data to {Entity.Name} with sql: {sqlStringOfExists}", ex);
                throw new QueryException($"Fail to insert data to {Entity.Name}.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
                daoImpl.Cache.RemoveByEdata(data);
            }
        }

        /// <summary>
        /// 插入所有查询结果
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="targetFieldNames"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public int Insert(DaoImpl daoImpl, string[] targetFieldNames, CriteriaImpl criteria)
        {
            if (!Entity.Writable)
            {
                throw new NotSupportedException(String.Format("实体“{0}”不支持数据插入操作", Entity.Name));
            }

            SqlString sqlString = BuildSqlStringOfInsertSelect(targetFieldNames, criteria.GetSqlStringOfList(true));
            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
            criteria.AddParameters(command);
            try
            {
                return daoImpl.Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to insert data to {Entity.Name} with sql: {sqlString}", ex);
                throw new QueryException($"Fail to insert data to {Entity.Name}.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
                daoImpl.Cache.RemoveByEntity(Entity.Sn);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="dt"></param>
        public void BatchInsert(DaoImpl daoImpl, EdataTable dt)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.AssertIsNotNull(dt);
            Debug.Assert(dt.EntityName == Entity.Name);
            Debug.Assert(Entity.Writable);
#endif

            if (dt.Count == 0)
            {
                return;
            }

            // 支持批量插入时，直接调用批量插入方法
            if (daoImpl.Factory.Driver.IsSupportBulkCopy)
            {
                Logger.Start(dt.EntityName, "SqlExecute", "SqlExecute BulkCopy");
                try
                {
                    daoImpl.Factory.Driver.BulkCopy(daoImpl, dt);
                    daoImpl.Cache.RemoveByEntity(Entity.Sn);
                }
                finally
                {
                    Logger.Stop();
                }
                return;
            }

            // 如果参数过多，会报下面的错误：
            // 传入的表格格式数据流(TDS)远程过程调用(RPC)协议流不正确。此 RPC 请求中提供了过多的参数。最多应为 2100。
            // 所以这里先将数据分组，每次执行一个分组，避免出现参数过多的情况。
            IEnumerable<EdataTable> groups = Split(dt);

            foreach (EdataTable group in groups)
            {
                SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
                for (int i = 0; i < group.Count; i++)
                {
                    if (i > 0)
                    {
                        sqlStringBuilder.Add(SqlString.Semicolon).Add(Environment.NewLine);
                    }
                    sqlStringBuilder.Add(sqlStringOfInsert);
                }

                IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlStringBuilder.ToSqlString());
                string commandText = command.CommandText;
                try
                {
                    FillCommand(group, insertables, command);
                    daoImpl.Batcher.ExecuteNonQuery(command);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Fail to batch insert data to {Entity.Name} with sql: {commandText}", ex);
                    throw new QueryException($"Fail to batch insert data to {Entity.Name}.", ex);
                }
                finally
                {
                    daoImpl.Batcher.CloseCommand(command);
                    daoImpl.Cache.RemoveByEntity(Entity.Sn);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private IEnumerable<EdataTable> Split(EdataTable dt)
        {
            // 如果参数过多，会报下面的错误：
            // 传入的表格格式数据流(TDS)远程过程调用(RPC)协议流不正确。此 RPC 请求中提供了过多的参数。最多应为 2100。
            // 所以这里先将数据分组，每次执行一个分组，避免出现参数过多的情况。
            // 由于命令会增加一些参数，所以将参数上限定为2000
            List<EdataTable> groups = new List<EdataTable>();
            int groupMemberCount = 2000/Entity.Fields.Count;
            EdataTable group = new EdataTable(dt.Entity);
            foreach (Edata d in dt)
            {
                group.Add(d);
                if (group.Count >= groupMemberCount)
                {
                    groups.Add(group);
                    group = new EdataTable(dt.Entity);
                }
            }
            if (group.Count > 0)
            {
                groups.Add(group);
            }
            return groups;
        }

        #endregion

        #region 删除

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="id">数据标识</param>
        /// <param name="values">标识字段</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public int Delete(DaoImpl daoImpl, Comb id, object[] values, Edata data)
        {
            return Delete(daoImpl, id, values, data, null);
        }

        /// <summary>
        /// 删除数据，并对指定字段追加旧值比较条件
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="id">数据标识</param>
        /// <param name="values">数据字段值（用于旧值比较）</param>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要追加旧值比较条件的字段名集合</param>
        /// <returns></returns>
        public int Delete(DaoImpl daoImpl, Comb id, object[] values, Edata data, ICollection<string> checkVersionFieldNames)
        {
            bool[] checkVersions = CreateCheckVersions(checkVersionFieldNames);
            SqlString deleteSqlString = checkVersions == null ? sqlStringOfDelete : BuildSqlStringOfDelete(checkVersions);
            try
            {
                IDbCommand command = daoImpl.Batcher.PrepareCommand(deleteSqlString);

                try
                {
                    if (checkVersions == null)
                    {
                        FillCommand(daoImpl.RunningContext.Kernel, id, insertables, HasIdentifier ? null : values, command, null);
                    }
                    else if (HasIdentifier)
                    {
                        DataTypeSqlAdapterManager dataTypeSqlAdapterManager = driver.DataTypes;
                        int index = 0;
                        dataTypeSqlAdapterManager.NullSafeSetParameter(idField.DataType, command, index, id);
                        index++;
                        object[] deleteValues = values ?? data.InternalGetValues();
                        for (int i = 0; i < fields.Length; i++)
                        {
                            if (IsCheckVersionField(i, checkVersions))
                            {
                                dataTypeSqlAdapterManager.NullSafeSetParameter(fields[i].DataType, command, index, deleteValues[i]);
                                index++;
                            }
                        }
                    }
                    else
                    {
                        FillCommand(daoImpl.RunningContext.Kernel, id, insertables, values, command, null);
                    }
                    return daoImpl.Batcher.ExecuteNonQuery(command);
                }
                finally
                {
                    daoImpl.Batcher.CloseCommand(command);
                    daoImpl.Cache.RemoveByEdata(data);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to delete data ({data.DataKey}) with sql: {deleteSqlString}", ex);
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_EntityPersister_DeleteFailed, data.DataKey), ex);
            }
        }

        /// <summary>
        /// 删除所有符合条件的数据
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="entityAlias">待删除表别名</param>
        /// <param name="criteria">查询接口</param>
        public int Delete(DaoImpl daoImpl, string entityAlias, CriteriaImpl criteria)
        {
            SqlString sqlString = BuildSqlStringOfDeleteFrom(criteria, entityAlias);

            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
            criteria.AddParameters(command);
            try
            {
                return daoImpl.Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute batch delete sql: {sqlString}", ex);
                throw new QueryException("Fail to execute batch delete sql.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
                daoImpl.Cache.RemoveByEntity(Entity.Sn);
            }
        }

        #endregion

        #region 更新

        #region 更新指定的数据

        /// <summary>
        /// 更新指定的数据
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="id">标识列</param>
        /// <param name="values">更新后字段值列表</param>
        /// <param name="dirties">需要更新的字段</param>
        /// <param name="data"></param>
        public int Update(DaoImpl daoImpl, Comb id, object[] values, bool[] dirties, Edata data)
        {
            return Update(daoImpl, id, values, dirties, data, null);
        }

        /// <summary>
        /// 更新指定的数据，并对指定字段强制采用版本检查
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="id">标识列</param>
        /// <param name="values">更新后字段值列表</param>
        /// <param name="dirties">需要更新的字段</param>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        /// <returns></returns>
        public int Update(DaoImpl daoImpl, Comb id, object[] values, bool[] dirties, Edata data, ICollection<string> checkVersionFieldNames)
        {
            bool[] checkVersions = CreateCheckVersions(checkVersionFieldNames);
            bool[] currentDirties;
            SqlString sqlString;

            if (dirties != null)
            {
                currentDirties = dirties;
                sqlString = BuildSqlStringOfUpdate(currentDirties, checkVersions);
            }
            else
            {
                currentDirties = updatables;
                // 强制版本检查时不能复用按字段自身配置构建的语句。
                sqlString = checkVersions == null ? sqlStringOfUpdate : BuildSqlStringOfUpdate(currentDirties, checkVersions);
            }

            return Update(daoImpl, id, values, currentDirties, sqlString, data, checkVersions);
        }

        /// <summary>
        /// 根据字段名集合生成版本检查标志数组
        /// </summary>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        /// <returns>与字段索引对齐的标志数组；无有效字段时返回空引用</returns>
        private bool[] CreateCheckVersions(ICollection<string> checkVersionFieldNames)
        {
            if (checkVersionFieldNames == null || checkVersionFieldNames.Count == 0)
            {
                return null;
            }

            bool[] checkVersions = new bool[fields.Length];
            bool hasCheckVersion = false;
            foreach (string fieldName in checkVersionFieldNames)
            {
                EntityField field;
                if (String.IsNullOrEmpty(fieldName) || !entity.Fields.TryGet(fieldName, out field))
                {
                    continue;
                }

                checkVersions[field.Index] = true;
                hasCheckVersion = true;
            }

            return hasCheckVersion ? checkVersions : null;
        }

        #endregion

        #region 更新指定的数据

        /// <summary>
        /// 更新指定的数据
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="id">标识列</param>
        /// <param name="values">更新后字段值列表</param>
        /// <param name="dirties">将要进行更新操作的字段列表</param>
        /// <param name="sqlString">更新语句，<see cref="SqlString"/>。</param>
        /// <param name="data"></param>
        /// <param name="checkVersions">本次需要强制版本检查的字段标志数组</param>
        private int Update(DaoImpl daoImpl, Comb id, object[] values, bool[] dirties, SqlString sqlString, Edata data, bool[] checkVersions)
        {
            try
            {
                IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
                object[] originalValues = null;
                if (Entity.IsUpdatingWithCheckVersion || checkVersions != null || HasConfiguredCheckVersionFields())
                {
                    originalValues = data.GetOriginal().GetValues();
                }
                try
                {
                    FillCommand(daoImpl.RunningContext.Kernel, id, dirties, values, command, originalValues, checkVersions);
                    return daoImpl.Batcher.ExecuteNonQuery(command);
                }
                finally
                {
                    daoImpl.Batcher.CloseCommand(command);
                    daoImpl.Cache.RemoveByEdata(data);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to update data ({Entity.Name}.{id}) with sql: {sqlString}", ex);
                throw new QueryException($"Fail to update data ({Entity.Name}.{id}).", ex);
            }
        }

        #endregion

        #region 更新指定的数据（带条件）

        /// <summary>
        /// 更新指定的数据（带条件）
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="id">标识列</param>
        /// <param name="fieldNameValues">待更新字段名和值列表</param>
        /// <param name="condition"></param>
        public int Update(DaoImpl daoImpl, Comb id, NameObjectCollection fieldNameValues, Expression condition)
        {
            SqlString sqlString = null;
            try
            {
                sqlString = CreateSqlStringOfUpdateBuilder(daoImpl, !id.IsEmpty, fieldNameValues, condition).ToSqlString();
                IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);

                try
                {
                    FillCommand(daoImpl, id, command, fieldNameValues, condition);
                    return daoImpl.Batcher.ExecuteNonQuery(command);
                }
                finally
                {
                    daoImpl.Batcher.CloseCommand(command);
                    if (id.IsEmpty)
                    {
                        daoImpl.Cache.RemoveByEntity(entity.Sn);
                    }
                    else
                    {
                        daoImpl.Cache.RemoveByDataKey(new DataKey(entity.Sn, id));
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to update data ({Entity.Name}.{id}) with sql: {sqlString}", ex);
                throw new QueryException($"Fail to update data ({Entity.Name}.{id}).", ex);
            }
        }

        #endregion

        #region 异步更新指定的数据（带条件）

        /// <summary>
        /// 异步更新指定的数据（带条件）
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="id">标识列</param>
        /// <param name="fieldNameValues">待更新字段名和值列表</param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(DaoImpl daoImpl, Comb id, NameObjectCollection fieldNameValues, Expression condition)
        {
            SqlString sqlString = null;
            try
            {
                sqlString = CreateSqlStringOfUpdateBuilder(daoImpl, !id.IsEmpty, fieldNameValues, condition).ToSqlString();
                IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);

                try
                {
                    FillCommand(daoImpl, id, command, fieldNameValues, condition);
                    return await daoImpl.Batcher.ExecuteNonQueryAsync(command);
                }
                finally
                {
                    daoImpl.Batcher.CloseCommand(command);
                    if (id.IsEmpty)
                    {
                        daoImpl.Cache.RemoveByEntity(entity.Sn);
                    }
                    else
                    {
                        daoImpl.Cache.RemoveByDataKey(new DataKey(entity.Sn, id));
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to update data ({Entity.Name}.{id}) with sql: {sqlString}", ex);
                throw new QueryException($"Fail to update data ({Entity.Name}.{id}).", ex);
            }
        }

        #endregion

        #region 使用查询接口批量更新所有指定字段

        /// <summary>
        /// 使用查询接口批量更新所有指定字段
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="entityAlias"></param>
        /// <param name="targetFieldNames"></param>
        /// <param name="criteriaImpl"></param>
        public int Update(DaoImpl daoImpl, string entityAlias, string[] targetFieldNames, CriteriaImpl criteriaImpl)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.Assert(Entity.Writable);
#endif

            SqlString sqlString = BuildSqlStringOfUpdateFrom(criteriaImpl, entityAlias, targetFieldNames);
            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
            criteriaImpl.AddParameters(command);
            try
            {
                return daoImpl.Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute batch update sql: {sqlString}", ex);
                throw new QueryException($"Fail to execute batch update sql.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
                daoImpl.Cache.RemoveByEntity(Entity.Sn);
            }
        }

        #endregion

        #region 使用查询接口批量更新所有指定字段，并返回更新数据的指定字段值

        /// <summary>
        /// 使用查询接口批量更新所有指定字段，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="entityAlias"></param>
        /// <param name="targetFieldNames"></param>
        /// <param name="criteriaImpl"></param>
        /// <param name="returnFieldNames"></param>
        public SimpleTable Update(DaoImpl daoImpl, string entityAlias, string[] targetFieldNames, CriteriaImpl criteriaImpl, string[] returnFieldNames)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.Assert(Entity.Writable);
#endif

            SqlString sqlString = BuildSqlStringOfUpdateFrom(criteriaImpl, entityAlias, targetFieldNames, returnFieldNames);

            Entity entity = daoImpl.EntityConfigurator.Get(criteriaImpl.GetEntityNameByAlias(entityAlias));
            ResultDistribution distribution = new ResultDistribution();
            foreach(string fieldName in returnFieldNames)
            {
                EntityField field = entity.Fields[fieldName];
                distribution.Add(field.ToExpression(), daoImpl.Factory, criteriaImpl, field.Name, field.DataType, SqlOptions.Empty);
            }

            SimpleTable table = new SimpleTable(distribution.CreateTypedTableDefine());
            int maxRows = 9999;

            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
            criteriaImpl.AddParameters(command);
            IDataReader reader = daoImpl.Batcher.ExecuteReader(command);
            try
            {
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    distribution.Fill(daoImpl, table, reader);
                }
                return table;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute batch update sql: {sqlString}", ex);
                throw new QueryException($"Fail to execute batch update sql.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseQueryCommand(command, reader);
            }
        }

        #endregion

        #region 异步使用查询接口批量更新所有指定字段，并返回更新数据的指定字段值

        /// <summary>
        /// 使用查询接口批量更新所有指定字段，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="entityAlias"></param>
        /// <param name="targetFieldNames"></param>
        /// <param name="criteriaImpl"></param>
        /// <param name="returnFieldNames"></param>
        public async Task<SimpleTable> UpdateAsync(DaoImpl daoImpl, string entityAlias, string[] targetFieldNames, CriteriaImpl criteriaImpl, string[] returnFieldNames)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.Assert(Entity.Writable);
#endif

            SqlString sqlString = BuildSqlStringOfUpdateFrom(criteriaImpl, entityAlias, targetFieldNames, returnFieldNames);

            Entity entity = daoImpl.EntityConfigurator.Get(criteriaImpl.GetEntityNameByAlias(entityAlias));
            ResultDistribution distribution = new ResultDistribution();
            foreach (string fieldName in returnFieldNames)
            {
                EntityField field = entity.Fields[fieldName];
                distribution.Add(field.ToExpression(), daoImpl.Factory, criteriaImpl, field.Name, field.DataType, SqlOptions.Empty);
            }

            SimpleTable table = new SimpleTable(distribution.CreateTypedTableDefine());
            int maxRows = 9999;

            IDbCommand command = daoImpl.Batcher.PrepareCommand(sqlString);
            criteriaImpl.AddParameters(command);
            DbDataReader reader = await daoImpl.Batcher.ExecuteReaderAsync(command);
            try
            {
                int count;
                for (count = 0; count < maxRows && await reader.ReadAsync(); count++)
                {
                    distribution.Fill(daoImpl, table, reader);
                }
                return table;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute batch update sql: {sqlString}", ex);
                throw new QueryException($"Fail to execute batch update sql.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseQueryCommand(command, reader);
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 对命令对象进行赋值
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="includeFields">需要进行处理的列表</param>
        /// <param name="command">数据访问命令对象</param>
        /// <returns></returns>
        private int FillCommand(IEnumerable<Edata> dt, bool[] includeFields, IDbCommand command)
        {
            DataTypeSqlAdapterManager dataTypeSqlAdapterManager = driver.DataTypes;
            int index = 0;

            foreach (Edata d in dt)
            {
                for (int i = 0; i < Entity.Fields.Count; i++)
                {
                    if (includeFields[i])
                    {
                        dataTypeSqlAdapterManager.NullSafeSetParameter(fields[i].DataType, command, index, d[Entity.Fields[i].Name]);
                        index++;
                    }
                }
            }

            return index;
        }

        #endregion
    }
}