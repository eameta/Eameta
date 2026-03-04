using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 文本字段描述特征基类
    /// </summary>
    public sealed class TextBfieldDescriptionAttribute: FieldBfieldDescriptionAttribute
    {
        private readonly int maxLength;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxLength"></param>
        public TextBfieldDescriptionAttribute(int maxLength)
        {
            this.maxLength = maxLength;
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxLength
        {
            get { return maxLength; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int MinLength
        {
            get;
            set;
        }
    }
}
