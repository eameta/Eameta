using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 标准属性按简单属性处理，目前暂时没用上
    /// </summary>
    [AttributeUsage( AttributeTargets.Property, AllowMultiple = false, Inherited = false )]
    public sealed class XmlPlainAttribute : Attribute
    {
    }
}
