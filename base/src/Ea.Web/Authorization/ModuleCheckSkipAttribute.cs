using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 标记当前响应者跳过模块权限检查
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ModuleCheckSkipAttribute : Attribute
    {
    }
}
