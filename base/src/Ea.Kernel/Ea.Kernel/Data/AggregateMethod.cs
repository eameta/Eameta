using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 聚合方式
    /// </summary>
    public enum AggregateMethod
    {
        /// <summary>
        /// 不聚合
        /// </summary>
        None,
        /// <summary>
        /// 求和
        /// </summary>
        Sum,
        /// <summary>
        /// 计数
        /// </summary>
        Count,
        /// <summary>
        /// 最大值
        /// </summary>
        Max,
        /// <summary>
        /// 最小值
        /// </summary>
        Min,
        /// <summary>
        /// 平均值
        /// </summary>
        Average,
        /// <summary>
        /// 哈希（用于感知子表的变化）
        /// </summary>
        Hash,
        /// <summary>
        /// 自定义聚合
        /// </summary>
        Customized
    }
}
