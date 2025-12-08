using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 函数分类
    /// </summary>
    public enum FunctionCategory
    {
        /// <summary>
        /// 常用
        /// </summary>
        Usual,
        /// <summary>
        /// 日期时间
        /// </summary>
        DateTime,
        /// <summary>
        /// 数值
        /// </summary>
        Numeric,
        /// <summary>
        /// 文本
        /// </summary>
        Text,
        /// <summary>
        /// 数据
        /// </summary>
        Data,
        /// <summary>
        /// 聚合
        /// </summary>
        Converge,
        /// <summary>
        /// 高级报表
        /// </summary>
        Report,
        /// <summary>
        /// 权限
        /// </summary>
        Purview,
        /// <summary>
        /// WEB
        /// </summary>
        Web,
        /// <summary>
        /// 二进制
        /// </summary>
        Binary,
        /// <summary>
        /// 安全（加密解密及相关）
        /// </summary>
        Security,
        /// <summary>
        /// 其它
        /// </summary>
        Other
    }
}
