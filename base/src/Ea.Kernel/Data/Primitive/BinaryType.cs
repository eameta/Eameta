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
    public sealed class BinaryType : DataType, ILengthBased
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly BinaryType Default = new BinaryType();

        /// <summary>
        /// 
        /// </summary>
        internal static readonly byte[] Empty = new byte[0];

        /// <summary>
        /// 
        /// </summary>
        public BinaryType()
            : this(100)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        public BinaryType(int length)
            : base(DbType.Binary, length)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Binary"; }
        }

        #region ILengthBased 成员

        DataType ILengthBased.Create(int length)
        {
            return new BinaryType(length);
        }

        #endregion

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return Empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return Empty; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return typeof (byte[]); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override object RegularImpl(object value)
        {
            byte[] typedValue = (byte[]) value;
            if(typedValue == null)
            {
                return null;
            }

            if (typedValue.Length <= Length)
            {
                return typedValue;
            }

            byte[] shorted = new byte[Length];
            Array.Copy(typedValue, 0, shorted, 0, Length);
            return shorted;
        }
    }
}