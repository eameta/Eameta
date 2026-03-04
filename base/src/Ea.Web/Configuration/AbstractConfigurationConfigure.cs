using System;
using System.Collections.Generic;
using System.Text;
using Ea.Customization.Configuration;
using Ea.Extensive;
using Ea.Web.UI;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractConfigurationConfigure<T>: AbstractConfigurationSectionPage<T>, IConfigurationConfigure where T: Ea.Customization.Configuration.EaConfigurationSection, new()
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(GetString(UsualTextTemplate.Configure0), GetString<T>());
        }
    }

    /// <summary>
    /// 标记型接口，方便查找
    /// </summary>
    internal interface IConfigurationConfigure
    {
    }
}
