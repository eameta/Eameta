using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 标记Javascript中会用到的页面
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class JavacriptKeyPageAttribute: Attribute
    {
    }
}
