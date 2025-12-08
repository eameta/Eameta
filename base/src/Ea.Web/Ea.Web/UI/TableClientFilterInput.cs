using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Input)]
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [GuidAttribute("32349803-30ee-469c-98c0-c0ed32b355f6")] //03983432ee309c4698c0c0ed32b355f6
    public sealed class TableClientFilterInput : AbstractHtmlInputValue<string>
    {
        private Control forControl;

        /// <summary>
        /// 绑定的目标控件DesignId
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(IDesignIdControl))]
        public Comb For
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Control ForControl
        {
            get { return forControl; }
            set
            {
                forControl = value;
                AbstractHtmlElementControl element = forControl as AbstractHtmlElementControl;
                if (element != null)
                {
                    element.IsShowClientId = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            
            if (PlaceHolder == null)
            {
                PlaceHolder = "本页筛选";
            }

            if (ForControl == null)
            {
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".tableFilter();"));
            }
            else
            {
                JavascriptBuilder builder = new JavascriptBuilder().JQuery(this)
                    .Append(".tableFilter(")
                    .Append(new JsonDictionary().Add("table", ForControl.ClientId))
                    .Append(");");
                Script.RegisterAfterJs(builder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static TableClientFilterInput CreateInline()
        {
            return new TableClientFilterInput()
                .AddCss(DisplayCssName.DInlineBlock, SizingCssName.WAuto)
                .As<TableClientFilterInput>();
        }
    }
}
