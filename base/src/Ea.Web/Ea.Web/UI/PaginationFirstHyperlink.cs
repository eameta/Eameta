using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [DataItemResourceRequirement(typeof(PaginationOptions))]
    [GuidAttribute("bad77403-a9f2-422a-8a71-dd738f5efca1")] //0374d7baf2a92a428a71dd738f5efca1
    public sealed class PaginationFirstHyperlink: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public PaginationFirstHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
            if (pagingInfo.Number > 1)
            {
                PaginationOptions options = DataContext.Get<PaginationOptions>();
                Attributes.Add(HtmlAttribute.Href, JsUtil.BuildHrefJs(string.Concat(options.VariableName, ".a(1)")));
            }
        }
    }
}
