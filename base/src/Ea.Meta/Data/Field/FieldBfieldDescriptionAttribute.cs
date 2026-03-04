using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 单实体字段描述特征基类
    /// </summary>
    public class FieldBfieldDescriptionAttribute : BfieldDescriptionAttribute
    {
        /// <summary>
        /// 公式
        /// </summary>
        public string Formula
        {
            get;
            set;
        }

        /// <summary>
        /// 初始值表达式
        /// </summary>
        public string InitialValue
        {
            get;
            set;
        }
    }
}
