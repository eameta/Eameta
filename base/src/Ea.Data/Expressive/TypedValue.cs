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

using Ea.Data.Primitive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 强类型值
    /// </summary>
    public sealed class TypedValue
    {
        readonly DataType type;
        readonly object value;

        /// <summary>
        /// 强类型值
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        public TypedValue( DataType type, object value )
        {
            ArgumentValidation.CheckNull( "type", type );

            this.type = type;
            this.value = value;
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public DataType Type
        {
            get { return type; }
        }

        /// <summary>
        /// 数据值
        /// </summary>
        public object Value
        {
            get { return value; }
        }

        /// <summary>
        /// 用作特定类型的哈希函数。<see cref="M:System.Object.GetHashCode"></see> 适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>
        /// 当前 <see cref="T:System.Object"></see> 的哈希代码。
        /// </returns>
        public override int GetHashCode()
        {
            return type.GetHashCode() ^ ( value == null ? 0 : value.GetHashCode() );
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
            TypedValue typedValue = obj as TypedValue;
            if ( typedValue == null )
            {
                return false;
            }

            return typedValue.Type.Equals( type ) && Equals( typedValue.value, value );
        }

        /// <summary>
        /// 返回表示当前 <see cref="T:System.Object"></see> 的 <see cref="T:System.String"></see>。
        /// </summary>
        /// <returns>
        /// 	<see cref="T:System.String"></see>，表示当前的 <see cref="T:System.Object"></see>。
        /// </returns>
        public override string ToString()
        {
            return value.ToString();
        }
    }
}
