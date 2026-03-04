using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Logging
{
    /// <summary>
    /// 标记表规格不记录数据变动日志
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class DmLogIgnoreAttribute: Attribute
    {
    }
}
