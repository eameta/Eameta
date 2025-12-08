using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("49078403-9b4a-42fc-9cbb-8ce4c51b7c44")] //038407494a9bfc429cbb8ce4c51b7c44
    public sealed class BentityValidatingScene
    {
        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus
        {
            get;
            set;
        }

        /// <summary>
        /// 时机
        /// </summary>
        public BentityValidatingMoment Moment
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildKey()
        {
            return BuildKey(DataStatus, Moment);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataStatus"></param>
        /// <param name="moment"></param>
        /// <returns></returns>
        public static string BuildKey(DataStatus dataStatus, BentityValidatingMoment moment)
        {
            return $"{dataStatus}.{moment}";
        }
    }
}
