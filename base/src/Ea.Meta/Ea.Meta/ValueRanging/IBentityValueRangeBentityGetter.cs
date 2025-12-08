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
    public interface IBentityValueRangeBentityGetter
    {
        /// <summary>
        /// 字典可选
        /// </summary>
        bool IntIdOptional
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="arg">补充参数</param>
        /// <returns></returns>
        ICollection<Bentity> Get(IRunningContext runningContext, string arg);
    }
}
