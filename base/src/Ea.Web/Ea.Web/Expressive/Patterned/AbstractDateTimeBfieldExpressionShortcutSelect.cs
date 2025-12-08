using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractDateTimeBfieldExpressionShortcutSelect<TF> : AbstractFieldBfieldExpressionShortcutSelect<TF> where TF: AbstractDateTimeBfield
    {
        private AbstractHtmlElementControl valueContainer;
        private HtmlInputString valueInput;

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateOthers()
        {
            base.CreateOthers();

            Controls.Add(valueContainer = Create<HtmlDiv>(valueInput = new HtmlInputString()).AddCss(LayoutCssName.ColAuto));
            valueInput.IsShowClientId = true;
            valueContainer.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            valueInput.Attributes.Add("date-format", "yyyy-mm-dd");
            if (InitialValue is DateTimeExpression dateTime)
            {
                valueInput.InitialValue = Plain.Serialize(dateTime.Value);
            }

            JavascriptBuilder builder = new JavascriptBuilder()
                .JQuery(valueInput).Append(".datepicker(")
                .Append(new JsonDictionary()
                    .Add("language", "zh-CN")
                    .Add("todayBtn", true)
                    .Add("autoclose", true)
                    .Add("todayHighlight", true))
                .Append(");");
            Script.RegisterAfterJs(builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetAdvancedOptionValue()
        {
            if (InitialValue is DateTimeExpression)
            {
                return "##";
            }
            return base.GetAdvancedOptionValue();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        protected override void AddAdvancedOptionElement(IList<(ControlDataItem<string>, string)> map)
        {
            base.AddAdvancedOptionElement(map);
            map.Add((new ControlDataItem<string>("指定值", "##", "高级"), valueContainer.ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected override string GetPostBackValue(string expressionString)
        {
            if (expressionString == "##")
            {
                string dateTimeString = valueInput.GetPostBackValue();
                return new DateTimeExpression(Plain.DeserializeDateTime(dateTimeString)).ToString();
            }
            return base.GetPostBackValue(expressionString);
        }
    }
}
