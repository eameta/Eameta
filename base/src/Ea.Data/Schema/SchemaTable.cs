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
using System.Diagnostics;
using Ea.Data.Driver;
using Ea.Data.SqlCommand;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    [DebuggerDisplay("Name={Name}, Columns={Columns.Count}")]
    public sealed class SchemaTable
    {
        private readonly string name;
        private string schema;
        private SchemaColumnCollection columns = new SchemaColumnCollection();
        private string keyColumnName;
        private Dictionary<string, List<string>> uniques = new Dictionary<string, List<string>>();

        // 是否是临时表（注意这里是会话级临时表，没有SQL SERVER中的局部临时表）
        // 可以理解为全局临时表
        private bool isTemporary;

        /// <summary>
        /// 
        /// </summary>
        public SchemaTable()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public SchemaTable(string name)
            : this()
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            this.name = name[0] == '`' ? name.Substring(1, name.Length - 2) : name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="entity"></param>
        public SchemaTable(AbstractDriver driver, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(entity), entity);
            this.name =  entity.Name;
            foreach (EntityField field in entity.Fields)
            {
                Columns.Add(new SchemaColumn(driver, field));
                // 唯一约束
                if (field.Unique)
                {
                    string constraintName = field.GetUniqueName();
                    AddUniqueColumn(constraintName, field.Name);
                    if (field.UniquePartners != null)
                    {
                        foreach (string partner in field.UniquePartners)
                        {
                            AddUniqueColumn(constraintName, partner);
                        }
                    }
                }
            }
            if (entity.HasIdField)
            {
                KeyColumnName = Columns[entity.IdField.Index].Name;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString BuildNameSqlString(AbstractDriver driver, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            AppendNameSqlString(driver, builder, defaultSchema);
            return builder.ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="builder"></param>
        /// <param name="defaultSchema"></param>
        internal void AppendNameSqlString(AbstractDriver driver, SqlStringBuilder builder, string defaultSchema)
        {
#if DEBUG
            Debug.AssertIsNotNull(builder);
#endif
            if (!string.IsNullOrEmpty(defaultSchema))
            {
                builder.Add(defaultSchema).Add(SqlString.DOT);
            }
            builder.Add(new DbObjectName(driver, Name));
        }

        /// <summary>
        /// 获取或设置表名称 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 表中所包含的数据列
        /// </summary>
        public SchemaColumnCollection Columns
        {
            get { return columns; }
        }

        /// <summary>
        /// 表所在的架构名称
        /// </summary>
        public string Schema
        {
            get { return schema; }
            set { schema = value; }
        }

        /// <summary>
        /// 标识列名
        /// </summary>
        public string KeyColumnName
        {
            get { return keyColumnName; }
            set { keyColumnName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="constraintName"></param>
        /// <param name="columnName"></param>
        internal void AddUniqueColumn(string constraintName, string columnName)
        {
            CUtil.EnsureList<string, string>(uniques, constraintName).Add(columnName);
        }

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, List<string>> Uniques
        {
            get { return uniques; }
        }

        /// <summary>
        /// 是否是临时表
        /// </summary>
        public bool IsTemporary
        {
            get { return isTemporary; }
            set { isTemporary = value; }
        }

        /// <summary>
        /// 生成创建表的Sql语句
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="defaultSchema"></param>
        /// <param name="includeDefaultConstraint">是否包含默认值约束</param>
        /// <returns></returns>
        public SqlString BuildCreateSqlString(AbstractDriver driver, string defaultSchema, bool includeDefaultConstraint)
        {
            return driver.BuildCreateTableSqlString(this, defaultSchema, includeDefaultConstraint);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString BuildDropSqlString(AbstractDriver driver, string defaultSchema)
        {
            return driver.BuildDropTableSqlString(Name, defaultSchema);
        }

        /// <summary>
        /// 添加数据列
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString[] BuildAddColumnSqlStrings(AbstractDriver driver, SchemaColumn column, string defaultSchema)
        {
            return driver.BuildAddColumnSqlStrings(Name, column, defaultSchema);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString BuildDropColumnSqlString(AbstractDriver driver, SchemaColumn column, string defaultSchema)
        {
            return driver.BuildDropColumnSqlString(Name, column, defaultSchema);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="uniqueName"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString BuildDropUniqueSqlString(AbstractDriver driver, string uniqueName, string defaultSchema)
        {
            return driver.BuildDropUniqueSqlString(Name, uniqueName, defaultSchema);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="uniqueName"></param>
        /// <param name="columnNames"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public SqlString BuildAddUniqueSqlString(AbstractDriver driver, string uniqueName, IList<string> columnNames, string defaultSchema)
        {
            return driver.BuildAddUniqueSqlString(Name, uniqueName, columnNames, defaultSchema);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="column"></param>
        /// <param name="newName"></param>
        /// <returns></returns>
        public string BuildRenameColumnSql(AbstractDriver driver, SchemaColumn column, string newName)
        {
            return driver.BuildRenameColumnSqlString(name, column.Name, newName, column.DriverDbType.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            int code = name.GetHashCode();

            foreach (SchemaColumn column in Columns)
            {
                code = code ^ column.GetHashCode();
            }

            return code;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (!(obj is SchemaTable schemaTable))
            {
                return false;
            }

            if (name != schemaTable.name || columns.Count != schemaTable.columns.Count)
            {
                return false;
            }

            for (int i = 0; i < columns.Count; i++)
            {
                if (!columns[i].Equals(schemaTable.columns[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(SchemaTable left, SchemaTable right)
        {
            return Equals(left, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(SchemaTable left, SchemaTable right)
        {
            return !(left == right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SchemaTable Clone()
        {
            SchemaTable clone = new SchemaTable(name);
            clone.schema = schema;
            clone.keyColumnName = keyColumnName;
            // 临时标记必须一并复制：否则 Clone 出来的表会静默退化成普通表，
            // 导致 RegisterTemporary 抛 TableIsNotTemporary，或建出一张永不释放的持久表。
            clone.isTemporary = isTemporary;
            clone.columns = new SchemaColumnCollection();
            foreach (SchemaColumn column in columns)
            {
                clone.columns.Add(column.Clone());
            }
            return clone;
        }
    }
}