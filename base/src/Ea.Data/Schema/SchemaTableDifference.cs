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
using System.Xml;
using Ea.Data.Driver;
using Ea.Data.Engine;
using Ea.Data.SqlCommand;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchemaTableDifference
    {
        private readonly EntityPersister target;
        private readonly SchemaTable actualTable;

        private readonly List<SchemaFieldAddition> fieldAdditions = new List<SchemaFieldAddition>();
        private readonly List<SchemaFieldAlteration> fieldAlterations = new List<SchemaFieldAlteration>();
        private readonly List<SchemaDefaultAlteration> defaultAlterations = new List<SchemaDefaultAlteration>();
        private readonly List<SchemaColumnDeletion> columnDeletions = new List<SchemaColumnDeletion>();
        private readonly List<SchemaUniqueAddition> uniqueAdditions = new List<SchemaUniqueAddition>();
        private readonly List<SchemaUniqueDeletion> uniqueDeletions = new List<SchemaUniqueDeletion>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="actualTable"></param>
        /// <param name="target"></param>
        internal SchemaTableDifference(AbstractDriver driver, SchemaTable actualTable, EntityPersister target)
        {
#if DEBUG
            Debug.AssertIsNotNull(target);
#endif

            this.target = target;
            this.actualTable = actualTable;

            if (actualTable == null)
            {
                return;
            }

            // 缺失的字段 或 有变化的字段
            foreach (EntityField targetField in target.Fields)
            {
                SchemaColumn actualColumn;
                if (actualTable.Columns.TryGetValue(target.ColumnNames[targetField.Index], out actualColumn))
                {
                    // 判断列的数据类型是否一致，或者差异是否会造成数据损失
                    DriverDbType targetDriverDbType = driver.DbTypeRegistry.GetDriverDbType(driver, targetField.DataType);
                    if (targetDriverDbType != actualColumn.DriverDbType)
                    {
                        // 不一致时，判断是否支持类型转换，且是否是无损转换的类型
                        if (driver.IsSupportAlterColumnType)
                        {
                            // 无损转换
                            if (driver.IsLossless(actualColumn.DriverDbType, targetDriverDbType))
                            {
                                string brief = String.Format("Alter field \"{0}\"[{1}] from {2} to {3}.", targetField.GetFullName(), targetField.DataType, actualColumn.DriverDbType, targetDriverDbType);
                                fieldAlterations.Add(new SchemaFieldAlteration(targetField, brief, actualColumn));
                            }
                            else
                            {
                                // 有损转换（比如：精度降低、长度减少等）,处理为缺失和冗余
                                fieldAdditions.Add(new SchemaFieldAddition(targetField, String.Format("AddValue column \"{0}\"[{1}], because cannot convert {2} to {3}.", targetField.GetFullName(), targetField.DataType, actualColumn.DriverDbType, targetDriverDbType)));
                                columnDeletions.Add(new SchemaColumnDeletion(actualColumn, String.Format("Delete column \"{0}.{1}\"[{2}], because cannot convert {3} to {4}.", actualTable.Name, actualColumn.Name, actualColumn.DataType, actualColumn.DriverDbType, targetDriverDbType)));
                            }
                        }
                        else
                        {
                            // 数据库不支持类型转换，处理为缺失和冗余
                            fieldAdditions.Add(new SchemaFieldAddition(targetField, String.Format("AddValue column \"{0}\"[{1}], because cannot convert {2} to {3}.", targetField.GetFullName(), targetField.DataType, actualColumn.DriverDbType, targetDriverDbType)));
                            columnDeletions.Add(new SchemaColumnDeletion(actualColumn, String.Format("Delete column \"{0}.{1}\"[{2}], because cannot convert {3} to {4}.", actualTable.Name, actualColumn.Name, actualColumn.DataType, actualColumn.DriverDbType, targetDriverDbType)));
                        }
                    }

                    // 默认值差异（仅非空列才有默认值约束；驱动不支持或读不到实际默认值时跳过）
                    if (driver.IsSupportAlterDefault && !actualColumn.CheckNullable(driver))
                    {
                        SchemaColumn targetColumn = new SchemaColumn(driver, targetField);
                        try
                        {
                            string expectedDefaultValue = driver.DataTypes.ObjectToSql(targetColumn.DataType, targetColumn.DefaultValue);

                            if (!SchemaColumn.IsSameDefaultValue(actualColumn.DatabaseDefaultValue, expectedDefaultValue))
                            {
                                defaultAlterations.Add(new SchemaDefaultAlteration(targetField, expectedDefaultValue,
                                    String.Format("Alter default value of field \"{0}\"[{1}]: {2} -> {3}.", targetField.GetFullName(), targetField.DataType, actualColumn.DatabaseDefaultValue, expectedDefaultValue)));
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new EntityException($"处理实体字段{targetField.GetFullName()}的默认值时发生异常。", ex);
                        }
                    }
                }
                else
                {
                    // 增加缺失的字段
                    fieldAdditions.Add(new SchemaFieldAddition(targetField, String.Format("AddValue column \"{0}\"[{1}].", targetField.GetFullName(), targetField.DataType)));
                }
            }

            // 删除冗余字段
            foreach(SchemaColumn column in actualTable.Columns.Values)
            {
                // 冗余的字段
                if (!target.Entity.Fields.Contains(column.Name))
                {
                    columnDeletions.Add(new SchemaColumnDeletion(column, String.Format("Delete column \"{0}.{1}\" [{2}], because redundant.", actualTable.Name, column.Name, column.DriverDbType)));
                }
            }

            // 删除字段涉及的唯一约束
            HashSet<string> deletingIndexNames = new();
            foreach(SchemaColumnDeletion scd in columnDeletions)
            {
                foreach(var indexNameAndColumns in actualTable.Uniques)
                {
                    if (indexNameAndColumns.Value.Contains(scd.Column.Name))
                    {
                        deletingIndexNames.Add(indexNameAndColumns.Key);
                    }
                }
            }
            if (deletingIndexNames.Count > 0)
            {
                foreach(string deletingIndexName in deletingIndexNames)
                {
                    uniqueDeletions.Add(new SchemaUniqueDeletion(deletingIndexName, $"Delete unique constraint {deletingIndexName}."));
                }
            }

            // 对比约束
            // 补上缺失的唯一约束
            foreach(KeyValuePair<string, (IList<string>, string)> unique in target.UniqueFields)
            {
                if (actualTable.Uniques.ContainsKey(unique.Key))
                {
                    // 约束已存在
                    EntityField entityField = target.Entity.Fields[unique.Value.Item2];
                    entityField.UniqueIsCreated = true;
                    entityField.UniqueCheckedAt = DateTime.Now;
                }
                else
                {
                    uniqueAdditions.Add(new SchemaUniqueAddition(unique.Key, unique.Value.Item1, target.Entity.Name, $"AddValue unique constraint {unique.Key}: {CUtil.Join(unique.Value.Item1, Formatter.COMMA_SPACE)}."));
                }
            }

            // 去掉冗余的唯一约束
            foreach(KeyValuePair<string, List<string>> unique in actualTable.Uniques)
            {
                if (!target.UniqueFields.ContainsKey(unique.Key))
                {
                    uniqueDeletions.Add(new SchemaUniqueDeletion(unique.Key, $"Delete unique constraint {unique.Key}: {CUtil.Join(unique.Value, Formatter.COMMA_SPACE)}."));
                }
            }

            if (IsSchemaInequality())
            {
                target.Entity.IsSchemaInequality = true;
                target.Entity.DeletingColumnNames = GetDeletingColumnNames();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return target.Entity.Name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TableName
        {
            get { return actualTable != null ? actualTable.Name : target.TableName; }
        }

        #region 架构同步相关方法

        /// <summary>
        /// 是否存在架构不一致
        /// </summary>
        /// <returns></returns>
        public bool IsSchemaInequality()
        {
            return actualTable == null 
                || fieldAdditions.Count > 0 
                || columnDeletions.Count > 0 
                || fieldAlterations.Count > 0
                || defaultAlterations.Count > 0 
                // 忽略唯一索引的新增，因为这个不会实时运行
                //|| uniqueAdditions.Count > 0 
                || uniqueDeletions.Count > 0;
        }

        /// <summary>
        /// 是否为有损转换
        /// </summary>
        /// <returns></returns>
        public bool IsLoss()
        {
            return columnDeletions.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string[] GetAddingColumnNames()
        {
            return CUtil.Convert<SchemaFieldAddition, string>(fieldAdditions, fieldAddition => { return fieldAddition.Field.Name; }).ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string[] GetAlteringColumnNames()
        {
            return CUtil.Convert<SchemaFieldAlteration, string>(fieldAlterations, fieldAlteration => { return fieldAlteration.Field.Name; }).ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string[] GetDeletingColumnNames()
        {
            return CUtil.Convert<SchemaColumnDeletion, string>(columnDeletions, columnDeletion => { return columnDeletion.Column.Name; }).ToArray();
        }

        /// <summary>
        /// 完成无损架构升级时调用
        /// </summary>
        /// <param name="includeLoss"></param>
        public void UpdatedSchema(bool includeLoss)
        {
            Entity entity = target.Entity;
            entity.AddingFieldNames = null;
            entity.AlteringFieldNames = null;
            if (includeLoss)
            {
                entity.DeletingColumnNames = null;
                entity.IsSchemaInequality = false;
            }
            else
            {
                entity.IsSchemaInequality = (entity.DeletingColumnNames != null && entity.DeletingColumnNames.Length > 0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetLossComment()
        {
            if (!IsLoss())
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            foreach(SchemaColumnDeletion columnDeletion in columnDeletions)
            {
                builder.AppendLine(columnDeletion.Brief);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetLosslessComment()
        {
            StringBuilder builder = new StringBuilder();
            foreach (SchemaFieldAddition fieldAddition in fieldAdditions)
            {
                builder.AppendLine(fieldAddition.Brief);
            }
            foreach (SchemaFieldAlteration fieldAlteration in fieldAlterations)
            {
                builder.AppendLine(fieldAlteration.Brief);
            }
            foreach (SchemaDefaultAlteration defaultAlteration in defaultAlterations)
            {
                builder.AppendLine(defaultAlteration.Brief);
            }
            return builder.ToString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool HasUniqueAddition()
        {
            return uniqueAdditions.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal IList<SchemaUniqueAddition> GetUniqueAdditions()
        {
            return uniqueAdditions.AsReadOnly();
        }

        /// <summary>
        /// 生成同步架构的SQL语句
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="sqlStrings"></param>
        /// <param name="comments"></param>
        internal void BuildSynchronizeSchemaSqls(IDao dao, List<SqlString> sqlStrings, StringBuilder comments)
        {
            if (actualTable == null)
            {
                // 创建数据库表
                comments.AppendLine(String.Format("Create table \"{0}\".", target.TableName));
                CreateTable(dao.EntityConfigurator.DaoFactoryImpl.Driver, sqlStrings);
                return;
            }

            AbstractDriver driver = dao.EntityConfigurator.DaoFactoryImpl.Driver;
            if (columnDeletions.Count > 0 && !driver.IsSupportDropColumn)
            {
                // 已有冗余字段，但数据库不支持删除字段时，采用新创建表，并复制数据的方式
                RenameCreateCopyDrop(driver, actualTable, target.Table, sqlStrings);
                return;
            }

            // 删除唯一约束
            foreach (SchemaUniqueDeletion uniqueDeletion in uniqueDeletions)
            {
                comments.AppendLine(uniqueDeletion.Brief);
                sqlStrings.Add(target.Table.BuildDropUniqueSqlString(driver, uniqueDeletion.Name, null));
            }

            // 删除字段
            foreach (SchemaColumnDeletion columnDeletion in columnDeletions)
            {
                comments.AppendLine(columnDeletion.Brief);
                sqlStrings.Add(target.Table.BuildDropColumnSqlString(driver, columnDeletion.Column, null));
            }

            // 补上缺失的字段
            foreach (SchemaFieldAddition fieldAddition in fieldAdditions)
            {
                comments.AppendLine(fieldAddition.Brief);
                // 列类型以字段定义的当前类型为准：EntityPersister 的 SchemaTable 是构造时的快照，
                // 字段定义（EntityField.DataType）可能在其后被调整（如绝对时间类型迁移），此处按当前定义构造列
                SchemaColumn column = new SchemaColumn(driver, fieldAddition.Field);
                sqlStrings.AddRange(target.Table.BuildAddColumnSqlStrings(driver, column, null));
            }

            // 修改无损的变化字段
            foreach (SchemaFieldAlteration fieldAlteration in fieldAlterations)
            {
                comments.AppendLine(fieldAlteration.Brief);
                // 同上：必须用字段定义的目标类型生成 ALTER，用 SchemaTable 快照会退化为「改成原类型」而永远无法生效
                DriverDbType targetDriverDbType = driver.DbTypeRegistry.GetDriverDbType(driver, fieldAlteration.Field.DataType);
                sqlStrings.Add(driver.BuildAlterColumnTypeSqlString(actualTable.Name, fieldAlteration.Field.Name, targetDriverDbType, fieldAlteration.ActualColumn));
            }

            // 修正默认值差异
            foreach (SchemaDefaultAlteration defaultAlteration in defaultAlterations)
            {
                comments.AppendLine(defaultAlteration.Brief);

                SchemaColumn column = new SchemaColumn(driver, defaultAlteration.Field);

                SqlString dropDefault = driver.BuildDropDefaultSqlString(actualTable.Name, column, null);
                if (dropDefault != null)
                {
                    sqlStrings.Add(dropDefault);
                }

                SqlString addDefault = driver.BuildAddDefaultSqlString(actualTable.Name, column.Name, defaultAlteration.ExpectedValue, null);
                if (addDefault != null)
                {
                    sqlStrings.Add(addDefault);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="sqlStrings"></param>
        private void CreateTable(AbstractDriver driver, ICollection<SqlString> sqlStrings)
        {
            sqlStrings.Add(target.Table.BuildCreateSqlString(driver, null, true));
        }

        #region 重命名旧表、创建新表、复制旧表数据到新表并删除旧表（性能差，仅用于不支持更新或删除表字段的数据库）

        /// <summary>
        /// 重命名旧表、创建新表、复制旧表数据到新表并删除旧表
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="oldTable"></param>
        /// <param name="newTable"></param>
        /// <param name="sqlStrings"></param>
        private void RenameCreateCopyDrop(AbstractDriver driver, SchemaTable oldTable, SchemaTable newTable, ICollection<SqlString> sqlStrings)
        {
            /*
             * 1. 将原有表更名为TableName_old_renamed
             * 2. 根据表结构生成新表TableName
             * 3. 从TableName_old_renamed 中批量复制数据到新表TableName
             * 4. 删除名为TableName_old_renamed的表
             */

            if (newTable.Columns.Count == 0)
            {
                return;
            }

            string renamedOldTableName = oldTable.Name + "_old_renamed";
            sqlStrings.Add(driver.BuildRenameTableSqlString(newTable.Name, renamedOldTableName));
            sqlStrings.Add(newTable.BuildCreateSqlString(driver, null, true));

            SqlString columns = GetColumnNamesFromOldToNew(driver, newTable, oldTable);
            if (!columns.IsEmpty)
            {
                sqlStrings.Add(new SqlStringBuilder()
                                        .Add("INSERT INTO ").Add(new DbObjectName(driver, newTable.Name))
                                        .Add(" (").Add(columns).Add(") SELECT ").Add(columns)
                                        .Add(" FROM ").Add(new DbObjectName(driver, renamedOldTableName))
                                        .ToSqlString());
            }
            sqlStrings.Add(driver.BuildDropTableSqlString(renamedOldTableName, null));

            AddDropDefaultSqlStrings(driver, newTable, sqlStrings);
        }

        /// <summary>
        /// 获取从旧表到新表可以兼容的列名集合，可用于复制数据
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="oldTable"></param>
        /// <param name="newTable"></param>
        /// <returns></returns>
        private static SqlString GetColumnNamesFromOldToNew(AbstractDriver driver, SchemaTable oldTable, SchemaTable newTable)
        {
            Dictionary<string, SchemaColumn> newColumns = new Dictionary<string, SchemaColumn>();
            foreach (SchemaColumn column in newTable.Columns.Values)
            {
                newColumns.Add(column.Name, column);
            }

            SqlStringBuilder builder = new SqlStringBuilder();

            bool first = true;
            foreach (SchemaColumn oldColumn in oldTable.Columns.Values)
            {
                SchemaColumn definedColumn;
                if (!newColumns.TryGetValue(oldColumn.Name, out definedColumn))
                {
                    continue;
                }

                if (!oldColumn.IsLosslessTo(driver, definedColumn))
                {
                    continue;
                }

                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }
                builder.Add(new DbObjectName(driver, oldColumn.Name));
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="table"></param>
        /// <param name="sqlStrings"></param>
        private void AddDropDefaultSqlStrings(AbstractDriver driver, SchemaTable table, ICollection<SqlString> sqlStrings)
        {
            foreach (SchemaColumn column in table.Columns.Values)
            {
                if (column.IsNullable)
                {
                    continue;
                }

                SqlString sqlString = driver.BuildDropDefaultSqlString(table.Name, column, table.Schema);
                if (sqlString != null)
                {
                    sqlStrings.Add(sqlString);
                }
            }
        }

        #endregion
    }
}