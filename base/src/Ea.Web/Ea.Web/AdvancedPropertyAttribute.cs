using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 高级属性（与普通属性区别开，提高设计效率）
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class AdvancedPropertyAttribute: Attribute
    {
    }
}
