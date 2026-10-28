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
using System;
using System.Collections;
using System.Text;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 描述一个数据库查询语句
    /// </summary>
    [Serializable]
    public sealed class SqlString
    {
        private readonly object[] fragments;
        private int[] parameterIndexes;

        /// <summary>
        /// 空查询语句
        /// </summary>
        public static readonly SqlString Empty = new SqlString(new object[0]);

        /// <summary>
        /// 在下一个Dao中执行，本语句用于切割多个sql语句，使之分别在不同的dao中执行，因为某些数据库的某些语句不会立即生效
        /// </summary>
        public static readonly SqlString NextDao = new SqlString(new object[0]);

        /// <summary>
        /// 创建 <see cref="SqlString"/> 对象的新实例。
        /// </summary>
        /// <param name="fragment"></param>
        public SqlString( string fragment )
            : this( new object[]{ fragment } )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fragment"></param>
        public SqlString(object fragment)
            : this(new object[]{fragment})
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fragment1"></param>
        /// <param name="fragment2"></param>
        public SqlString(object fragment1, object fragment2)
            : this(new object[] { fragment1, fragment2 })
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fragment1"></param>
        /// <param name="fragment2"></param>
        /// <param name="fragment3"></param>
        public SqlString(object fragment1, object fragment2, object fragment3)
            : this(new object[] { fragment1, fragment2, fragment3 })
        {
        }

        /// <summary>
        /// 创建 <see cref="SqlString"/> 对象的新实例。
        /// </summary>
        /// <param name="fragments"></param>
        public SqlString( object[] fragments )
        {
            this.fragments = fragments;
        }

        /// <summary>
        /// 获取片段集合
        /// </summary>
        /// <value>片段集合</value>
        public object[] GetFragments()
        {
            return fragments;
        }

        /// <summary>
        /// 获取片段数量
        /// </summary>
        /// <returns></returns>
        public int GetFragmentCount()
        {
            return fragments.Length;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return fragments.Length == 0; }
        }

        /// <summary>
        /// 获取一个值，指示在当前 <see cref="SqlString"/> 中是否包含没有定义类型的参数。
        /// </summary>
        public bool ContainsUntypedParameter
        {
            get
            {
                for( int i = 0; i < fragments.Length; i++ )
                {
                    SqlParameter paramPart = fragments[i] as SqlParameter;
                    if( paramPart != null )
                    {
                        if( paramPart.DataType == null )
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// 获取参数的在 <see cref="SqlString"/> 索引表
        /// </summary>
        public int[] GetParameterIndexes()
        {
            if( parameterIndexes == null )
            {
                ArrayList paramList = new ArrayList();
                for( int i = 0; i < fragments.Length; i++ )
                {
                    if( fragments[i] is SqlParameter )
                    {
                        paramList.Add( i );
                    }
                }

                parameterIndexes = (int[])paramList.ToArray( typeof(int) );
            }

            return parameterIndexes;
        }

        /// <summary>
        /// 附加一个字符串到 <see cref="SqlString"/> 上。
        /// </summary>
        /// <param name="rhs">The RHS.</param>
        /// <returns></returns>
        public SqlString Append( string rhs )
        {
            object[] temp = new object[fragments.Length + 1];
            Array.Copy( fragments, 0, temp, 0, fragments.Length );
            temp[fragments.Length] = rhs;

            return new SqlString( temp );
        }

        /// <summary>
        /// Appends the specified RHS.
        /// </summary>
        /// <param name="rhs">The RHS.</param>
        /// <returns></returns>
        public SqlString Append( SqlString rhs )
        {
            object[] temp = new object[rhs.GetFragments().Length + GetFragments().Length];
            Array.Copy( fragments, 0, temp, 0, fragments.Length );
            Array.Copy( rhs.GetFragments(), 0, temp, GetFragments().Length, rhs.GetFragments().Length );

            return new SqlString( temp );
        }

        /// <summary>
        /// Trims this instance.
        /// </summary>
        /// <returns></returns>
        public SqlString Trim()
        {
            SqlStringBuilder builder = new SqlStringBuilder( Compact() );

            if( builder.Count == 0 )
            {
                return builder.ToSqlString();
            }

            string begin = builder[0] as string;
            int endIndex = builder.Count - 1;
            string end = builder[endIndex] as string;

            if( endIndex == 0 && begin != null )
            {
                builder[0] = begin.Trim();
            }
            else
            {
                if( begin != null )
                {
                    builder[0] = begin.TrimStart();
                }

                if( end != null )
                {
                    builder[builder.Count - 1] = end.TrimEnd();
                }
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 使<see cref="SqlString"/>更加紧凑。
        /// </summary>
        /// <returns></returns>
        public SqlString Compact()
        {
            StringBuilder builder = new StringBuilder();
            SqlStringBuilder sqlBuilder = new SqlStringBuilder();
            string builderString;

            foreach( object part in GetFragments() )
            {
                string stringPart = part as string;

                if( stringPart != null )
                {
                    builder.Append( stringPart );
                }
                else
                {
                    builderString = builder.ToString();

                    // don't add an empty string into the new compacted SqlString
                    if( builderString.Length != 0 )
                    {
                        sqlBuilder.Add( builderString );
                    }

                    builder = new StringBuilder();

                    DbObjectName dbObjectName = part as DbObjectName;
                    if (dbObjectName != null)
                    {
                        sqlBuilder.Add(dbObjectName);
                    }
                    else
                    {
                        sqlBuilder.Add((SqlParameter)part);
                    }
                }
            }

            // make sure the contents of the builder have been added to the sqlBuilder
            builderString = builder.ToString();

            if( builderString.Length > 0 )
            {
                sqlBuilder.Add( builderString );
            }

            return sqlBuilder.ToSqlString();
        }

        /// <summary>
        /// 返回表示当前 <see cref="SqlString" /> 的字符串描述。
        /// </summary>
        /// <returns>
        /// 	<see cref="T:System.String"/>，表示当前的 <see cref="SqlString"></see>。
        /// </returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder( fragments.Length * 15 );
            for( int i = 0; i < fragments.Length; i++ )
            {
                builder.Append( fragments[i].ToString() );
            }
            return builder.ToString();
        }

        #region 常量

        /// <summary>
        /// 点
        /// </summary>
        public const string DOT = ".";

        /// <summary>
        /// 点
        /// </summary>
        public const char DOT_CHAR = '.';

        /// <summary>
        /// 下划线
        /// </summary>
        public static readonly char Underscore = '_';

        /// <summary>
        /// 带后缀空格的逗号
        /// </summary>
        public static readonly string CommaSpace = ", ";

        /// <summary>
        /// 逗号
        /// </summary>
        public static readonly string Comma = ",";

        /// <summary>
        /// 开括号
        /// </summary>
        public static readonly string OpenParen = "(";

        /// <summary>
        /// 闭括号
        /// </summary>
        public static readonly string ClosedParen = ")";

        /// <summary>
        /// 单引号 
        /// </summary>
        public static readonly char SingleQuote = '\'';

        /// <summary>
        /// 分号
        /// </summary>
        public static readonly string Semicolon = ";";

        /// <summary>
        /// 空白符
        /// </summary>
        public const string WHITESPACE = " ";

        #endregion
    }
}