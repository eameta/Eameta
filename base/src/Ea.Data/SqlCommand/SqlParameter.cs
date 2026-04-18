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

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 表示一个参数
    /// </summary>
    [Serializable]
    public class SqlParameter
    {
        private readonly string name;
        private readonly DataType dataType;

        /// <summary>
        /// 初始化参数对象
        /// </summary>
        /// <param name="name">参数名称</param>
        public SqlParameter( string name )
        {
            this.name = name;
        }

        /// <summary>
        /// 初始化参数对象
        /// </summary>
        /// <param name="name">参数名称</param>
        /// <param name="dataType">参数的数据类型</param>
        public SqlParameter( string name, DataType dataType )
        {
            this.name = name;
            this.dataType = dataType;
        }

        /// <summary>
        /// 初始化参数对象
        /// </summary>
        /// <param name="prefix">前缀（可能是表别名，也可能是子查询的别名）</param>
        /// <param name="name">参数名称</param>
        /// <param name="dataType">参数的数据类型</param>
        public SqlParameter( string prefix, string name, DataType dataType )
        {
            if ( String.IsNullOrEmpty(prefix) )
            {
                this.name = name;
            }
            else
            {
                // 增加这个前缀的目的是为了避免内嵌查询与外部查询的参数冲突
                this.name = string.Concat( prefix, SqlString.DOT, name );
            }

            this.dataType = dataType;
        }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string Name
        {
            get { return name ?? String.Empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value></value>
        public DataType DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 用作特定类型的哈希函数。<see cref="M:System.Object.GetHashCode"></see> 适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>
        /// 当前 <see cref="T:System.Object"></see> 的哈希代码。
        /// </returns>
        public override int GetHashCode()
        {
            return name.GetHashCode() ^ dataType.GetHashCode();
        }

        /// <summary>
        /// 确定指定的 <see cref="T:System.Object"></see> 是否等于当前的 <see cref="T:System.Object"></see>。
        /// </summary>
        /// <param name="obj">与当前的 <see cref="T:System.Object"></see> 进行比较的 <see cref="T:System.Object"></see>。</param>
        /// <returns>
        /// 如果指定的 <see cref="T:System.Object"></see> 等于当前的 <see cref="T:System.Object"></see>，则为 true；否则为 false。
        /// </returns>
        public override bool Equals( object obj )
        {
            if( obj == null )
            {
                return false;
            }

            SqlParameter rhs = obj as SqlParameter;
            return rhs != null && Equals( rhs, true );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rhs"></param>
        /// <param name="isTypeSensitive">if set to <c>true</c> [is type sensitive].</param>
        /// <returns></returns>
        protected bool Equals( SqlParameter rhs, bool isTypeSensitive )
        {
            if( isTypeSensitive )
            {
                if( GetType() != rhs.GetType() )
                {
                    return false;
                }
            }

            return ( DataType.Equals( rhs.DataType ) && Name.Equals( rhs.Name ) );
        }

        /// <summary>
        /// 返回表示当前 <see cref="T:System.Object"></see> 的 <see cref="T:System.String"></see>。
        /// </summary>
        /// <returns>
        /// 	<see cref="T:System.String"></see>，表示当前的 <see cref="T:System.Object"></see>。
        /// </returns>
        public override string ToString()
        {
            return "@" + Name;
        }

        #region 工具方法，创建参数

        /// <summary>
        /// 生成参数对象
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static SqlParameter GenerateParameter(string name, DataType dataType)
        {
            return new SqlParameter(name, dataType);
        }

        /// <summary>
        /// 生成参数对象
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="name"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static SqlParameter GenerateParameter(string prefix, string name, DataType dataType)
        {
            return new SqlParameter(prefix, name, dataType);
        }

        #endregion
    }
}