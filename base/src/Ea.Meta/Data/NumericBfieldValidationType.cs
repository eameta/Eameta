using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数值型字段验证方式
    /// </summary>
    public enum NumericBfieldValidationType
    {
        /// <summary>
        /// 不验证
        /// </summary>
        None,
        /// <summary>
        /// 包含
        /// </summary>
        Inclusive,
        /// <summary>
        /// 排除
        /// </summary>
        Exclusive
    }
}
