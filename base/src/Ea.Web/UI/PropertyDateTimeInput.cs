using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyDateTimeInput<TData>: AbstractPropertyInput<TData, DateTime>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDateTimeInput(string propertyName)
            : base(propertyName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Format
        {
            get;
            set;
        } = "yyyy-MM-dd";

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            string jsFormat = Format.Replace("yyyy", "YYYY")
                .Replace("dd", "DD").Replace("HH", "hh");

            Attributes.Add("date-format", jsFormat);

            JavascriptBuilder builder = new JavascriptBuilder("jeDate(")
                .String("#" + ClientId)
                .Append(");");
            Script.RegisterAfterJs(builder);
        }
    }
}
