using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 密码字段描述特征基类
    /// </summary>
    public sealed class PasswordBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        private readonly int maxLength;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxLength"></param>
        public PasswordBfieldDescriptionAttribute(int maxLength)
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
        /// 加密器类型
        /// </summary>
        public Type EncryptionType { get; set; }
    }
}
