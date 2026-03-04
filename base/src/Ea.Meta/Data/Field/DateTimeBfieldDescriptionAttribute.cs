using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 日期时间字段描述特征基类
    /// </summary>
    public sealed class DateTimeBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        private readonly DateTimePrecise precise;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxLength"></param>
        public DateTimeBfieldDescriptionAttribute(DateTimePrecise precise)
        {
            this.precise = precise;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimePrecise Precise
        {
            get { return precise; }
        }
    }
}
