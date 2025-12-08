using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation.Dynamic
{
    /// <summary>
    /// 表动态布局的外观项选项提供器
    /// </summary>
    public interface ITableDynamicPresenceAppearanceItemProvider
    {
        /// <summary>
        /// 获取所有可用的外观项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        ICollection<ValueDisplay<Comb>> GetAppearanceItems(IRunningContext runningContext, Control parent, Table table);
    }
}
