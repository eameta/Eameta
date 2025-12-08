using Ea.Web.Appearance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Appearance;

/// <summary>
/// 
/// </summary>
sealed class ApplicationAppearanceMetaModelProvider : AbstractSingletonMetaModelProvider<ApplicationAppearance, IApplicationAppearanceService>
{
    /// <summary>
    /// 
    /// </summary>
    public ApplicationAppearanceMetaModelProvider()
        : base(ApplicationAppearance.META_PATH)
    {
    }
}
