using System;

namespace Ea
{
    /// <summary>
    /// 具有Comb类型唯一键值类型应实现的接口
    /// </summary>
    public interface ICombIdentified
    {
        /// <summary>
        /// 唯一键
        /// </summary>
        Comb Id { get; set; }
    }
}