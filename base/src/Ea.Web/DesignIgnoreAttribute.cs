using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 设计时需要忽略的类型（响应者或控件等）
    /// </summary>
    /// <remarks>比如：需要忽略的页面，属于仅在设计情况下使用，且含有必要参数的页面。</remarks>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class DesignIgnoreAttribute: Attribute
    {
    }
}
