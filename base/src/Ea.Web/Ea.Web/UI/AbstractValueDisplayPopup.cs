using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_CALLBACK, typeof(string), true)]
    public abstract class AbstractValueDisplayPopup : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CALLBACK = "callback";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(PARAM_CALLBACK, QueryString.Get<string>(PARAM_CALLBACK));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<string>(PARAM_CALLBACK);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageSubtitle = "单击链接选中";
        }
    }
}
