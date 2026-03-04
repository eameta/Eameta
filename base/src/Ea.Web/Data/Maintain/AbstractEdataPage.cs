using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_ENTITY, typeof(string), true)]
    abstract class AbstractEdataPage: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "entity";

        private string entityName;
        private Bentity bentity;

        /// <summary>
        /// 
        /// </summary>
        protected string EntityName
        {
            get => entityName ??= QueryString.Get<string>(PARAM_ENTITY);
        }

        /// <summary>
        /// 
        /// </summary>
        protected Bentity Bentity
        {
            get { return bentity ??= GetBentity(EntityName); }
        }
    }
}
