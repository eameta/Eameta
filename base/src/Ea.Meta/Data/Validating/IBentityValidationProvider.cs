using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 表数据验证器提供器
    /// </summary>
    public interface IBentityValidationProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<IBentityValidation> GetAll(IRunningContext runningContext);
    }
}
