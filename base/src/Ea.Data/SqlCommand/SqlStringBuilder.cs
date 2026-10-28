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

using System.Collections;
using Ea.Data.Properties;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// <see cref="SqlString"/>构建器。
    /// </summary>
    internal sealed class SqlStringBuilder
    {
        private readonly ArrayList fragments;

        /// <summary>
        /// 创建 <see cref="SqlStringBuilder"/> 对象的新实例。
        /// </summary>
        public SqlStringBuilder()
            : this(16)
        {
        }

        /// <summary>
        /// 创建 <see cref="SqlStringBuilder"/> 对象的新实例。
        /// </summary>
        /// <param name="fragmentCapacity"></param>
        public SqlStringBuilder(int fragmentCapacity)
        {
            fragments = new ArrayList(fragmentCapacity);
        }

        /// <summary>
        /// 创建 <see cref="SqlStringBuilder"/> 对象的新实例。
        /// </summary>
        /// <param name="sqlString"></param>
        public SqlStringBuilder(SqlString sqlString)
        {
            fragments = new ArrayList(sqlString.GetFragmentCount());
            foreach (object fragment in sqlString.GetFragments())
            {
                if (fragment != null)
                {
                    fragments.Add(fragment);
                }
            }
        }

        /// <summary>
        /// Gets or sets the <c>sqlPart</c> at the specified index.
        /// </summary>
        /// <value></value>
        public object this[int index]
        {
            get { return fragments[index]; }
            set { fragments[index] = value; }
        }

        /// <summary>
        /// 在 <see cref="SqlStringBuilder"/> 中所包含的 <c>SqlPart</c> 的数量。
        /// </summary>
        public int Count
        {
            get { return fragments.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        public SqlStringBuilder Add(string segment)
        {
            if (segment != null)
            {
                fragments.Add(segment);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlParameter"></param>
        public SqlStringBuilder Add(SqlParameter sqlParameter)
        {
            if (sqlParameter != null)
            {
                fragments.Add(sqlParameter);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbObjectName"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(DbObjectName dbObjectName)
        {
            if (dbObjectName != null)
            {
                fragments.Add(dbObjectName);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(SqlString sqlString)
        {
            return sqlString != null ? Add(sqlString, null, null, null, false) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlstrings"></param>
        public SqlStringBuilder Add(params SqlString[] sqlstrings)
        {
            foreach (SqlString sqlString in sqlstrings)
            {
                Add(sqlString, null, null, null, false);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="prefix"></param>
        /// <param name="op"></param>
        /// <param name="postfix"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(SqlString sqlString, string prefix, string op, string postfix)
        {
            return Add(new SqlString[] {sqlString}, prefix, op, postfix, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlstring"></param>
        /// <param name="prefix"></param>
        /// <param name="op"></param>
        /// <param name="postfix"></param>
        /// <param name="wrapStatement"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(SqlString sqlstring, string prefix, string op, string postfix, bool wrapStatement)
        {
            return Add(new SqlString[] {sqlstring}, prefix, op, postfix, wrapStatement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlStrings"></param>
        /// <param name="prefix"></param>
        /// <param name="op"></param>
        /// <param name="postfix"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(SqlString[] sqlStrings, string prefix, string op, string postfix)
        {
            return Add(sqlStrings, prefix, op, postfix, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlStrings"></param>
        /// <param name="prefix"></param>
        /// <param name="op"></param>
        /// <param name="postfix"></param>
        /// <param name="wrapStatement"></param>
        /// <returns></returns>
        public SqlStringBuilder Add(SqlString[] sqlStrings, string prefix, string op, string postfix, bool wrapStatement)
        {
            if (prefix != null)
            {
                fragments.Add(prefix);
            }

            bool opNeeded = false;

            foreach (SqlString sqlString in sqlStrings)
            {
                if (opNeeded)
                {
                    fragments.Add(' ' + op + ' ');
                }

                opNeeded = true;

                if (wrapStatement)
                {
                    fragments.Add(SqlString.OpenParen);
                }

                foreach (object fragment in sqlString.GetFragments())
                {
                    if (fragment != null)
                    {
                        fragments.Add(fragment);
                    }
                }

                if (wrapStatement)
                {
                    fragments.Add(SqlString.ClosedParen);
                }
            }

            if (postfix != null)
            {
                fragments.Add(postfix);
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fragment"></param>
        /// <returns></returns>
        public SqlStringBuilder AddObject(object fragment)
        {
            if (fragment == null)
            {
                return this;
            }

            // 处理参数对象
            SqlParameter sqlParameter = fragment as SqlParameter;
            if (sqlParameter != null)
            {
                return Add(sqlParameter);
            }

            // 字符串对象
            string _string = fragment as string;
            if (_string != null)
            {
                return Add(_string);
            }

            // 处理数据库对象名
            DbObjectName dbObjectName = fragment as DbObjectName;
            if (dbObjectName != null)
            {
                return Add(dbObjectName);
            }

            // 处理Sql字符串
            SqlString sqlstring = fragment as SqlString;
            if (sqlstring != null)
            {
                return Add(sqlstring, null, null, null, false);
            }

            throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_SqlCommand_SqlStringBuilder_FragmetNotSupport, fragment.GetType()));
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            return new SqlString((object[]) fragments.ToArray(typeof (object)));
        }

        /// <summary>
        /// 返回表示当前 <see cref="T:System.Object"></see> 的 <see cref="T:System.String"></see>。
        /// </summary>
        /// <returns>
        /// 	<see cref="T:System.String"></see>，表示当前的 <see cref="T:System.Object"></see>。
        /// </returns>
        public override string ToString()
        {
            return ToSqlString().ToString();
        }
    }
}