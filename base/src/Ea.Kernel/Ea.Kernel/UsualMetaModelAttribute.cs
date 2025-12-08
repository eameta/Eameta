using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 常用模型标记特征（用于在设计时优先列出常用模型）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class UsualMetaModelAttribute: Attribute
    {
    }
}
