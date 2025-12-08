using Ea.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 布尔字段描述特征基类
    /// </summary>
    public sealed class BooleanBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanBfieldDescriptionAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning UsualMeaning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ColorType TrueColor
        {
            get;
            set;
        } = ColorType.Success;

        /// <summary>
        /// 
        /// </summary>
        public ColorType FalseColor
        {
            get;
            set;
        } = ColorType.Secondary;
    }
}
