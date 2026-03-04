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
    [GuidAttribute("bbd77403-fb58-4122-96d6-ce5a3dd5b51c")] //0374d7bb58fb224196d6ce5a3dd5b51c
    public sealed class PaginationLastHyperlink: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public PaginationLastHyperlink()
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
            if (pagingInfo.Count > 0 && pagingInfo.Number < pagingInfo.Count)
            {
                PaginationOptions options = DataContext.Get<PaginationOptions>();
                Attributes.Add(HtmlAttribute.Href, JsUtil.BuildHrefJs(string.Concat(options.VariableName, ".a(", pagingInfo.Count, ")")));
            }
        }
    }
}
