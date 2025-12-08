using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 枚举型图标特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum)]
    public sealed class IconAttribute: Attribute
    {
    }
}
