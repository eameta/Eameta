using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataTriggerService : IService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trigger"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out IDataTrigger trigger);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<IDataTrigger> GetTriggersByEntity(string entityName);
    }
}
