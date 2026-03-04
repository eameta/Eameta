using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(INecessaryCssService))]
    sealed class NecessaryCssService : AbstractSingletonMetaModelService<NecessaryCss>, INecessaryCssService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override bool IsSkipReadingMeta(IRunningContext runningContext)
        {
            // 内核发生致命异常时跳过元数据读取，让系统保持可访问状态
            return runningContext.Kernel.Status == KernelStatus.Fatal;
        }
    }
}
