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
using System.Globalization;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DecimalType : DataType, IPrecisionBased
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DecimalType Default = new DecimalType();

        /// <summary>
        /// 
        /// </summary>
        public DecimalType()
            : this(19, 2)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precise"></param>
        /// <param name="scale"></param>
        public DecimalType(byte precise, byte scale)
            : base(DbType.Decimal, precise, scale)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Decimal"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return decimal.Zero; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return decimal.Zero; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeDecimal; }
        }

        #region IPrecisionBased 成员

        DataType IPrecisionBased.Create(byte precision, byte scale)
        {
            return new DecimalType(precision, scale);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override object RegularImpl(object value)
        {
            decimal typedValue = (decimal) value;
            return decimal.Round(typedValue, Scale);
        }

        /// <summary>
        /// 按指定的小数舍入方式规范处理数据
        /// </summary>
        /// <param name="value"></param>
        /// <param name="rounding">小数舍入方式</param>
        /// <returns></returns>
        public override object Regular(object value, DecimalRounding rounding)
        {
            if (value == null)
            {
                return null;
            }

            // 必须直接按目标舍入方式处理原始值：若先按默认方式规范一次，中点值已被舍去，无法再按其它方式舍入
            MidpointRounding midpointRounding = DecimalRoundingUtil.ToMidpointRounding(rounding);
            if (value is decimal decimalValue)
            {
                return decimal.Round(decimalValue, Scale, midpointRounding);
            }

            // 其它类型（整数、文本等）先转换为小数
            return decimal.Round((decimal) Convert.ChangeType(value, BaseTypeUtil.TypeDecimal), Scale, midpointRounding);
        }

        /// <summary>
        /// 根据给定值的精度，创建对应的数据类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DecimalType Create(decimal value)
        {
            string valueString = value.ToString(CultureInfo.InvariantCulture);
            int valueStringLength = valueString.Length;
            int offsetLeft = valueString[0] == '-' ? -1 : 0;

            int dotPosition = valueString.IndexOf('.');
            // 有小数部分的情况
            if (dotPosition >= 0)
            {
                int lengthWithoutDot = valueStringLength - 1;
                return new DecimalType((byte)(lengthWithoutDot + offsetLeft), (byte)(lengthWithoutDot - dotPosition));
            }

            // 无小数部分的情况
            return new DecimalType((byte)valueStringLength, 0);
        }
    }
}