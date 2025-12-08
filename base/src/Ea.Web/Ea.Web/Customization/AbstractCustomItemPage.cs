using System;
using Ea.Customization;
using Ea.Data;
using Ea.Meta;
using Ea.Web;
using Ea.Web.UI;

namespace Ea.Web.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_PATH, typeof(string), true)]
    public abstract class AbstractCustomItemPage: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_PATH = "path";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            CustomItem customItem = RunningContext.Actuator<CustomAccessObject>().Get(QueryString.Get<string>(PARAM_PATH), DataKey.Empty);
            current.Set(customItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<CustomItem>();
        }
    }
}
