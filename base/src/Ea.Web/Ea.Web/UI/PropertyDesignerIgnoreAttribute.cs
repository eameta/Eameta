using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 不提供属性设计器特征描述，表明该控件属性不提供设计器
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class PropertyDesignerIgnoreAttribute: Attribute
    {
    }
}
