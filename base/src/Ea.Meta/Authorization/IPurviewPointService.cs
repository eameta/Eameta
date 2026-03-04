using System;
using System.Collections.Generic;
using Ea.Authorization.Data;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPurviewPointService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        PurviewPoint Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out PurviewPoint point);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        PurviewPoint GetTreeByModule(Comb moduleId);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<PurviewPoint> Points { get; }
    }
}
