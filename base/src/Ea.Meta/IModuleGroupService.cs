using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 模块组服务
    /// </summary>
    public interface IModuleGroupService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ModuleGroup Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out ModuleGroup moduleGroup);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="displayName"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        bool TryFind(IRunningContext runningContext, string displayName, out ModuleGroup moduleGroup);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<ModuleGroup> Groups { get; }
    }
}
