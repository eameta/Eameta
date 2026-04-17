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

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class StringType : DataType, ILengthBased
    {
        /// <summary>
        /// 最大短文本长度，超过本长度就按长文本TEXT处理
        /// </summary>
        public const int UNDER_LOB_MAX = 999;

        /// <summary>
        /// 
        /// </summary>
        public static readonly StringType Default = new StringType();

        /// <summary>
        /// 
        /// </summary>
        public static readonly StringType Max = new StringType(Int32.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public StringType()
            : this(100)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        public StringType(int length)
            : base(DbType.String, length)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override string Name
        {
            get { return "String"; }
        }

        #region ILengthBased 成员

        DataType ILengthBased.Create(int length)
        {
            return new StringType(length);
        }

        #endregion

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return String.Empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return String.Empty; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeString; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override object RegularImpl(object value)
        {
            string typedValue = (string) value;
            if (typedValue == null)
            {
                return EmptyValue;
            }
            return typedValue.Length <= Length ? typedValue : typedValue.Substring(0, Length);
        }
    }
}