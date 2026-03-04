using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 元模型的简便表达式资源接口
    /// </summary>
    public interface IMetaModelEasyExpressionResource
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="aliasOrGlobalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> GetDataItemResourceEnumerator();
    }
}
