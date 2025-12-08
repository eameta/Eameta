using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DaoOptions
    {
        /// <summary>
        /// 
        /// </summary>
        public readonly static DaoOptions Default = new DaoOptions(true);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enableDmLog"></param>
        public DaoOptions(bool enableDmLog)
        {
            EnableDmLog = enableDmLog;
        }

        /// <summary>
        /// 启用数据操纵日志
        /// </summary>
        public bool EnableDmLog
        {
            get;
        }
    }
}
