using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPredefinedActionSetService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        PredefinedActionSet Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="predefinedActionSet"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out PredefinedActionSet predefinedActionSet);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        List<PredefinedActionSet> GetAll(Comb moduleId);

        /// <summary>
        /// 
        /// </summary>
        ICollection<PredefinedActionSet> ActionSets { get; }
    }
}
