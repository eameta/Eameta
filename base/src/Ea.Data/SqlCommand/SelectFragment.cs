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
using System.Collections.Generic;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 描述一个 <c>SELECT</c> 子句。
    /// </summary>
    public sealed class SelectFragment
    {
        private readonly IList columnList = new ArrayList();
        private readonly List<string> columnAliasList = new List<string>();

        /// <summary>
        /// 在 <c>SELECT</c> 子句中添加一个表达式。
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="columnAlias"></param>
        /// <returns></returns>
        public SelectFragment AddExpression(SqlString expression, string columnAlias)
        {
            columnList.Add(expression);
            columnAliasList.Add(columnAlias);
            return this;
        }

        /// <summary>
        /// 在 <c>SELECT</c> 子句中添加一个字段。
        /// </summary>
        /// <param name="tableAlias">数据表别名</param>
        /// <param name="columnName">字段名称</param>
        /// <returns><see cref="SelectFragment"/></returns>
        public SelectFragment AddColumn(string tableAlias, string columnName)
        {
            return AddColumn(tableAlias, columnName, columnName);
        }

        /// <summary>
        /// 在 <c>SELECT</c> 子句中添加一个字段。
        /// </summary>
        /// <param name="tableAlias">数据表别名</param>
        /// <param name="columnName">字段名称</param>
        /// <param name="columnAlias">字段别名</param>
        /// <returns></returns>
        public SelectFragment AddColumn(string tableAlias, string columnName, string columnAlias)
        {
            if (String.IsNullOrEmpty(tableAlias))
            {
                columnList.Add(new DbObjectName(columnName));
            }
            else
            {
                columnList.Add(new SqlString(tableAlias, SqlString.DOT, new DbObjectName(columnName)));
            }

            columnAliasList.Add(columnAlias);
            return this;
        }

        /// <summary>
        /// 在 <c>SELECT</c> 子句中添加多个字段。
        /// </summary>
        /// <param name="tableAlias">数据表别名</param>
        /// <param name="columnNames">字段名称列表</param>
        /// <param name="columnAliases">字段别名列表</param>
        /// <returns></returns>
        public SelectFragment AddColumns(string tableAlias, string[] columnNames, string[] columnAliases)
        {
            for (int i = 0; i < columnNames.Length; i++)
            {
                if (!String.IsNullOrEmpty(columnNames[i]))
                {
                    AddColumn(tableAlias, columnNames[i], columnAliases[i]);
                }
            }

            return this;
        }

        /// <summary>
        /// 在 <c>SELECT</c> 添加表达式查询。
        /// </summary>
        /// <param name="tableAlias">数据表别名</param>
        /// <param name="formula">表达式</param>
        /// <param name="formulaAlias">表达式别名</param>
        /// <returns></returns>
        public SelectFragment AddFormula(string tableAlias, string formula, string formulaAlias)
        {
            return AddColumn(null, formula, formulaAlias);
        }

        /// <summary>
        /// 在 <c>SELECT</c> 添加表达式查询。
        /// </summary>
        /// <param name="tableAlias">数据表别名</param>
        /// <param name="formulas">表达式</param>
        /// <param name="formulaAliases">表达式别名</param>
        /// <returns></returns>
        public SelectFragment AddFormulas(string tableAlias, string[] formulas, string[] formulaAliases)
        {
            for (int i = 0; i < formulas.Length; i++)
            {
                if (!String.IsNullOrEmpty(formulas[i]))
                {
                    AddFormula(tableAlias, formulas[i], formulaAliases[i]);
                }
            }

            return this;
        }

        /// <summary>
        /// 将 <c>SELECT</c> 子句转换为 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="sqlOptions"></param>
        /// <returns>描述一个 <c>SELECT</c> 子句的 <see cref="SqlString"/> 对象。</returns>
        public SqlString ToSqlStringFragment(IDaoFactory factory, SqlOptions sqlOptions)
        {
            return ToSqlStringFragment(factory, sqlOptions, false);
        }

        /// <summary>
        /// 将 <c>SELECT</c> 子句转换为 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="sqlOptions"></param>
        /// <param name="includeLeadingComma">在子句前是否添加逗号</param>
        /// <returns>描述一个 <c>SELECT</c> 子句的 <see cref="SqlString"/> 对象。</returns>
        public SqlString ToSqlStringFragment(IDaoFactory factory, SqlOptions sqlOptions, bool includeLeadingComma)
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            bool found = false;
            for (int i = 0; i < columnList.Count; i++)
            {
                string columnAlias = columnAliasList[i];

                if (found || includeLeadingComma)
                {
                    builder.Add(SqlString.CommaSpace);
                }

                builder.AddObject(columnList[i]).Add(" AS ").Add(factory.Driver.QuoteName(columnAlias));

                found = true;
            }

            return builder.ToSqlString();
        }
    }
}