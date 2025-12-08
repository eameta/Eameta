using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public enum LicenseBindingType
    {
        /// <summary>
        /// 有时限（不绑定硬件，但有时间限制）
        /// </summary>
        Evaluation,
        /// <summary>
        /// 绑定机器（如网卡）
        /// </summary>
        Machine,
        /// <summary>
        /// 绑定外部硬件（如加密狗）
        /// </summary>
        ExternalHardware,
        /// <summary>
        /// 绑定数据架构
        /// </summary>
        DataSchema,
        /// <summary>
        /// 跳过绑定
        /// </summary>
        Skip
    }
}
