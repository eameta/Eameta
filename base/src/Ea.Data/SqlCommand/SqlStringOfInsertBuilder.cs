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
using System.Collections;
using System.Diagnostics;
using Ea.Data.Primitive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class SqlStringOfInsertBuilder
    {
        private const string KEYWORD_VALUES = "VALUES";
        private const string KEYWORD_INSERT_INTO = "INSERT INTO ";

        private string tableName;
        private readonly ArrayList columnNameList = new ArrayList();
        private readonly ArrayList columnValueList = new ArrayList();

        /// <summary>
        /// 创建 <see cref="SqlStringOfInsertBuilder"/> 对象的新实例。
        /// </summary>
        /// <param name="tableName"></param>
        public SqlStringOfInsertBuilder(string tableName)
        {
            Debug.Assert(tableName != null);
            this.tableName = tableName;
        }

        /// <summary>
        /// 设置操作的表名称
        /// </summary>
        /// <param name="value"></param>
        public void SetTable(string value)
        {
            tableName = value;
        }

        /// <summary>
        /// 加入一个数据列
        /// </summary>
        /// <param name="columnName">列名称</param>
        /// <param name="dataType">列的数据类型</param>
        /// <returns></returns>
        public SqlStringOfInsertBuilder AddColumn(string columnName, DataType dataType)
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, dataType);

            columnNameList.Add(new DbObjectName(columnName));
            columnValueList.Add(sqlParameter);

            return this;
        }

        /// <summary>
        /// INSERT INTO ... SELECT 语句
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString(SqlString selectSqlString)
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            if (columnNameList.Count == 0)
            {
                builder.Add(selectSqlString);
            }
            else
            {
                AddBeforeValues(builder);
                builder.Add(selectSqlString);
            }
            return builder.ToSqlString();
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            AddBeforeValues(builder);

            if (columnNameList.Count == 0)
            {
                builder.Add(KEYWORD_VALUES).Add(SqlString.OpenParen).Add(SqlString.ClosedParen);
            }
            else
            {
                builder.Add(KEYWORD_VALUES).Add(SqlString.OpenParen);

                bool first = true;
                foreach (object columnValue in columnValueList)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }

                    builder.AddObject(columnValue);
                }
                builder.Add(SqlString.ClosedParen);
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 加入 VALUES 之前的部分语句
        /// </summary>
        /// <param name="builder"></param>
        private void AddBeforeValues(SqlStringBuilder builder)
        {
            builder.Add(KEYWORD_INSERT_INTO).Add(new DbObjectName(tableName));

            if (columnNameList.Count == 0)
            {
                builder.Add(SqlString.WHITESPACE);
            }
            else
            {
                builder.Add(SqlString.OpenParen);

                bool first = true;
                foreach (object columnName in columnNameList)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }

                    builder.AddObject(columnName);
                }

                builder.Add(SqlString.ClosedParen);
            }
        }
    }
}