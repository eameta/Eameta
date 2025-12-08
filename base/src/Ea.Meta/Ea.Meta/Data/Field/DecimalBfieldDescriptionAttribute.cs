using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 高精度字段描述特征基类
    /// </summary>
    public sealed class DecimalBfieldDescriptionAttribute: FieldBfieldDescriptionAttribute
    {
        private readonly byte precision;
        private readonly byte scale;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        public DecimalBfieldDescriptionAttribute(byte precision, byte scale)
        {
            this.precision = precision;
            this.scale = scale;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Precision
        {
            get { return precision; }
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Scale
        {
            get { return scale; }
        }
    }
}
