using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        IEnumerable GetModels(IRunningContext runningContext);

        /// <summary>
        /// 尝试获取指定路径的主要元模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model);
    }
}
