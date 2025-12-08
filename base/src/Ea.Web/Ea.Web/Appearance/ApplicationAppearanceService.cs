using Ea.Meta;
using Ea.Web.Appearance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Appearance;

/// <summary>
/// 
/// </summary>
[Service(typeof(IApplicationAppearanceService))]
sealed class ApplicationAppearanceService : AbstractSingletonMetaModelService<ApplicationAppearance>, IApplicationAppearanceService
{
}
