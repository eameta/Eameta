using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Apps;

/// <summary>
/// 
/// </summary>
internal sealed class SubappMetaModelProvider : AbstractPrimaryMetaModelProvider<Subapp>
{
    /// <summary>
    /// 
    /// </summary>
    public SubappMetaModelProvider()
        : base(Subapp.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 2)
    {
    }

    /// <summary>
    /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
    /// </summary>
    public override Type ServiceType
    {
        get { return typeof(ISubappService); }
    }
}