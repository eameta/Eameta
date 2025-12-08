using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public static class BfieldGetter
    {
        /// <summary>
        /// 单表
        /// </summary>
        public sealed class OneBentity : IBfieldValueRangeBfieldGetter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="entityName"></param>
            /// <returns></returns>
            public ICollection<Bfield> Get(IRunningContext runningContext, string entityName)
            {
                List<Bfield> bfields = new List<Bfield>();
                if (!String.IsNullOrEmpty(entityName))
                {
                    foreach (Bfield bfield in runningContext.Service<IBentityService>().Get(entityName).Fields)
                    {
                        bfields.Add(bfield);
                    }
                }
                return bfields;
            }
        }
    }
}
