using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("3c728203-f6d4-4984-b3d9-fafe5c329109")] //0382723cd4f68449b3d9fafe5c329109
    public sealed class FullQueryPanelDynamicPresence : AbstractDynamicPresence<FullQueryPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, FullQueryPanel current)
        {
            if (!parent.DataResource.Items.Contains<QueryConditions>(String.Empty))
            {
                return;
            }

            Kernel kernel = runningContext.Kernel;
            string entityName = parent.DataResource.Items.Get<QueryConditions>(String.Empty).GetSpec<Bentity>().EntityName;
            BentityQuery bentityQuery = runningContext.Service<IBentityQueryService>().Get(entityName);

            // 高级查询
            foreach(QueryItem queryItem in bentityQuery.Items)
            {
                QueryItemControl control;
                if (QueryItemControlFactory.GetInstance(kernel).TryCreate(kernel, queryItem, out control))
                {
                    current.Controls.Add(control);
                }
            }

            // 专业条件

        }
    }
}
