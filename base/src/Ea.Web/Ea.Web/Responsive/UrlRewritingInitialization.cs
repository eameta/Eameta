using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Meta;
using Ea.Security;
using Ea.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UrlRewritingInitialization: IFunctionInitialization
    {
        /// <summary>
        /// 是否需要执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IFunctionInitialization.IsAvailiable(IRunningContext runningContext)
        {
            UrlRewriting fromFile = UrlRewriting.GetFromFile(runningContext.Kernel);
            UrlRewriting fromMeta = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
            return fromFile.Hash != fromMeta.Hash;
        }

        /// <summary>
        /// 执行初始化动作
        /// </summary>
        /// <param name="runningContext"></param>
        void IFunctionInitialization.Execute(IRunningContext runningContext)
        {
            UrlRewriting urlRewriting = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
            Kernel kernel = runningContext.Kernel;
            UrlRewriting.SaveToFile(kernel, urlRewriting);
        }
    }
}
