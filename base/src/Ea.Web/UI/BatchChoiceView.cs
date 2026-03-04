using Ea.Data;
using Ea.Globalization;
using Ea.Net;
using Ea.UI;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 批量选择信息显示控件
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("522b9b03-d62e-4b75-906a-fabdb08df774")] //039b2b522ed6754b906afabdb08df774
    public sealed class BatchChoiceView : AbstractHtmlElementControl
    {
        const string DEFAULT = "已选${count}条";

        const string JS = @"$('#{0}').parentsUntil('form').on('ea:batch-choice-change',function(event,map){{
const count = Object.keys(map).length;
$('#{0}').text(`{1}`);
}});";

        /// <summary>
        /// 
        /// </summary>
        public BatchChoiceView(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(PlaceHolder = DEFAULT)]
        public AbstractText Template
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsShowClientId { get => true; set { } }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetTemplate()
        {
            string template = Template?.Get(RunningContext);
            if (string.IsNullOrEmpty(template) || !template.Contains("${count}"))
            {
                template = DEFAULT;
            }
            return template;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Script.RegisterAfterJs(string.Format(JS, ClientId, JsUtil.Escape(GetTemplate())));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildrenOnDesigning(HtmlWriter writer)
        {
            base.RenderChildrenOnDesigning(writer);
            writer.Write(HttpUtil.HtmlEncode(GetTemplate()));
        }
    }
}