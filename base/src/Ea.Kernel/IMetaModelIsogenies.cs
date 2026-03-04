using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea
{
    /// <summary>
    /// 元模型的同源模型获取接口
    /// </summary>
    public interface IMetaModelIsogenies
    {
        /// <summary>
        /// 获取同源模型
        /// </summary>
        /// <returns></returns>
        ICollection<IMetaModel> GetIsogenies();
    }
}
