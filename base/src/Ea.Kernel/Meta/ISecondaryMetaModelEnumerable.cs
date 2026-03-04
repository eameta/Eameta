using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 二级元模型枚举接口
    /// </summary>
    public interface ISecondaryMetaModelEnumerable : IEnumerable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel Get(string index);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void Remove(string index);
    }
}
