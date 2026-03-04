using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据存储类型
    /// </summary>
    public enum MetaStoreType
    {
        /// <summary>
        /// 空（用于暂时未确定元数据存储类型的情况）
        /// </summary>
        None = 0,
        /// <summary>
        /// 基础级
        /// </summary>
        Basic = 1,
        /// <summary>
        /// 行业级
        /// </summary>
        Special = 2,
        /// <summary>
        /// 实施级（存储实施期二次开发功能的元数据）
        /// </summary>
        Implement = 3
    }
}
