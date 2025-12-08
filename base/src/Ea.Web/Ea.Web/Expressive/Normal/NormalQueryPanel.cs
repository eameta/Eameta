using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 普通搜索面板
    /// </summary>
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Query)]
    [Children]
    [XmlSerializable]
    [GuidAttribute("4f458a03-d31e-486b-af99-98cd090b803b")] //038a454f1ed36b48af9998cd090b803b
    public sealed class NormalQueryPanel : AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public NormalQueryPanel() : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<QueryConditions>())
            {
                Visible = false;
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetDynamicPresence(runningContext.Kernel.GetTypeId<NormalQueryPanelDynamicPresence>());
        }
    }
}
