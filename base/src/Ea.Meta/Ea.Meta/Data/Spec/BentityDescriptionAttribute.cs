using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Spec
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class BentityDescriptionAttribute: Attribute
    {
        /// <summary>
        /// 实体表标签
        /// </summary>
        public string[] EntityTags
        {
            get;
            set;
        }

        /// <summary>
        /// 标志字段名属性的名称
        /// </summary>
        public string TokenBfield
        {
            get;
            set;
        }

        /// <summary>
        /// 流水号字段名属性的名称
        /// </summary>
        public string RunningNumberBfield
        {
            get;
            set;
        }
    }
}
