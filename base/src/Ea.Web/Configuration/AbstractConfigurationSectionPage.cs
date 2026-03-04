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
    [DesignIgnore]
    public abstract class AbstractConfigurationSectionPage<T>: AbstractPageControl where T: Ea.Customization.Configuration.EaConfigurationSection, new()
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(Ea.Data.DataContext parent, Ea.Data.DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(Kernel.Configuration.GetSection<T>(new T().SectionName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(Ea.Data.DataResource parent, Ea.Data.DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>();
        }
    }
}
