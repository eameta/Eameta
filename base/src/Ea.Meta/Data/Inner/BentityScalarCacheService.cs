using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityScalarCacheService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalarId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(Comb bentityScalarId, out object value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalarId"></param>
        /// <param name="userKey"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, DataKey userKey, out object value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="bentityScalarId"></param>
        public void ReleaseCache(Comb bentityScalarId)
        {
        }
    }
}
