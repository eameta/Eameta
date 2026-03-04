using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation.Dynamic
{
    /// <summary>
    /// 数据表的表格动态布局基类
    /// </summary>
    public abstract class AbstractBentityTableDynamicPresence: AbstractDynamicPresence<Table>
    {
        /// <summary>
        /// 获取列表外观
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected BentityAppearanceTable GetAppearanceTable(IRunningContext runningContext, Control parent, Table root)
        {
            Bentity bentity = (parent ?? root).DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<Bentity>();
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(bentity.EntityName);
            return bentityAppearance.DefaultTable;
        }

        /// <summary>
        /// 获取默认列表外观
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityAppearance"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected abstract BentityAppearanceTable GetDefaultTable(IRunningContext runningContext, BentityAppearance bentityAppearance, Table root);
    }
}
