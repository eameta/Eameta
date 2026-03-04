using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 模块服务
    /// </summary>
    public interface IModuleService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Module Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out Module module);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<Module> Modules { get; }
    }
}
